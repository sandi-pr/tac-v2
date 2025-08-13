using DinkToPdf;
using DinkToPdf.Contracts;
using System;

namespace MoltenCore.Utility
{
    public class DinkPDF
    {
        private static readonly SynchronizedConverter Converter = new SynchronizedConverter(new PdfTools());

        public static byte[] HtmlToPDF(string html, int width = 900, int height = 1272, int margin = 20)
        {
            try
            {
                // Konversi pixel ke millimeter (1px ≈ 0.264583 mm)
                string widthMm = (width * 0.264583).ToString("0.##") + "mm";
                string heightMm = (height * 0.264583).ToString("0.##") + "mm";

                var doc = new HtmlToPdfDocument
                {
                    GlobalSettings = new GlobalSettings
                    {
                        Orientation = Orientation.Portrait,
                        DPI = 300,
                        PaperSize = new PechkinPaperSize(widthMm, heightMm),
                        Margins = new MarginSettings
                        {
                            Top = margin,
                            Bottom = margin,
                            Left = margin,
                            Right = margin
                        }
                    },
                    Objects = {
                        new ObjectSettings
                        {
                            HtmlContent = html,
                            WebSettings = {
                                DefaultEncoding = "utf-8",
                                LoadImages = true
                            }
                        }
                    }
                };

                return Converter.Convert(doc);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"[PDF ERROR] {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Trace.WriteLine($"[PDF ERROR] Inner: {ex.InnerException.Message}");
                throw;
            }
        }
    }
}
