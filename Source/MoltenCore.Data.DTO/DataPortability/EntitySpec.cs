using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.DataPortability
{
    public class EntitySpec
    {
        public string Nmae { get; set; }
        public List<EntityPropertySpec> Properties { get; set; }
    }
}
