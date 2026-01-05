using DbCraftTool.DbCraftDocument.General;
using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Event;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection; 

namespace DbCraftTool.DbCraftDocument.PDF
{

    /// <summary>
    /// pdf 底部页数显示
    /// </summary>
    class CustomFooterEventHandler : AbstractPdfDocumentEventHandler
    {

        private readonly PdfFont _font;

        public CustomFooterEventHandler(PdfFont font)
        {
            _font = font;
        }

        protected override void OnAcceptedEvent(AbstractPdfDocumentEvent @event)
        {
            PdfDocumentEvent docEvent = (PdfDocumentEvent)@event;
            PdfDocument pdfDoc = docEvent.GetDocument();
            PdfPage page = docEvent.GetPage();
            Rectangle pageSize = page.GetPageSize();
            PdfCanvas canvas = new PdfCanvas(page);

            // 当前页码和总页数
            int pageNumber = pdfDoc.GetPageNumber(page);
            int totalPages = pdfDoc.GetNumberOfPages();


            // 在页脚中央绘制页码（距离底部 20 单位）
            string footerText = $"第 {pageNumber} 页 / 共 {totalPages} 页";
            float textWidth = _font.GetWidth(footerText, 10);
            canvas.BeginText()
                .SetFontAndSize(_font, 10)
                .MoveText((pageSize.GetWidth() - textWidth) / 2, pageSize.GetBottom() + 20)
                .ShowText(footerText)
                .EndText();
        }

    }


    class PDF_NET
    {
        static PdfFont font = null;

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

            if (font == null)
            {
                try
                {
                    var assembly = Assembly.GetExecutingAssembly();
                    using (Stream fontStream = assembly.GetManifestResourceStream("DbCraftTool.Font.simsun.ttf"))
                    {
                        byte[] fontBytes;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fontStream.CopyTo(ms);
                            fontBytes = ms.ToArray();
                        }
                        font = PdfFontFactory.CreateFont(
                            fontBytes,
                            PdfEncodings.IDENTITY_H
                        );
                    }
                }
                catch (Exception) { }
            }
            var path = System.IO.Path.Combine(filePath, "PDF");
            if (!Directory.Exists(path))
            {
                if (File.Exists(path)) throw new IOException($"路径 {path} 指向文件，无法创建目录。");
                Directory.CreateDirectory(path);
            }
            var pdf_title = VoDocGet.GetClassName(typeof(T));
            using (PdfWriter writer = new PdfWriter(System.IO.Path.Combine(path, pdf_title + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".pdf")))
            using (PdfDocument pdfDoc = new PdfDocument(writer))
            {
                Document document = new Document(pdfDoc);

                pdfDoc.AddEventHandler(PdfDocumentEvent.END_PAGE,
                    new CustomFooterEventHandler(font));


                Paragraph title = new Paragraph(pdf_title)
                    .SetFont(font)
                    .SetFontSize(16)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(20);
                document.Add(title);

                var rowHeader = VoDocGet.GetTableNames(typeof(T));
                var cLs = new float[rowHeader.Count];
                for (int i = 0; i < rowHeader.Count; i++) cLs[i] = 1;
                Table table = new Table(UnitValue.CreatePercentArray(cLs))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(10);

                for (int i = 0; i < rowHeader.Count; i++)
                {
                    table.AddHeaderCell(new Cell().Add(new Paragraph(rowHeader[i].name).SetFont(font)));
                }

                for (int i = 0; i < list.Count; i++)
                {
                    var temp = list[i];
                    for (int ii = 0; ii < rowHeader.Count; ii++)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(VoDocGet.GetFieldValuesByReflection(temp, rowHeader[ii].column)).SetFont(font)));
                    }
                }

                document.Add(table);

                string timeInfo = $"操作时间: {DateTime.Now:yyyy-MM-dd}";
                string userInfo = $"操作用户: {dyr}";
                Div container = new Div()
                 .SetWidth(150) // 固定宽度
                 .SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.RIGHT)
                 .SetMarginRight(10) // 右边距
                 .SetMarginBottom(20);


                Paragraph t1 = new Paragraph(timeInfo)
                   .SetFont(font)
                   .SetFontSize(12)
                   .SetMarginRight(20)
                   .SetTextAlignment(TextAlignment.LEFT)
                   .SetMarginBottom(20);
                container.Add(t1);
                Paragraph t2 = new Paragraph(userInfo)
                   .SetFont(font)
                   .SetFontSize(12)
                   .SetMarginRight(20)
                   .SetTextAlignment(TextAlignment.LEFT)
                   .SetMarginBottom(20);
                container.Add(t2);
                document.Add(container);

                document.Close();



                Process.Start("explorer.exe", path);
            }

        }
    }
}
