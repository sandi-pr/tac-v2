using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.DataPortability
{
    public class TenantData
    {
        public string Name { get; set; }
        public List<UInt16> Users { get; set; } = new List<ushort>();
        public List<string> Entities { get; set; }
    }
}
