using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class GetFileModel
    {
        public string Path { get; set; }
    }

    public class GetFileResponse
    {
        public byte[] Content { get; set; }
        public Exception Error { get; set; }
    }
}
