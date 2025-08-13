using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class LineItem
    {
        public override string ToString()
        {
            return Description + " " + UnitAmount + " x " + Quantity + " = " + LineAmount + " [" + AccountCode + "]";
        }
        public decimal? Quantity { get; set; }
        public string AccountID { get; set; }
        public string TaxType { get; set; }
        public string AccountCode { get; set; }
        public string Description { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountRate { get; set; }
        public string ItemCode { get; set; }
        public decimal? LineAmount { get; set; }
        public string LineItemID { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? UnitAmount { get; set; }
    }
}
