using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class Contact
    {
        public Contact()
        {
        }

        public bool? IsSupplier { get; set; }
        public bool? IsCustomer { get; set; }
        public string ContactNumber { get; set; }
        public string ContactID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyNumber { get; set; }
        public string EmailAddress { get; set; }
        public string Website { get; set; }
        public string Name { get; set; }
    }
}
