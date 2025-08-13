using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace MoltenCore.Data.DTO.DataPortability
{
    public class BackupsViewModel
    {
        public BackupsViewModel()
        {

        }

        public BackupsViewModel(string wwwroot)
        {
            Title = "Backup & Restore";
            Path = wwwroot + "//backups//";
        }
        string Path { get; set; }
        public string Title { get; set; }
        public List<BackupViewModel> Backups { get; set; } = new List<BackupViewModel>();

        public void Refresh()
        {
            if (!System.IO.Directory.Exists(Path))
            {
                System.IO.Directory.CreateDirectory(Path);
            }
            Backups = System.IO.Directory.EnumerateFileSystemEntries(Path).Where(w => w.EndsWith(".zip")).Select(s => new FileInfo(s)).Select(s => new BackupViewModel()
            {
                Created = s.CreationTime,
                Size = Math.Round((((decimal)s.Length / 1024) /1024), 2).ToString() + "MB",
                Path = s.FullName
            }).ToList();
            foreach (var item in Backups)
            {
                using (var zip = ZipFile.OpenRead(item.Path))
                {
                    item.Files = zip.Entries.Count;
                }
            }
        }

        public class BackupViewModel
        {
            public string Path { get; set; }
            public DateTime Created { get; set; }
            public string Size { get; set; }
            public int Files { get; set; }
        }
    }
}
