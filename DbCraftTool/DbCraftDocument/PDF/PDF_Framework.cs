using DbCraftTool.DbCraftDocument.General;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace DbCraftTool.DbCraftDocument.PDF
{



    class PDF_Framework
    {

        /// <summary>
        /// 中文字体的支持
        /// </summary>
        static BaseFont baseFont = null;
        /// <summary>
        /// 生成 PDF
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">打印列表</param>
        /// <param name="filePath">输出路径</param>
        /// <param name="dyr">打印操作者</param>
        /// <exception cref="IOException"></exception>
        public static void GeneratePdf<T>(List<T> list, string filePath, string dyr)
        {

            // 1. 创建文档对象
            Document document = new Document(PageSize.A4);

            var path = Path.Combine(filePath, "pdf");
            if (!Directory.Exists(path))
            {
                if (File.Exists(path)) throw new IOException($"路径 {path} 指向文件，无法创建目录。");
                Directory.CreateDirectory(path);
            }

            // 字体
            if (baseFont == null)
            {
                try
                {
                    var assembly = Assembly.GetExecutingAssembly();
                    using (Stream fontStream = assembly.GetManifestResourceStream("DbCraftTool.Font.simsun.ttf"))
                    {

                        // 2. 将 Stream 转换为字节数组
                        byte[] fontBytes;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fontStream.CopyTo(ms);
                            fontBytes = ms.ToArray();
                        }

                        // 3. 创建 BaseFont（从字节数组加载）
                        baseFont = BaseFont.CreateFont(
                            "SimSun.ttf",  // 字体名称（可任意，但需与实际匹配）
                            BaseFont.IDENTITY_H,
                            BaseFont.EMBEDDED,
                            true,          // 启用字节数组缓存
                            fontBytes,     // 字体字节数据
                            null           // 跳过 CMap（自动处理）
                        );
                    }
                }
                catch (Exception) { }
            }


            var titleClsName = VoDocGet.GetClassName(typeof(T));
            // 2. 创建 PDF 写入器
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(Path.Combine(path, titleClsName + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".pdf"), FileMode.Create));

            // 3注册页脚事件
            writer.PageEvent = new PageNumberFooter();

            // 4. 打开文档
            document.Open();

            // 5. 添加标题
            Paragraph title = new Paragraph(titleClsName, new Font(baseFont, 18, Font.BOLD));
            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingAfter = 20f; // 标题下方间距
            document.Add(title);

            var rowHeader = VoDocGet.GetTableNames(typeof(T));
            // 6. 添加表格 
            PdfPTable table = new PdfPTable(rowHeader.Count);
            table.WidthPercentage = 95; // 表格宽度占页面的 80% 
            table.HorizontalAlignment = Element.ALIGN_CENTER; // 表格居中
            table.SpacingBefore = 10f; // 表格上方间距

            // 设置列宽（可选）
            float[] widths = rowHeader.Select(x =>
            {
                return 1f;
            }).ToArray();
            table.SetWidths(widths);

            // 添加表头
            rowHeader.ForEach(x =>
            {
                table.AddCell(new PdfPCell(new Phrase(x.name, new Font(baseFont, 13, Font.BOLD)))
                {
                    FixedHeight = 30f,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_CENTER
                });
            });

            // 添加列
            foreach (var temp in list)
            {
                for (int i = 0; i < rowHeader.Count; i++)
                {
                    table.AddCell(new PdfPCell(new Phrase(temp.GetFieldValuesByReflection(rowHeader[i].column), new Font(baseFont, 10)))
                    {
                        FixedHeight = 24f,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        VerticalAlignment = Element.ALIGN_CENTER
                    });
                }
            }


            // 7. 添加表格到文档
            document.Add(table);



            // 操作人
            if (!string.IsNullOrEmpty(dyr))
            {


                // 创建底部信息表格（2列）
                PdfPTable footerTable = new PdfPTable(2);
                footerTable.WidthPercentage = 100; // 宽度100%

                // 设置列宽比例（左列占大部分，右列小部分）
                float[] footerWidths = { 3f, 1.5f };
                footerTable.SetWidths(footerWidths);


                footerTable.AddCell(new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER });


                // 添加操作人行
                PdfPCell operatorCell = new PdfPCell(new Phrase("操作人 ：" + dyr, new Font(baseFont, 12)));
                operatorCell.Border = Rectangle.NO_BORDER;
                operatorCell.HorizontalAlignment = Element.ALIGN_LEFT; // 左对齐
                footerTable.AddCell(operatorCell);

                footerTable.AddCell(new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER });


                // 添加操作日期行
                PdfPCell dateCell = new PdfPCell(new Phrase("操作日期：" + DateTime.Now.ToString("yyyy-MM-dd"),
                                                new Font(baseFont, 12)));
                dateCell.Border = Rectangle.NO_BORDER;
                dateCell.HorizontalAlignment = Element.ALIGN_LEFT; // 左对齐
                footerTable.AddCell(dateCell);


                // 添加底部表格到文档
                document.Add(footerTable);
            }



            // 8. 关闭文档
            document.Close();

            Process.Start("explorer.exe", path);
        }

        /// <summary>
        /// pdf 底部页数显示
        /// </summary>
        class PageNumberFooter : PdfPageEventHelper
        {
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                // 当前页码
                int currentPage = writer.PageNumber;

                // 创建页脚表格
                PdfPTable footerTable = new PdfPTable(1);
                footerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                footerTable.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                footerTable.DefaultCell.Border = Rectangle.NO_BORDER;

                // 临时显示 "当前页/?"（问号后续替换）
                footerTable.AddCell(new Phrase($"{currentPage}", new Font(baseFont, 10)));

                // 定位到页面底部
                footerTable.WriteSelectedRows(
                    0, -1,
                    document.LeftMargin,
                    document.BottomMargin - 10,
                    writer.DirectContent
                );
            }

        }
    }
}
