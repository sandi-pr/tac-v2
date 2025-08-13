using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public  class AccountingLogic
    {
        ISessionService Session { get; set; }
        Tenant Tenant { get; set; }
        public static Dictionary<string,Type> RegisteredPlatforms = new Dictionary<string,Type>();
        public AccountingLogic(ISessionService session, Tenant tenant = null)
        {
            Session = session;
            Tenant = tenant ?? session.CurrentTenant;
        }

        public List<KeyValuePair<string,Type>> Platforms()
        {
            return RegisteredPlatforms.ToList();
        }

        public List<TenantAccountingAccount> Accounts(bool reload = false)
        {
            var ac = Tenant.AccountingAccounts(Session);
            if (!ac.Any() || reload)
            {
                var done = false;
                var ret = new List<TenantAccountingAccount>();
                Task.Run(async () =>
                {
                    try
                    {
                        var all = await CurrentPlatform().GetAccounts();
                        ret = all.Select(s => new TenantAccountingAccount() { AccountId = s.AccountID.ToString(), Code = s.Code, Name = s.Name, Description = s.Description, TaxType = s.TaxType }).ToList();
                        Tenant.SetAccountingAccounts(Session, ret);
                    }
                    catch(Exception e) 
                    {
                    }
                    done = true;
                });
                while (!done)
                {
                    Thread.Sleep(50);
                }
                return ret;
            }
            return ac;
        }

        public List<TenantAccountingUser> Users(bool reload = false)
        {
            var ac = Tenant.AccountingUsers(Session);
            if (!ac.Any() || reload)
            {
                var done = false;
                var ret = new List<TenantAccountingUser>();
                Task.Run(async () =>
                {
                    try
                    {
                        var all = await CurrentPlatform().GetAccountingUsers();
                        ret = all.Select(s => new TenantAccountingUser() { FirstName = s.FirstName, LastName = s.LastName, EmailAddress = s.EmailAddress, UserID = s.UserID }).ToList();
                        Tenant.SetAccountingUsers(Session, ret);
                    }
                    catch { }
                    done = true;
                });
                while (!done)
                {
                    Thread.Sleep(50);
                }
                return ret;
            }
            return ac;
        }

        public List<TenantAccountingTaxRate> TaxRates(bool reload = false)
        {
            var ac = Tenant.AccountingTaxRates(Session);
            if (!ac.Any() || reload)
            {
                var done = false;
                var ret = new List<TenantAccountingTaxRate>();
                Task.Run(async () =>
                {
                    try
                    {
                        var all = await CurrentPlatform().TaxRates();
                        ret = all.Select(s => new TenantAccountingTaxRate() { Type = s.TaxType, Name = s.Name, Expense = s.CanApplyToExpenses, Revenue = s.CanApplyToRevenue, Rate = s.Rate}).ToList();
                        Tenant.SetAccountingTaxRates(Session, ret);
                    }
                    catch { }
                    done = true;
                });
                while (!done)
                {
                    Thread.Sleep(50);
                }
                return ret;
            }
            return ac;
        }

        public void SetPlatform(Accounting.AccountingPlatform platform)
        {
            var settings = Settings();
            settings.AccountingPlatform = platform.GetType().Name;
            new TenantLogic().SetTenantSetting(Session, Tenant, settings);
        }
        public AccountingPlatform CurrentPlatform()
        {
            var settings = Settings();
            if(settings.AccountingPlatform != null)
            {
                var t = RegisteredPlatforms.FirstOrDefault(f => f.Value.Name == settings.AccountingPlatform).Value;
                if (t != null)
                {
                    return Activator.CreateInstance(t, new object[] { Session,Tenant }) as AccountingPlatform;
                }
            }
            return null;
        }

        public TenantAccountingSettings Settings()
        {
            return Tenant.AccountingSettings(Session);
        }

        public static void RegisterPlatform(string name, Type type)
        {
            RegisteredPlatforms.Add(name, type);
        }
    }
}
