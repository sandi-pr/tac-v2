using Microsoft.AspNetCore.Http;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public interface IAccountingEntity
    {
        string AccountingId { get; set; }
    }

    public interface IAccountingInvoice : IAccountingEntity
    {

    }

    public interface IAccountingBill : IAccountingEntity
    {

    }

    public interface IAccountingExpenseClaim : IAccountingEntity
    {

    }

    public interface IAccountingContact : IAccountingEntity
    {

    }

    public interface IAccountingLineItem : IAccountingEntity
    {

    }



    public class AccountingPlatform
    { 
        public AccountingPlatform(ISessionService session, Tenant tenant)
        {
            Tenant = tenant;
            Session = session;
        }
        public Tenant Tenant { get; set; }
        public ISessionService Session { get; set; }
 
        public virtual async Task<Invoice> GetInvoice(string id)
        {
            return null;
        }

        public virtual async Task<string> GetAuthUrl()
        {
            return null;
        }

        public virtual async Task<string> AuthCallback( HttpRequest request)
        {
            return null;
        }


        public virtual async Task<Invoice> GetBill(string id)
        {
            return null;
        }

        public virtual async Task<Contact> GetContact(string id)
        {
            return null;
        }

        public virtual async Task<Account> GetAccount(string id)
        {
            return null;
        }

        public virtual async Task<List<Invoice>> GetInvoices()
        {
            return null;
        }

        public virtual async Task<List<Invoice>> GetBills()
        {
            return null;
        }

        public virtual async Task<List<Contact>> GetContacts()
        {
            return null;
        }

        public virtual async Task<List<Account>> GetAccounts()
        {
            return null;
        }

        public virtual async Task<List<ExpenseClaim>> GetExpenseClaims()
        {
            return null;
        }

        public virtual async Task<ExpenseClaim> GetExpenseClaim(string id)
        {
            return null;
        }

        public virtual async Task<List<TaxRate>> TaxRates()
        {
            return null;
        }

        public virtual async Task<Invoice> CreateInvoice(Invoice model)
        {
            return null;
        }

        public virtual async Task<Invoice> CreateBill(Invoice model)
        {
            return null;
        }

        public virtual async Task<Contact> CreateContact(Contact model)
        {
            return null;
        }

        public virtual async Task<ExpenseClaim> CreateExpenseClaim(ExpenseClaim model)
        {
            return null;
        }

        public virtual async Task<List<AccountingUser>> GetAccountingUsers()
        {
            return null;
        }

        public virtual async Task<AccountingUser> GetAccountingUser(string id)
        {
            return null;
        }

        public virtual string GetBillUrl(string billId)
        {
            return null;
        }

        public virtual string GetInvoiceUrl(string invoiceId)
        {
            return null;
        }

        public virtual string GetContactUrl(string contactId)
        {
            return null;
        }
    }
}
