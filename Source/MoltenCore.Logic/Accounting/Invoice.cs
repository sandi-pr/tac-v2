using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class Invoice
    {
        public override string ToString()
        {
            return InvoiceNumber + " [" + Total + "]";
        }
        public Invoice()
        {
        }

        public string Reference { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? Date { get; set; }
        public decimal? AmountDue { get; set; }
        public decimal? AmountPaid { get; set; }
        public decimal? AmountCredited { get; set; }
        public DateTime? FullyPaidOnDate { get; set; }
        public string InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal? Total { get; set; }
        public decimal? TotalTax { get; set; }
        public decimal? SubTotal { get; set; }
        public Contact Contact { get; set; }
        public List<LineItem> LineItems { get; set; } = new List<LineItem>();
    }
}
