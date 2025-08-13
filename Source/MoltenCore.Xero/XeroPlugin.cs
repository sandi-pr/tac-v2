using MoltenCore.Data;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using MoltenCore.Web.UI;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xero.NetStandard.OAuth2.Client;
using Xero.NetStandard.OAuth2.Token;

namespace MoltenCore.Plugins.Xero
{
    public  class XeroPlugin : PluginBase
    {
        public override void Init()
        {            
            AccountingLogic.RegisterPlatform("Xero", typeof(XeroAccountingPlatform));
            CoreUI.AccountingViews.RegisterTab(typeof(XeroAccountingPlatform), new DetailsViewTab("Xero", WebIcon.Duotone.FileInvoice, (com) =>
            {
                var form = "Status";
                var settings = com.Session.GetTenantSetting(typeof(XeroTenantSettings)) as XeroTenantSettings;
                if (settings.XeroTenantName != null && settings.Status) { form = "XeroTenantName," + form; }
                var ret = new PocoDetailsViewTabFormPanel(settings, form, () =>
                {
                    com.Session.SetTenantSetting(settings);
                });
                return ret;
            }));
            CoreUI.AccountingViews.RegisterAction(typeof(XeroAccountingPlatform), new CoreLogic.TypeActions.EntityInstanceAction("Disconnect", WebIcon.Duotone.unlink, (ui, entity) =>
            {
                return "/xero/Disconnect";
            }), (session, tenant) => {
                var settings = ((SessionService)session).GetTenantSetting(typeof(XeroTenantSettings)) as XeroTenantSettings;
                if (settings.Status) { return true; }
                return false;
            });
            CoreUI.AccountingViews.RegisterAction(typeof(XeroAccountingPlatform), new CoreLogic.TypeActions.EntityInstanceAction("Connect", WebIcon.Duotone.Link, (ui, entity) =>
            {
                return "/xero/Connect";
            }), (session, tenant) => {
                var settings = ((SessionService)session).GetTenantSetting(typeof(XeroTenantSettings)) as XeroTenantSettings;
                if (settings.Status) { return false; }
                return true;
            });
            base.Init();
        }

        public static string GenerateLoginUrl(ISessionService session)
        {
            var httpClient = new HttpClient();
            var config = session.XeroSettings().ToConfig();
            config.State = session.CurrentTenant.Id.ToString();
            var client = new XeroClient(config, httpClient);
            var redirect_url = client.BuildLoginUri();
            return redirect_url;
        }

        public static async Task<XeroOAuth2Token> ParseCode(ISessionService session, string code)
        {
            var httpClient = new HttpClient();
            var config = session.XeroSettings().ToConfig();
            var client = new XeroClient(config, httpClient);
            var xeroToken = (XeroOAuth2Token)await client.RequestAccessTokenAsync(code);
            return xeroToken;
        }
    }
}
