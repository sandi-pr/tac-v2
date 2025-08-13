using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile
{
    public class MobilePageMeta
    {
        public string Name { get; set; }
        public string FullName { get; set; }
        public List<Constructor> Constructors { get; set; } = new List<Constructor>();


        public class Constructor
        {
            public List<Argument> Arguments { get; set; } = new List<Argument>();
            public override string ToString()
            {
                return String.Join(" ,", Arguments.Select(s => s.ToString()));
            }
            public class Argument
            {
                public string Name { get; set; }
                public int Index { get; set; }
                public string Type { get; set; }
                public string Assembly { get; set; }

                public override string ToString()
                {
                    return Type + " " + Name;
                }
            }
        }
    }
}
