using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class TaxRate
    {
        public string TaxType { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }
        public bool CanApplyToRevenue { get; set; }
        public bool CanApplyToExpenses { get; set; }

        public override string ToString()
        {
            return Name + " [" + Rate + "]";
        }
     
    }
}
