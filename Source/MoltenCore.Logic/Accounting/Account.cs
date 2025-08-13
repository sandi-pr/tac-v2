using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class Account
    {
        public override string ToString()
        {
            return Name + " [" + Code + "] " + Description + " (" + TaxType + ")";
        }
        public string Name { get; set; }
        public string AccountID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string TaxType { get; set; }
    }
}
