using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Syncfusion.Drawing;
using Syncfusion.HtmlConverter;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Licensing;

namespace MoltenCore.Utility
{
    public class PDF
    {
        public static byte[] HtmlToPDF(string html, int width = 900, int height = 1272, int margin = 20, string filePath = null)
        {
            Trace.WriteLine("[Licensing] Register...");
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JEaF5cXmRCeUx3QXxbf1x1ZFZMZVpbRXJPMyBoS35Rc0VkWXhec3FTR2RVVE1+VEFd");

            Trace.WriteLine("[PDF] Starting HTML to PDF conversion...");

            HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter();
            BlinkConverterSettings settings = new BlinkConverterSettings(); // <-- Tetap BlinkConverterSettings

            // Atur properti umum untuk BlinkConverterSettings
            settings.ViewPortSize = new Size(width, height);
            settings.PdfPageSize = new SizeF(width, height);
            settings.Margin = new PdfMargins { All = margin };
            settings.EnableJavaScript = true;
            settings.EnableHyperLink = true;
            settings.AdditionalDelay = 3000; // Pindahkan ke sini, karena ini properti Blink juga
            settings.EnableOfflineMode = false; // Pindahkan ke sini, karena ini properti Blink juga

            // Propertsi ini TIDAK ADA di BlinkConverterSettings:
            // settings.EnableRepeatTableHeader = true;
            // settings.SplitTextLines = false;
            // settings.SplitImages = false;
            // HAPUS BARIS INI KARENA TIDAK ADA DI BLINKCONVERTERSETTINGS!

            // Tentukan jalur BlinkPath berdasarkan OS
            string blinkBinariesPath;
            string currentAssemblyDirectory = Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath); // Path rapi tanpa %20

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Trace.WriteLine("[PDF] Detected Windows OS. Setting BlinkPath for Windows.");
                // Jika Anda menggunakan paket Blink, jalur binernya biasanya di 'runtimes/win-x64/native'
                // di dalam direktori aplikasi Anda.
                blinkBinariesPath = Path.GetFullPath(Path.Combine(currentAssemblyDirectory, "runtimes/win-x64/native"));

                // ATAU jika Anda punya folder QtBinariesWindows di root
                // blinkBinariesPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QtBinariesWindows"));

            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Trace.WriteLine("[PDF] Detected Linux OS. Setting BlinkPath for Linux.");
                blinkBinariesPath = Path.GetFullPath(Path.Combine(currentAssemblyDirectory, "runtimes/linux/native"));
                settings.CommandLineArguments.Add("--no-sandbox");
                settings.CommandLineArguments.Add("--disable-setuid-sandbox");
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Trace.WriteLine("[PDF] Detected macOS. Setting BlinkPath for macOS.");
                blinkBinariesPath = Path.GetFullPath(Path.Combine(currentAssemblyDirectory, "runtimes/osx/native"));
            }
            else
            {
                // Fallback atau throw error jika OS tidak didukung
                Trace.WriteLine("[PDF] Unsupported OS detected. BlinkPath not set.");
                blinkBinariesPath = null; // Biarkan Syncfusion mencari default atau gagal
            }

            if (!string.IsNullOrEmpty(blinkBinariesPath))
            {
                settings.BlinkPath = blinkBinariesPath; // <-- GUNAKAN BLINKPATH DI SINI
                Trace.WriteLine($"[PDF] BlinkPath set to: {settings.BlinkPath}");
            }
            else
            {
                Trace.WriteLine("[PDF] Warning: BlinkPath is not explicitly set for the current OS. Relying on Syncfusion's default search.");
            }

            htmlConverter.ConverterSettings = settings;

            string baseUrl = filePath ?? "file:///" + AppDomain.CurrentDomain.BaseDirectory;

            PdfDocument pdf = null;
            try
            {
                pdf = htmlConverter.Convert(html, baseUrl);
            }
            catch (Syncfusion.Pdf.PdfException pdfEx)
            {
                Trace.WriteLine($"[PDF ERROR] Syncfusion PdfException during conversion: {pdfEx.Message}");
                Trace.WriteLine($"[PDF ERROR] Stack Trace: {pdfEx.StackTrace}");
                if (pdfEx.InnerException != null) Trace.WriteLine($"[PDF ERROR] Inner Exception: {pdfEx.InnerException.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[PDF ERROR] General Exception during PDF conversion: {ex.Message}");
                Trace.WriteLine($"[PDF ERROR] Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null) Trace.WriteLine($"[PDF ERROR] Inner Exception: {ex.InnerException.Message}");
                throw;
            }

            string savePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + "_PDF.pdf");
            Trace.WriteLine($"[PDF] Saving temporary file to: {savePath}");

            using (FileStream fs = new FileStream(savePath, FileMode.Create))
            {
                pdf.Save(fs);
                pdf.Close(true);
            }

            byte[] result = File.ReadAllBytes(savePath);
            File.Delete(savePath);
            Trace.WriteLine("[PDF] PDF conversion completed and temp file deleted.");

            return result;
        }
    }
}