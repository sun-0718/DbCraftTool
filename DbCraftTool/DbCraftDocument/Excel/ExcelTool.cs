using DbCraftTool.DbCraftDocument.General;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO; 

namespace DbCraftTool.DbCraftDocument.Excel
{
    /// <summary>
    /// Excel 工具类
    /// </summary>
    public class ExcelTool
    {

        /// <summary>
        /// 生成 Excel
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">打印列表</param>
        /// <param name="filePath">输出路径</param>
        /// <param name="excelEnum">excel 类型</param>
        /// <exception cref="IOException"></exception>
        public static void GenerateExcel<T>(List<T> list, string filePath, ExcelEnum excelEnum = ExcelEnum.XLXS)
        {
            var path = Path.Combine(filePath, (excelEnum == ExcelEnum.XLS ? "XLS" : "XLSX"));
            if (!Directory.Exists(path))
            {
                if (File.Exists(path)) throw new IOException($"路径 {path} 指向文件，无法创建目录。");
                Directory.CreateDirectory(path);
            }

            var title = VoDocGet.GetClassName(typeof(T));

            IWorkbook workbook = new XSSFWorkbook();

            if (excelEnum == ExcelEnum.XLS) workbook = new HSSFWorkbook();

            var sheet = workbook.CreateSheet(title);

            ICellStyle HeaderStyle = workbook.CreateCellStyle();
            HeaderStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            HeaderStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            IFont boldFont = workbook.CreateFont();
            boldFont.IsBold = true;
            boldFont.FontName = "宋体";
            boldFont.FontHeightInPoints = 12;
            boldFont.Color = IndexedColors.Black.Index;
            HeaderStyle.SetFont(boldFont);

            var headerRow = sheet.CreateRow(0);
            headerRow.Height = 50 * 20;
            var rowHeader = VoDocGet.GetTableNames(typeof(T));
            for (int i = 0; i < rowHeader.Count; i++)
            {
                headerRow.CreateCell(i).SetCellValue(rowHeader[i].name);
            }
            headerRow.RowStyle = HeaderStyle;



            ICellStyle ConcentStyle = workbook.CreateCellStyle();
            ConcentStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            ConcentStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

            for (int i = 0; i < list.Count; i++)
            {
                var temp = list[i];
                var row = sheet.CreateRow(i + 1);
                row.Height = 25 * 20;


                for (int ii = 0; ii < rowHeader.Count; ii++)
                {
                    row.CreateCell(ii).SetCellValue(VoDocGet.GetFieldValuesByReflection(temp, rowHeader[ii].column));
                }
                row.RowStyle = ConcentStyle;
            }

            // 自动列宽
            for (int i = 0; i < rowHeader.Count; i++)
            {
                sheet.SetColumnWidth(i, 256 * 30);
            }

            // 保存文件
            var fs = new FileStream(Path.Combine(path, title + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + (excelEnum == ExcelEnum.XLS ? ".xls" : ".xlsx")), FileMode.Create);
            workbook.Write(fs);

            Process.Start("explorer.exe", path);
        }


    }
}
