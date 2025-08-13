using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Audit
{
    public class SMSAudit
    {
        public string To { get; set; }
        public string From { get; set; }
        public string Message { get; set; }
        
    }
}
