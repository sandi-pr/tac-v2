using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Tesseract;

namespace MoltenCore.Utility {
    public class PdfTextExtractor
    {

        public static string ConvertPdfToText(string pdfPath)
        {
            var outputTxt = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".txt");
            var pdftotextExe = GetPdfToTextExecutable();

            var psi = new ProcessStartInfo
            {
                FileName = pdftotextExe,
                Arguments = $"-layout \"{pdfPath}\" \"{outputTxt}\"",
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(psi))
            {
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    string err = process.StandardError.ReadToEnd();
                    throw new Exception($"pdftotext error: {err}");
                }
            }

            if (!File.Exists(outputTxt))
                throw new FileNotFoundException("Converted text file not found.");

            return File.ReadAllText(outputTxt);
        }

        private static string GetPdfToTextExecutable()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var localPath = Path.Combine(AppContext.BaseDirectory, "poppler", "pdftotext.exe");
                if (File.Exists(localPath)) return localPath;

                return "pdftotext.exe";
            }

            return "pdftotext"; // Unix-based systems
        }

    }
}