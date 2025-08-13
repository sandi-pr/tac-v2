using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class EntityImage
    {
        public string Url { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public long Size { get; set; }
        public string Extension { get; set; }
        public string ThumbUrl { get; set; }
    }
}
