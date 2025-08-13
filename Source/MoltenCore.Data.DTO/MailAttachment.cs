using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class MailAttachment
    {
        public string Filename { get; set; }
        public byte[] File { get; set; }
    }
}
