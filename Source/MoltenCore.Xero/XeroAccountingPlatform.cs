using Microsoft.AspNetCore.Http;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Logic.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xero.NetStandard.OAuth2.Api;
using Xero.NetStandard.OAuth2.Client;
using Xero.NetStandard.OAuth2.Config;
using Xero.NetStandard.OAuth2.Token;

namespace MoltenCore.Plugins.Xero
{
    public class XeroAccountingPlatform : AccountingPlatform
    {
        public XeroAccountingPlatform(ISessionService session, Tenant tenant) : base(session, tenant)
        {
            TenantSettings = Tenant.XeroSettings(session);
            SystemSettings = session.XeroSettings();
            Client = new XeroClient(SystemSettings.ToConfig());
        }

        XeroClient Client { get; set; }
        XeroSystemSettings SystemSettings { get; set; }
        XeroTenantSettings TenantSettings { get; set; }

        public override async Task<string> GetAuthUrl()
        {
            return Client.BuildLoginUri();
        }

        public override async Task<string> AuthCallback(HttpRequest request)
        {
            var code = request.Query["code"];
            var token = await Client.RequestAccessTokenAsync(code);
            TenantSettings.AccessToken = token?.AccessToken;
            TenantSettings.Status = true;
            TenantSettings.RefreshToken = token?.RefreshToken;
            TenantSettings.ExpiresAtUtc = token?.ExpiresAtUtc ?? default(DateTime);
            TenantSettings.IdToken = token?.IdToken;
            TenantSettings.XeroTenantId = token.Tenants.FirstOrDefault()?.TenantId.ToString();
            TenantSettings.XeroTenantName = token.Tenants.FirstOrDefault()?.TenantName.ToString();
            new TenantLogic().SetTenantSetting(Session, Tenant, TenantSettings);
            return TenantSettings.AccessToken;
        }

        public async Task<List<global::Xero.NetStandard.OAuth2.Models.Tenant>> Tenants()
        {
            var tenants = await Client.GetConnectionsAsync(TenantSettings);
            return tenants.ToList();
        }

        public async Task RefreshToken()
        {
            if (TenantSettings.ExpiresAtUtc < DateTime.UtcNow)
            {
                await Client.RefreshAccessTokenAsync(TenantSettings);
                new TenantLogic().SetTenantSetting(Session, Tenant, TenantSettings);
            }
        }

        public override string GetBillUrl(string billId)
        {
            return "https://go.xero.com/AccountsPayable/View.aspx?InvoiceID=" + billId;
        }

        public override string GetContactUrl(string contactId)
        {
            return "https://go.xero.com/Contacts/View/" + contactId;
        }

        public override string GetInvoiceUrl(string invoiceId)
        {
            return "https://go.xero.com/AccountsReceivable/View.aspx?invoiceid=" + invoiceId;
        }

