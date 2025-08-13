using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class ExpenseClaim
    {
        public Guid? UserID { get; set; }
        public decimal? Total { get; set; }
        public DateTime? ReportingDate { get; set; }
        public string Status { get; set; }
        public decimal? AmountPaid { get; set; }
        public List<ClaimReceipt> Receipts { get; set; } = new List<ClaimReceipt>();
        public string ClaimID { get; set; }

        public override string ToString()
        {
            return Total + " " + Status;
        }

    }

    public class ClaimReceipt
    {
        public string ContactID { get; set; }
        public decimal? Total { get; set; }
        public DateTime? Date { get; set; }
        public List<LineItem> Items { get; set; } = new List<LineItem>();
        public string ReceiptID { get; set; }
    }
}
