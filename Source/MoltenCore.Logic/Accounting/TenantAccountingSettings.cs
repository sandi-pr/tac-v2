using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic.Accounting
{
    public class TenantAccountingSettings : IDataStoreEntity
    {
        [ListSource(typeof(AccountingPlatformListSource))]
        public string AccountingPlatform { get; set; }

        public class AccountingPlatformListSource : IListSource
        {
            public List<ListItem> Items(object session, object context)
            {
                var items = new AccountingLogic(session as ISessionService).Platforms();
                return items.Select(s => new ListItem(s.Key, s.Value.Name)).ToList();
            }
        }
    }


    public class TenantAccountingUser : IDataStoreEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public Guid? UserID { get; set; }
    }

    public class TenantAccountingAccount : IDataStoreEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string AccountId { get; set; }
        public string Description { get; set; }
        public string TaxType { get; set; }
    }

    public class TenantAccountingTaxRate : IDataStoreEntity
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal Rate { get; set; }
        public bool Revenue { get; set; }
        public bool Expense { get; set; }
    }

    public static class TenantAccountingExtensions
    {
        public static TenantAccountingSettings AccountingSettings(this Tenant tenant, ISessionService session)
        {
            return tenant.TenantLogic().GetTenantSetting<TenantAccountingSettings>(session, tenant);
        }

        public static List<TenantAccountingAccount> AccountingAccounts(this Tenant tenant, ISessionService session)
        {
            var dslogic = new DataStoreLogic(session);
            var ret = dslogic.GetAll<TenantAccountingAccount>(tenant, "AccountingAccounts");
            return ret;
        }

        public static List<TenantAccountingTaxRate> AccountingTaxRates(this Tenant tenant, ISessionService session)
        {
            var dslogic = new DataStoreLogic(session);
            var ret = dslogic.GetAll<TenantAccountingTaxRate>(tenant, "AccountingTaxRates");
            return ret;
        }

        public static List<TenantAccountingUser> AccountingUsers(this Tenant tenant, ISessionService session)
        {
            var dslogic = new DataStoreLogic(session);
            var ret = dslogic.GetAll<TenantAccountingUser>(tenant, "AccountingUsers");
            return ret;
        }

        public static bool ClearAccountingAccounts(this Tenant tenant, ISessionService session)
        {
            var dslogic = new DataStoreLogic(session);
            return dslogic.DeleteAll<TenantAccountingAccount>(tenant, "AccountingAccounts");
        }

        public static bool ClearAccountingTaxRates(this Tenant tenant, ISessionService session)
        {
            var dslogic = new DataStoreLogic(session);
            return dslogic.DeleteAll<TenantAccountingAccount>(tenant, "AccountingTaxRates");
        }

        public static bool ClearAccountingUsers(this Tenant tenant, ISessionService session)
        {
            var dslogic = new DataStoreLogic(session);
            return dslogic.DeleteAll<TenantAccountingUser>(tenant, "AccountingUsers");
        }

        public static bool SetAccountingAccounts(this Tenant tenant, ISessionService session, List<TenantAccountingAccount> accounts)
        {
            ClearAccountingAccounts(tenant, session);

            var dslogic = new DataStoreLogic(session);
            var delete = dslogic.DeleteAll<TenantAccountingAccount>(tenant, "AccountingAccounts");
            foreach (var account in accounts)
            {
                dslogic.Save(account.Code, account, tenant, "AccountingAccounts");
            }
            return true;
        }

        public static bool SetAccountingTaxRates(this Tenant tenant, ISessionService session, List<TenantAccountingTaxRate> rates)
        {
            ClearAccountingAccounts(tenant, session);

            var dslogic = new DataStoreLogic(session);
            var delete = dslogic.DeleteAll<TenantAccountingTaxRate>(tenant, "AccountingTaxRates");
            foreach (var rate in rates)
            {
                dslogic.Save(rate.Name, rate, tenant, "AccountingTaxRates");
            }
            return true;
        }

        public static bool SetAccountingUsers(this Tenant tenant, ISessionService session, List<TenantAccountingUser> users)
        {
            ClearAccountingAccounts(tenant, session);

            var dslogic = new DataStoreLogic(session);
            var delete = dslogic.DeleteAll<TenantAccountingTaxRate>(tenant, "AccountingUsers");
            foreach (var user in users)
            {
                dslogic.Save(user.EmailAddress, user, tenant, "AccountingUsers");
            }
            return true;
        }
    }

}
