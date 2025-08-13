using Microsoft.AspNetCore.Mvc;
using MoltenCore.Logic;
using MoltenCore.Logic.Accounting;
using MoltenCore.Web.Controllers;
using MoltenCore.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Plugins.Xero
{
    public class XeroController : BaseController
    {
        public XeroController(SessionService session) : base(session)
        {
        }

        public async Task<IActionResult> Index()
        {            
            return View("/core/view/settings/accounting");
        }

        public async Task<IActionResult> Test()
        {
            var platform = new XeroAccountingPlatform(Session, Session.CurrentTenant);
            var contacts = await platform.GetContacts();
            if (contacts.Any())
            {
                var invoice = await platform.GetContact(contacts.First().ContactID);
            }
            var invoices = await platform.GetInvoices();
            if (invoices.Any())
            {
                var invoice = await platform.GetInvoice(invoices.First().InvoiceID);

                var invoice2 = await platform.GetInvoice(invoices.Last().InvoiceID);
            }
            var bills = await platform.GetBills();
            if (bills.Any())
            {
                var bill = await platform.GetBill(invoices.First().InvoiceID);
            }
            var accounts = await platform.GetAccounts();
            if (accounts.Any())
            {
                var acc = await platform.GetAccount(accounts.First().AccountID);
            }
            var users = await platform.GetAccountingUsers();
            var claims = await platform.GetExpenseClaims();

            //var claim = await platform.GetExpenseClaim(claims.First().ClaimID);

            var nclaim = new ExpenseClaim() { UserID = users.First().UserID };
            nclaim.Receipts.Add(new ClaimReceipt()
            {
                ContactID = contacts.First().ContactID,
                Date = DateTime.Now,
                Items = new List<LineItem>() { new LineItem() { AccountID = accounts.Last().AccountID, TaxType = accounts.Last().TaxType, Quantity = 1, UnitAmount = (decimal)11.99, Description = "test" } }
            });

            var nnclaim = await platform.CreateExpenseClaim(nclaim);

            //var newc = await platform.CreateContact(new Logic.AccountingPlatform.Contact() { EmailAddress = RandomString(5)+"@"+RandomString(5) + ".com", ContactNumber = "0747535754", IsCustomer = true, CompanyNumber = RandomString(10), FirstName = RandomString(8), Name = RandomString(8), LastName = RandomString(8) });

            var nvoice = new Invoice() { DueDate = DateTime.Now, Date = DateTime.Now, Contact = contacts.First(), InvoiceNumber = RandomString(8), Reference = RandomString(5) };
            int i = 0;
            while (i < 3)
            {
                nvoice.LineItems.Add(new LineItem() {  TaxAmount = (decimal)(1.99 * .2), Quantity = 1, Description = RandomString(8), AccountCode = accounts.First().Code, AccountID = accounts.First().AccountID, UnitAmount = (decimal)1.99 });
                i++;
            }
            var newinv = await platform.CreateInvoice(nvoice);
            return null;
        }

        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[Utility.RandomUtility.Random.Next(s.Length)]).ToArray());
        }
        public async Task<IActionResult> WebHook()
        {
            return View();
        }
        public async Task<IActionResult> LoginReturn()
        {
            var platform = new XeroAccountingPlatform(Session, Session.CurrentTenant);
            await platform.AuthCallback(Request);
            return Redirect("/core/view/settings/accounting");
        }

        public async Task<IActionResult> Connect()
        {
            var platform = new XeroAccountingPlatform(Session, Session.CurrentTenant);
            var redirectUrl = await platform.GetAuthUrl();
            return Redirect(redirectUrl);
        }

        public async Task<IActionResult> Disconnect()
        {
            var platform = new XeroAccountingPlatform(Session, Session.CurrentTenant);
            platform.Disconnect();
            return Redirect("/core/view/settings/accounting");
        }
    }
}
