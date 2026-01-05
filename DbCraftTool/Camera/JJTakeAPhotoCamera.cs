using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace DbCraftTool.Camera
{
    /// <summary>
    /// 苏州巨佳电子科技有限公司  http://www.gfocustech.com 
    /// 拍照相机保存图片
    /// </summary>
    public class JJTakeAPhotoCamera : IDisposable
    {
         
        // *CSstopjobCE#        //停止当前作业
        // *CSmode -conCE#      // 设置模式
        // *CStrigger -sCE#    // Snapshot模式
        // *CSexpose 2200CE#   // 曝光1000μs
        // *CSgain -s 8CE#     // 增益8
        // *CSimgPre -onCE#    // 启用预处理
        // *CSjob -saveCE#     // 保存参数  


        /// <summary>
        /// 相机拍照返回 Bitmap 事件
        /// </summary>
        public static event EventHandler<Bitmap> CameraConnected;

        /// <summary>
        /// 默认保存路径
        /// </summary>
        public static string path = "D:\\";

        private TcpClient _client;
        private NetworkStream _stream;
        private string _ip;
        private int _port;

        /// <summary>
        /// 创建静态实例 
        /// </summary>
        private static readonly object objLock = new object();
        private static JJTakeAPhotoCamera singleton = null;
        public static JJTakeAPhotoCamera CreateInstance
        {
            get
            {
                if (singleton == null)
                {
                    lock (objLock)
                    {
                        if (singleton == null)
                        {
                            singleton = new JJTakeAPhotoCamera();
                        }
                    }
                }
                return singleton;
            }
        }

        public void JJTakeAPhotoCameraInit(string ip, int port = 2000)
        {
            _ip = ip;
            _port = port;

            var createdPath = System.IO.Path.Combine(path, "");
            if (!Directory.Exists(createdPath))
            {
                if (File.Exists(createdPath)) throw new IOException($"路径 {createdPath} 指向文件，无法创建目录。");
                Directory.CreateDirectory(createdPath);
            }
        }

        /// <summary>
        /// 连接相机
        /// </summary>
        /// <returns></returns>
        public bool Connect()
        {
            try
            {
                _client = new TcpClient();
                _client.Connect(_ip, _port);
                _stream = _client.GetStream();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 发送命令 
        /// </summary>
        /// <param name="command"></param> 
        /// <returns></returns>
        public string SendCommand(string command)
        {
            return SendCommand(command, false);
        }

        /// <summary>
        /// 发送命令并等待响应
        /// </summary>
        /// <param name="command"></param>
        /// <param name="u"></param>
        /// <returns></returns>
        string SendCommand(string command, bool u = false)
        {
            if (_client == null || !_client.Connected)
            {
                if (!Connect()) return "ERROR: 未连接";
            }

            try
            {
                byte[] buffer = Encoding.ASCII.GetBytes(command);
                _stream.Write(buffer, 0, buffer.Length);

                if (u) Thread.Sleep(2000);
                if (_stream.DataAvailable)
                {
                    byte[] readBuffer = new byte[1024 * 1024 * 10];
                    int bytesRead = _stream.Read(readBuffer, 0, readBuffer.Length);
                    if (u)
                    {
                        ParseAndSaveImage(readBuffer);
                        return "OK";
                    }
                    return Encoding.ASCII.GetString(readBuffer, 0, bytesRead);
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }

        /// <summary>
        /// 获取图像数据
        /// </summary>
        public void GetImage()
        {
            try
            {
                SendCommand("*CSimage -srcCE#", true);
            }
            catch (Exception ex)
            {
                throw new Exception("获取图像失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 响应同步信息
        /// </summary>
        private const string HeaderMarker = "Image";

        /// <summary>
        /// 文件头查找
        /// </summary>
        /// <param name="haystack"></param>
        /// <param name="needle"></param>
        /// <param name="startIndex"></param>
        /// <returns></returns>
        private static int IndexOf(byte[] haystack, byte[] needle, int startIndex = 0)
        {
            for (int i = startIndex; i <= haystack.Length - needle.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < needle.Length; j++)
                {
                    if (haystack[i + j] != needle[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match) return i;
            }
            return -1;
        }


        /// <summary>
        /// 关闭连接
        /// </summary>
        public void Dispose()
        {
            _stream?.Close();
            _client?.Close();
        }


        /// <summary>
        /// 解析并保存图像
        /// </summary> 
        static void ParseAndSaveImage(byte[] data)
        {
            var a = Encoding.ASCII.GetString(data);

            int headerStart = IndexOf(data, Encoding.ASCII.GetBytes(HeaderMarker));
            int headerEnd = IndexOf(data, Encoding.ASCII.GetBytes("\r\n"), headerStart) + 2;

            string header = Encoding.ASCII.GetString(data, headerStart, headerEnd - headerStart);
            var headerParts = ParseHeader(header);

            int imageSize = int.Parse(headerParts[0]);
            int width = int.Parse(headerParts[1]);
            int height = int.Parse(headerParts[2]);
            int channels = int.Parse(headerParts[3]);

            byte[] imageData = new byte[imageSize];
            Buffer.BlockCopy(data, headerEnd, imageData, 0, imageSize);


            using (var bmp = new Bitmap(width, height, PixelFormat.Format8bppIndexed))
            {
                SetGrayscalePalette(bmp);
                BitmapData bmpData = bmp.LockBits(
                    new Rectangle(0, 0, width, height),
                    ImageLockMode.WriteOnly,
                    PixelFormat.Format8bppIndexed
                );

                Marshal.Copy(data, headerEnd, bmpData.Scan0, imageSize);
                bmp.UnlockBits(bmpData);

                bmp.Save(Path.Combine(path, DateTime.Now.ToString("yyyyMMddHHmmss") + ".png"), ImageFormat.Png);
                CameraConnected?.Invoke(null, bmp);
            }

        }

        /// <summary>
        /// 灰度调色板
        /// </summary>
        /// <param name="bmp"></param>
        private static void SetGrayscalePalette(Bitmap bmp)
        {
            ColorPalette palette = bmp.Palette;
            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = Color.FromArgb(i, i, i);
            }
            bmp.Palette = palette;
        }

        /// <summary>
        /// 文件头解析
        /// </summary>
        /// <param name="header"></param>
        /// <returns></returns>
        private static string[] ParseHeader(string header)
        {
            int start = header.IndexOf('(') + 1;
            int end = header.LastIndexOf(')');
            string parameters = header.Substring(start, end - start);
            return parameters.Split(',');
        }

    }
}