        public override async Task<List<TaxRate>> TaxRates()
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetTaxRatesAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId);
            return model?._TaxRates.Where(w => w.Status == global::Xero.NetStandard.OAuth2.Model.Accounting.TaxRate.StatusEnum.ACTIVE).Select(s => TaxtRateModel(s)).ToList();
        }

        public override async Task<Contact> GetContact(string id)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetContactAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new Guid(id));
            return ContactModel(model._Contacts.FirstOrDefault());
        }

        public override async Task<Account> GetAccount(string id)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetAccountAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new Guid(id));
            return AccountModel(model._Accounts.FirstOrDefault());
        }

        public override async Task<List<Account>> GetAccounts()
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetAccountsAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId);
            return model?._Accounts.Select(s => AccountModel(s)).ToList();
        }

        public override async Task<List<Contact>> GetContacts()
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetContactsAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId);
            return model?._Contacts.Select(s => ContactModel(s)).ToList();
        }

        internal void Disconnect()
        {
            TenantSettings.Status = false;
            new TenantLogic().SetTenantSetting(Session, Tenant, TenantSettings);
        }

        public override async Task<List<Invoice>> GetInvoices()
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetInvoicesAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId);
            return model?._Invoices.Where(w => w.Type == global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice.TypeEnum.ACCREC).Select(s => InvoiceModel(s)).ToList();
        }

        public override async Task<List<Invoice>> GetBills()
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetInvoicesAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId);
            return model?._Invoices.Where(w => w.Type == global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice.TypeEnum.ACCPAY).Select(s => InvoiceModel(s)).ToList();
        }


        public override async Task<Invoice> GetBill(string id)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetInvoiceAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new Guid(id));
            return InvoiceModel(model._Invoices.FirstOrDefault());
        }
        public override async Task<Invoice> GetInvoice(string id)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetInvoiceAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new Guid(id));
            return InvoiceModel(model._Invoices.FirstOrDefault());
        }

        public override async Task<Invoice> CreateBill(Invoice model)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var result = await api.CreateInvoicesAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new global::Xero.NetStandard.OAuth2.Model.Accounting.Invoices()
            {
                _Invoices = new List<global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice>()
                {
                    new global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice()
                    {
                        Status = global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice.StatusEnum.AUTHORISED,
                        Type =  global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice.TypeEnum.ACCPAY,
                         InvoiceNumber = model.InvoiceNumber,
                          Reference = model.Reference,
                           DueDate = model.DueDate,
                            Date = model.Date,
                             Contact = new global::Xero.NetStandard.OAuth2.Model.Accounting.Contact(){
                              ContactID = new Guid(model.Contact.ContactID)
                             },
                              LineItems = model.LineItems.Select(s => new global::Xero.NetStandard.OAuth2.Model.Accounting.LineItem(){
                                  AccountID = new Guid(s.AccountID),
                                   Description = s.Description,
                                   TaxType = s.TaxType,
                                    Quantity = s.Quantity,
                                    UnitAmount = s.UnitAmount,
                                    TaxAmount = s.TaxAmount,
                              }).ToList(),

                    }
                }
            });
            if (result._Invoices.Any())
            {
                return result._Invoices.Select(s => InvoiceModel(s)).FirstOrDefault();
            }
            return null;
        }

        public override async Task<Contact> CreateContact(Contact model)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var result = await api.CreateContactsAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new global::Xero.NetStandard.OAuth2.Model.Accounting.Contacts()
            {
                _Contacts = new List<global::Xero.NetStandard.OAuth2.Model.Accounting.Contact>()
                {
                    new global::Xero.NetStandard.OAuth2.Model.Accounting.Contact()
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        EmailAddress = model.EmailAddress,
                        ContactNumber = model.ContactNumber,
                        Name = model.Name,
                        IsCustomer = model.IsCustomer,
                        IsSupplier = model.IsSupplier,
                    }
                }
            });
            if (result._Contacts.Any())
            {
                return result._Contacts.Select(s => ContactModel(s)).FirstOrDefault();
            }
            return null;
        }
        public override async Task<AccountingUser> GetAccountingUser(string id)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetUserAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new Guid(id));
            return UserModel(model._Users.FirstOrDefault());
        }

        private AccountingUser UserModel(global::Xero.NetStandard.OAuth2.Model.Accounting.User? user)
        {
            var ret = new AccountingUser();

            ret.FirstName = user.FirstName;
            ret.LastName = user.LastName;
            ret.EmailAddress = user.EmailAddress;
            ret.UserID = user.UserID;
            return ret;
        }

        public override async Task<List<AccountingUser>> GetAccountingUsers()
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetUsersAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId);
            return model?._Users.Select(s => UserModel(s)).ToList();
        }
        public override async Task<ExpenseClaim> CreateExpenseClaim(ExpenseClaim claim)
        {
            await RefreshToken();
            var api = new AccountingApi();

            var recs = claim.Receipts.Select(s => new global::Xero.NetStandard.OAuth2.Model.Accounting.Receipt()
            {
                Contact = new global::Xero.NetStandard.OAuth2.Model.Accounting.Contact() { ContactID = new Guid(s.ContactID) },
                User = new global::Xero.NetStandard.OAuth2.Model.Accounting.User() { UserID = claim.UserID },
                LineItems = s.Items.Select(x => new global::Xero.NetStandard.OAuth2.Model.Accounting.LineItem()
                {
                    
                    AccountID = new Guid(x.AccountID),
                    Description = x.Description,
                    TaxType = x.TaxType,
                    UnitAmount = x.UnitAmount,
                    Quantity = x.Quantity,
                }).ToList()
            });

             var recs2 = await api.CreateReceiptAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new global::Xero.NetStandard.OAuth2.Model.Accounting.Receipts()
              {
                  
                  _Receipts = recs.ToList()
              });

            var result = await api.CreateExpenseClaimsAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new global::Xero.NetStandard.OAuth2.Model.Accounting.ExpenseClaims()
            {
                _ExpenseClaims = new List<global::Xero.NetStandard.OAuth2.Model.Accounting.ExpenseClaim>() {
                    new global::Xero.NetStandard.OAuth2.Model.Accounting.ExpenseClaim(){
                         User = new global::Xero.NetStandard.OAuth2.Model.Accounting.User(){ UserID = claim.UserID },
                          Receipts = recs2._Receipts
                    }
                }
            });
            if (result._ExpenseClaims.Any())
            {
                return result._ExpenseClaims.Select(s => ExpenseClaimModel(s)).FirstOrDefault();
            }
            return null;
        }

        public override async Task<ExpenseClaim> GetExpenseClaim(string id)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var model = await api.GetExpenseClaimAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new Guid(id));
            return ExpenseClaimModel(model._ExpenseClaims.FirstOrDefault());
        }

        private ExpenseClaim ExpenseClaimModel(global::Xero.NetStandard.OAuth2.Model.Accounting.ExpenseClaim? claim)
        {
            var ret = new ExpenseClaim();

            ret.UserID = claim.User.UserID;
            ret.Total = claim.Total;
            ret.ReportingDate = claim.ReportingDate;
            ret.Status = claim.Status.ToString();
            ret.AmountPaid = claim.AmountPaid;
            ret.ClaimID = claim.ExpenseClaimID?.ToString();
            foreach(var r in claim.Receipts ?? new List<global::Xero.NetStandard.OAuth2.Model.Accounting.Receipt>())
            {
                ret.Receipts.Add(ReceiptModel(r));
            }

            return ret;
        }

        private ClaimReceipt ReceiptModel(global::Xero.NetStandard.OAuth2.Model.Accounting.Receipt r)
        {
            var ret = new ClaimReceipt();

            ret.ContactID = r.Contact?.ContactID?.ToString();
            ret.Total = r.Total;
            ret.Date = r.Date;
            ret.ReceiptID = r.ReceiptID?.ToString();
            foreach(var item in r.LineItems ?? new List<global::Xero.NetStandard.OAuth2.Model.Accounting.LineItem>())
            {
                ret.Items.Add(LineItemModel(item));
            }
            return ret;
        }

        public override async Task<List<ExpenseClaim>> GetExpenseClaims()
        {
            await RefreshToken();
            var api = new AccountingApi(); 
            var model = await api.GetExpenseClaimsAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId);
            return model?._ExpenseClaims.Select(s => ExpenseClaimModel(s)).ToList();
        }

        public override async Task<Invoice> CreateInvoice(Invoice model)
        {
            await RefreshToken();
            var api = new AccountingApi();
            var result = await api.CreateInvoicesAsync(TenantSettings.AccessToken, TenantSettings.XeroTenantId, new global::Xero.NetStandard.OAuth2.Model.Accounting.Invoices()
            {
                _Invoices = new List<global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice>()
                {
                    new global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice()
                    {
                        Status = global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice.StatusEnum.AUTHORISED,
                        Type =  global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice.TypeEnum.ACCREC,
                         InvoiceNumber = model.InvoiceNumber,
                         
                          Reference = model.Reference,
                           DueDate = model.DueDate, 
                            Date = model.Date,
                             Contact = new global::Xero.NetStandard.OAuth2.Model.Accounting.Contact(){ 
                              ContactID = new Guid(model.Contact.ContactID)
                             },
                              LineItems = model.LineItems.Select(s => new global::Xero.NetStandard.OAuth2.Model.Accounting.LineItem(){ 
                                  AccountID = new Guid(s.AccountID),
                                   Description = s.Description,
                                   TaxType = s.TaxType,
                                    Quantity = s.Quantity,
                                    UnitAmount = s.UnitAmount,
                                    TaxAmount = s.TaxAmount,
                              }).ToList(),

                    }
                }
            });
            if (result._Invoices.Any())
            {
                return result._Invoices.Select(s => InvoiceModel(s)).FirstOrDefault();
            }
            return null;
        }
        private TaxRate TaxtRateModel(global::Xero.NetStandard.OAuth2.Model.Accounting.TaxRate s)
        {
            var ret = new TaxRate();

            ret.Name = s.Name;
            ret.Rate = s.DisplayTaxRate.GetValueOrDefault();
            ret.CanApplyToRevenue = s.CanApplyToRevenue.GetValueOrDefault();
            ret.CanApplyToExpenses = s.CanApplyToExpenses.GetValueOrDefault();
            ret.TaxType = s.TaxType;
            return ret;
        }

        private Account AccountModel(global::Xero.NetStandard.OAuth2.Model.Accounting.Account s)
        {
            var ret = new Account();

            ret.Name = s.Name;
            ret.AccountID = s.AccountID.ToString();
            ret.Code = s.Code;
            ret.Description = s.Description;
            ret.TaxType = s.TaxType;

            return ret;
        }
        private Contact ContactModel(global::Xero.NetStandard.OAuth2.Model.Accounting.Contact s)
        {
            var ret = new Contact();
            ret.FirstName = s.FirstName;
            ret.LastName = s.LastName;
            ret.CompanyNumber = s.CompanyNumber;
            ret.EmailAddress = s.EmailAddress;
            ret.Website = s.Website;
            ret.ContactID = s.ContactID?.ToString();
            ret.ContactNumber = s.ContactNumber;
            ret.IsCustomer = s.IsCustomer;
            ret.IsSupplier = s.IsSupplier;
            ret.Name = s.Name;
            return ret;
        }

        private Invoice InvoiceModel(global::Xero.NetStandard.OAuth2.Model.Accounting.Invoice s)
        {
            var ret = new Invoice();
            ret.Reference = s.Reference;
            ret.DueDate = s.DueDate;
            ret.Date = s.Date;
            ret.AmountDue = s.AmountDue;
            ret.AmountPaid = s.AmountPaid;
            ret.AmountCredited = s.AmountCredited;
            ret.Contact = ContactModel(s.Contact);
            ret.FullyPaidOnDate = s.FullyPaidOnDate;
            ret.InvoiceID = s.InvoiceID?.ToString();
            ret.InvoiceNumber = s.InvoiceNumber;
            ret.Total = s.Total;
            ret.TotalTax = s.TotalTax;
            ret.SubTotal = s.SubTotal;

            foreach(var lineItem in s.LineItems)
            {
                ret.LineItems.Add(LineItemModel(lineItem));
            }

            return ret;
        }
        private LineItem LineItemModel(global::Xero.NetStandard.OAuth2.Model.Accounting.LineItem s)
        {
            var ret = new LineItem();

            ret.Quantity = s.Quantity;
            ret.AccountID = s.AccountID?.ToString();
            ret.TaxType = s.TaxType;
            ret.AccountCode = s.AccountCode;
            ret.Description = s.Description;
            ret.DiscountAmount = s.DiscountAmount;
            ret.DiscountRate = s.DiscountRate;
            ret.ItemCode = s.ItemCode;
            ret.LineAmount = s.LineAmount;
            ret.LineItemID = s.LineItemID?.ToString();
            ret.TaxAmount = s.TaxAmount;
            ret.UnitAmount = s.UnitAmount;

            return ret;
        }
   

        public class XeroTenant
        {
            public XeroTenant(global::Xero.NetStandard.OAuth2.Models.Tenant s)
            {
               
            }
        }
    }
}
