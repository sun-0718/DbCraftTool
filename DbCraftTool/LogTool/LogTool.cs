using DbCraftTool.Vo;
using HslCommunication.LogNet;
using System; 
using System.IO; 

namespace DbCraftTool
{
    /// <summary>
    /// 日志工具
    /// </summary>
    public class LogTool
    {
        /// <summary>
        /// 日志委托
        /// </summary>
        public event EventHandler<LogRes> BeforeLogText;


        /// <summary>
        /// 日志路径
        /// </summary>
        public static string LogPath = "D:\\DbCraftLogs";

        /// <summary>
        /// 日志
        /// </summary>
        public ILogNet logNet;

        /// <summary>
        /// 创建静态实例 
        /// </summary>
        private static readonly object objLock = new object();
        private static LogTool singleton = null;
        public static LogTool CreateInstance
        {
            get
            {
                if (singleton == null)
                {
                    lock (objLock)
                    {
                        if (singleton == null)
                        {
                            singleton = new LogTool();
                        }
                    }
                }
                return singleton;
            }
        }

        public LogTool()
        {
            logNet = new LogNetDateTime(LogPath, GenerateMode.ByEveryDay);
            LogInit();
        }

        public LogTool(string filepath)
        {
            logNet = new LogNetSingle(Path.Combine(LogPath, filepath));
            LogInit();
        }
        void LogInit()
        {
            if (BeforeLogText != null && logNet != null) logNet.BeforeSaveToFile += LogNet_BeforeSaveToFile;
            logNet?.SetMessageDegree(HslMessageDegree.DEBUG);
        }


        /// <summary>
        /// 关闭
        /// </summary>
        public void Dispose()
        {
            logNet?.Dispose();
        }

        private void LogNet_BeforeSaveToFile(object sender, HslEventArgs e)
        { 
            BeforeLogText?.Invoke(sender, new LogRes()
            {
                TypeStr = e.HslMessage.Degree.ToString(),
                Text = e.HslMessage.Text,
                LogTime = e.HslMessage.Time
            });
        }


        public void WriteDescrition(string description) { logNet.WriteDescrition(description); }
        public void WriteNewLine() { logNet.WriteNewLine(); }
        public void WriteDebug(string text) { logNet.WriteDebug(text); }
        public void WriteInfo(string text) { logNet.WriteInfo(text); }
        public void WriteWarn(string text) { logNet.WriteWarn(text); }
        public void WriteFatal(string text) { logNet.WriteFatal(text); }
        public void WriteError(string text) { logNet.WriteError(text); }
        public void WriteException(string keyWord, Exception ex) { logNet.WriteException(keyWord, ex); }

    }
}
