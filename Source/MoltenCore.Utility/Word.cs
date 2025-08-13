using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace MoltenCore.Utility
{
    public class Word
    {
        public static string ToHtml(string filePath)
        {
            using (FileStream inputStream = new FileStream(filePath, FileMode.Open))
            {
                WordDocument document = new WordDocument(inputStream, FormatType.Docx);
                var tmpPath = Path.GetTempFileName() + Guid.NewGuid().ToString();
                using (FileStream outStream = new FileStream(tmpPath, FileMode.CreateNew))
                {
                    document.Save(outStream, FormatType.Html);
                    document.Close(); 
                }
                var ret = File.ReadAllText(tmpPath);
                File.Delete(tmpPath);
                return ret;
            }
        }

        public static byte[] RenderToWordDocument(List<object> records, List<PropertyInfo> props, string title)
        {
            var table = Html.RenderToTable(records, props, title);
            var htmlPath = Path.GetTempPath() + Guid.NewGuid().ToString() + ".html";
            var docPath = Path.GetTempPath() + Guid.NewGuid().ToString() + ".html";
            System.IO.File.WriteAllText(htmlPath, table);
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjkwNzAyQDMxMzgyZTMyMmUzMGdUYkQxbVJKME9scjZTWHNxUnJ2Q0Z6aEh4T0RYUXRmKzcxR0JQWDN6MWc9");

            FileStream fileStreamPath = new FileStream(htmlPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using (WordDocument document = new WordDocument(fileStreamPath, FormatType.Html))
            {
                var stream = new FileStream(docPath, FileMode.Create);
                document.Save(stream, FormatType.Docx);
                //Closes the Word document
                document.Close();
                stream.Position = 0;
                //Download Word document in the browser
                stream.Flush();
                stream.Close();
            }

            var ret = System.IO.File.ReadAllBytes(docPath);
            System.IO.File.Delete(docPath);
            System.IO.File.Delete(htmlPath);
            return ret;
        }
    }
}
