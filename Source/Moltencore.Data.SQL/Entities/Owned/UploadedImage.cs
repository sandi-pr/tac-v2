using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.SQL.Entities.Owned
{

    /*
     Sorry for late reply.
System.Drawing.Common didn't work for me so i gave it up(since it was urgent and didn't get time to experiments).
so I used CoreCompact.System.Drawing library which resolved my issue.
     */
    [Owned]
    public class UploadedImage : UploadedFileBase
    {
        public UploadedImage() { }
        public int Width { get; set; }
        public int Height { get; set; }
        [MaxLength(300)]
        public string ThumbnailFilePath { get; set; }

        public override void WriteFile(string tmppath, string originalFilename, string fileFolder, PropertyInfo pi)
        {
            try
            {
                using (Image img = Image.FromFile(tmppath))
                {
                    Width = img.Width;
                    Height = img.Height;
                }
            }
            catch { }

            base.WriteFile(tmppath, originalFilename, fileFolder, pi);

            if(Width > 500 || Height > 500 || Extension.ToLower() == "png")
            {
                var bigFileName = FilePath.Split(new string[] { fileFolder }, StringSplitOptions.RemoveEmptyEntries).Last().Split('.').First();
                var thumbName = bigFileName + "_thubnail.jpg";
                try
                {
                    using (Image img = Image.FromFile(tmppath))
                    {
                        using (Image thumb = Resize(img, 500, 500))
                        {
                            thumb.Save(fileFolder + "//" + thumbName, ImageFormat.Jpeg);
                            ThumbnailFilePath = fileFolder + "//" + thumbName;
                        }
                    }
                }
                catch
                {
                    ThumbnailFilePath = FilePath;
                }

            }
            else
            {
                ThumbnailFilePath = FilePath;
            }
        }

        private static Image Resize(Image image, int width, int height)
        {
            var scale = Math.Min(height / (float)image.Height, width / (float)image.Width);
            return image.GetThumbnailImage((int)(image.Width * scale), (int)(image.Height * scale), () => false, IntPtr.Zero);
        }

        public override void ClearFile()
        {
            try
            {
                File.Delete(ThumbnailFilePath);
            }
            catch
            {

            }
            base.ClearFile();
        }

        public List<KeyValuePair<string,string>> Metadata()
        {
            if(FilePath != null)
            {
                using (Image img = Image.FromFile(FilePath))
                {
                    //return img.PropertyItems.Select(s => new KeyValuePair<string, string>(s.)).ToList();
                    //photolibrary toolkit
                }
            }
            return new List<KeyValuePair<string, string>>();
        }
    }
}
