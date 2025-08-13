using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Interactions
{
    public class RequestLogModel
    {
        public int MaxLines { get; set; }
        public bool ClearAfter { get; set; }
    }
}
