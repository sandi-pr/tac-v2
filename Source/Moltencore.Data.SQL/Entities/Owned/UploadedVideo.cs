using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]
    public class UploadedVideo : UploadedFile
    {
        public UploadedVideo() { }
        public int Width { get; set; }
        public int Height { get; set; }
        public TimeSpan Duration { get; set; }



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
