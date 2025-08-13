using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile
{
    public class MobileFileSystemEntry
    {
        public string Path { get; set; }
        public bool Folder { get; set; }
        public long SizeKB { get; set; }
        public List<MobileFileSystemEntry> Contents { get; set; } = new List<MobileFileSystemEntry>();
        public DateTime Accessed { get; set; }
        public DateTime Updated { get; set; }
        public DateTime Created { get; set; }
    }
}
