using System; 
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace DbCraftTool.Camera
{

    /// <summary>
    /// 扫码相机
    /// </summary>
    public class ScanHome
    {
        private static readonly object objLock = new object();
        private static ScanHome singleton = null;

        public Socket mySocket;
        public IPEndPoint myIPEndPoint;
         
        private const int ReceiveBufferSize = 1024 * 8;  
                                                       
        public int ReceiveTimeout { get; set; } = 5000; 
        public int SendTimeout { get; set; } = 5000;

        /// <summary>
        /// 创建静态实例 
        /// </summary>
        public static ScanHome CreateInstance
        {
            get
            {
                if (singleton == null)
                {
                    lock (objLock)
                    {
                        if (singleton == null)
                        {
                            singleton = new ScanHome();
                        }
                    }
                }
                return singleton;
            }
        }
         

        /// <summary>
        /// 尝试连接服务器
        /// </summary>
        /// <param name="ip">服务器IP地址</param>
        /// <param name="port">端口号</param>
        /// <returns>是否连接成功</returns>
        public bool Connect(string ip, int port)
        {
            try
            {
                // 如果已连接则先断开
                if (mySocket?.Connected == true)
                {
                    DisConnect();
                }

                myIPEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
                mySocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
                {
                    ReceiveTimeout = ReceiveTimeout,
                    SendTimeout = SendTimeout
                };

                mySocket.Connect(myIPEndPoint);
                return mySocket.Connected;
            }
            catch (Exception ex)
            {
                throw new Exception($"连接服务器失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void DisConnect()
        {
            try
            {
                if (mySocket != null)
                {
                    if (mySocket.Connected)
                    {
                        mySocket.Shutdown(SocketShutdown.Both);
                    }
                    mySocket.Close();
                    mySocket = null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"断开连接时出错: {ex.Message}", ex);
            }
        }


        /// <summary>
        /// 发送扫码指令，获取扫码结果
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GetScan(string str = "04 E4 04 00 FF 14")
        {
            var header = strToToHexByte(str);
            var res = SendAndReceive(header);
            var isnr = Encoding.ASCII.GetString(res);
            if (isnr.Contains("NR")) return "";
            isnr = isnr.Substring(0, isnr.Length - 1);
            return isnr;
        }

        /// <summary>  
        /// 16进制字符串转字节数组  
        /// </summary>  
        /// <param name="hexString"></param>  
        /// <returns></returns>  
        private static byte[] strToToHexByte(string hexString)
        {
            try
            {
                hexString = hexString.Replace(" ", "");
                if ((hexString.Length % 2) != 0)
                    hexString += " ";
                byte[] returnBytes = new byte[hexString.Length / 2];
                for (int i = 0; i < returnBytes.Length; i++)
                    returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2).Trim(), 16);
                return returnBytes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 发送数据并接收响应
        /// </summary>
        /// <param name="data">要发送的字节数组</param>
        /// <returns>接收到的响应数据</returns>
        public byte[] SendAndReceive(byte[] data)
        {
            if (mySocket == null || !mySocket.Connected)
            {
                throw new InvalidOperationException("Socket未连接，请先调用Connect方法");
            }

            try
            {
                // 发送数据
                int bytesSent = mySocket.Send(data);
                if (bytesSent != data.Length)
                {
                    throw new Exception("数据发送不完整");
                }

                // 接收数据
                using (var ms = new System.IO.MemoryStream())
                {
                    byte[] buffer = new byte[ReceiveBufferSize];
                    int bytesReceived;

                    do
                    {
                        bytesReceived = mySocket.Receive(buffer);
                        if (bytesReceived > 0)
                        {
                            ms.Write(buffer, 0, bytesReceived);
                        }
                    } while (mySocket.Available > 0); // 还有数据可读

                    return ms.ToArray();
                }
            }
            catch (SocketException sex)
            {
                throw new Exception($"Socket通信错误: {sex.SocketErrorCode} - {sex.Message}", sex);
            }
            catch (Exception ex)
            {
                throw new Exception($"发送/接收数据时出错: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 异步发送数据并接收响应
        /// </summary>
        /// <param name="data">要发送的字节数组</param>
        /// <param name="callback">回调函数</param>
        public void SendAndReceiveAsync(byte[] data, Action<byte[], Exception> callback)
        {
            if (mySocket == null || !mySocket.Connected)
            {
                callback?.Invoke(null, new InvalidOperationException("Socket未连接，请先调用Connect方法"));
                return;
            }

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    byte[] result = SendAndReceive(data);
                    callback?.Invoke(result, null);
                }
                catch (Exception ex)
                {
                    callback?.Invoke(null, ex);
                }
            });
        }
    }
}
