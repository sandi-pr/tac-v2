using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class FileUpload : InteractionBase
    {
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string Button { get; set; } = "";
    }

    public class FileUploadResponse
    {
        public byte[] File { get; set; }
        public bool Confirmed { get; set; }
        public string Filename { get; set; }
        public FileUploadResponse(byte[] data = null, bool confirm = false)
        {
            File = data;
            Confirmed = confirm;
        }
    }
}
