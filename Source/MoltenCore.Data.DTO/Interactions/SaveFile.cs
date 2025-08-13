using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class SaveFileModel
    {
        public string Directory { get; set; }
        public string Filename { get; set; }
        public byte[] Content { get; set; }
    }

    public class SaveFileResponse
    {
        public bool Success { get; set; }
        public Exception Error { get; set; }
    }
}
