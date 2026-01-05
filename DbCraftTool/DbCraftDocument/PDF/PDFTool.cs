using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace DbCraftTool.DbCraftDocument.PDF
{


    /// <summary>
    /// PDF 工具类
    /// </summary>
    public class PDFTool
    {
        /// <summary>
        /// 生成 PDF
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">打印列表</param>
        /// <param name="filePath">输出路径</param>
        /// <param name="dyr">打印操作者</param>
        /// <exception cref="IOException"></exception>
        public static void GeneratePdf<T>(List<T> list, string filePath, string dyr = "")
        {
            var version = RuntimeInformation.FrameworkDescription;
            if (version.Contains(".NET Framework"))
            {
                PDF_Framework.GeneratePdf(list, filePath, dyr);
                return;
            }else if(version.Contains(".NET"))
            {
                PDF_NET.GeneratePdf(list, filePath, dyr);
                return;
            }
        }

    }

}