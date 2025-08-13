using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.DataPortability
{
    public class UserData
    {
        public string Id { get; set; }

        public List<PropertyData> Properties { get; set; } = new List<PropertyData>();
        public int Ref { get; set; }
        public List<string> Roles { get; set; }
        public List<string> Files { get; set; } = new List<string>();
    }
}
