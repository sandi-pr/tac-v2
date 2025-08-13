using MoltenCore.Data.DTO.Mobile;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class GetFolderModel
    {
        public string Path { get; set; }
    }

    public class GetFolderResponse
    {
        public MobileFileSystemEntry Contents { get; set; }
        public Exception Error { get; set; }
    }
}
