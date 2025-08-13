using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class CommunicationOption
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public CommunicationMethods Method { get; set; } 
        public string EntityId { get; set; }
    }
}
