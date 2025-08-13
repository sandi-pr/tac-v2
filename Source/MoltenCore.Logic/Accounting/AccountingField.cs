using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class AccountingField : CoreAttribute
    {
        public AccountingFieldType Type { get; set; }
        public AccountingField(AccountingFieldType type)
        {
            Type = type;
        }
    }

    public enum AccountingFieldType
    {
        Name,
        Email,
        Phone,
        Quanitity,
        UnitCost,
        AccountId,
        ContactId,
        LineItems,
        Reference,
        Number,
        DueDate,
        InvoiceDate,
        TaxType,
        AccountingUser
    }
}
