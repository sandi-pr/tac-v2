using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xero.NetStandard.OAuth2.Token;

namespace MoltenCore.Plugins.Xero
{
    public class XeroTenantSettings : IDataStoreEntity, IXeroToken
    {
        [ReadOnly, BoolStyle( BoolStyle.Styles.Custom,"Connected","Disconnected")]
        public bool Status { get; set; }
        public string XeroTenantId { get; set; }
        [ReadOnly]
        public string XeroTenantName { get; set; }
        public string AccessToken { get; set; }
        public string IdToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public List<global::Xero.NetStandard.OAuth2.Models.Tenant> Tenants { get; set; }
    }

    public class XeroSystemSettings : IDataStoreEntity
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string CallbackUrl { get; set; }
        public string Scope { get; set; }
        public string AppName { get; set; }
        public string State { get; set; }

        public static XeroSystemSettings DefaultSettings = new XeroSystemSettings();

        internal global::Xero.NetStandard.OAuth2.Config.XeroConfiguration ToConfig()
        {
            return new global::Xero.NetStandard.OAuth2.Config.XeroConfiguration() { AppName = AppName, CallbackUri = new Uri(CallbackUrl), ClientId = ClientId, ClientSecret = ClientSecret, Scope = Scope, State = State };
        }
    }


    public static class XeroSettingsExtensionMethods
    {
        public static XeroSystemSettings XeroSettings(this ISessionService session)
        {
            var dsLogic = new DataStoreLogic(session);
            var ret = dsLogic.Get<XeroSystemSettings>("XeroSystemSettings", typeof(XeroSystemSettings).Name);
            if (ret == null) { ret = XeroSystemSettings.DefaultSettings; }
            return ret;
        }
        public static XeroTenantSettings XeroSettings(this Tenant tenant, ISessionService session)
        {
            return tenant.TenantLogic().GetTenantSetting<XeroTenantSettings>(session, tenant);
        }
    }
}
