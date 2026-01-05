using BarTender;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq; 

namespace DbCraftTool.Print
{
    /// <summary>
    /// 打印机 打印标签
    /// </summary>
    public class Print
    {
        Application btapp;
        Format btformat;

        /// <summary>
        /// 文件路径
        /// </summary>
        public string path = @"";

        /// <summary>
        /// 创建静态实例 
        /// </summary>
        private static readonly object objLock = new object();
        private static Print singleton = null;
        public static Print CreateInstance
        {
            get
            {
                if (singleton == null)
                {
                    lock (objLock)
                    {
                        if (singleton == null)
                        {
                            singleton = new Print();
                        }
                    }
                }
                return singleton;
            }
        }
        /// <summary>
        /// 关闭
        /// </summary>
        public string Close(bool gc = false)
        {
            try
            {
                if (btformat != null)
                {
                    btformat.Close(BtSaveOptions.btDoNotSaveChanges);  
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(btformat);  
                    btformat = null;
                }
                if (btapp != null)
                {
                    btapp.Quit(BtSaveOptions.btDoNotSaveChanges); 
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(btapp);  
                    btapp = null;
                }
                if (gc)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 初始化打印模板
        /// </summary>
        public string InitPrint()
        {
            try
            {
                string IsPath = string.Format(path);
                if (!File.Exists(IsPath))
                {
                    return "文件不存在";
                }
                btapp = new Application();
                btformat = btapp.Formats.Open(path, false, "");
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        /// <summary>
        ///  打印运行
        /// </summary>
        public string RunPrint(Dictionary<string, string> dictionary)
        {
            try
            { 
                if (dictionary==null || !dictionary.Any())
                {
                    return "参数异常";
                } 
                btformat.PrintSetup.NumberSerializedLabels = 1; 
                foreach (var item in dictionary) btformat.SetNamedSubStringValue(item.Key, item.Value); 
                btformat.PrintOut(true, false); 
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

    }
}
