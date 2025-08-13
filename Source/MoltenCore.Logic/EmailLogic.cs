using MoltenCore.Constants.Enums;
using MoltenCore.Data;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Utility.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public  class EmailLogic
    {
        public static MailSender MailSender(ISessionService session, Tenant tenant)
        {
            var comms = Settings.Current().Comms;
            IEmailProvider mailProvider = null;
            if (tenant == null || tenant.EmailProvider == Tenant.EmailProviders.System)
            {
                mailProvider = new SMTPProvider(comms.Hostname, comms.Port, comms.Username, comms.Password, comms.FromAddress, tenant?.EmailSignoff ?? comms.SenderName, comms.SSL);
            }
            else if (tenant.EmailProvider == Tenant.EmailProviders.CustomSMTP)
            {
                mailProvider = new SMTPProvider(tenant.SMTPServer, tenant.SMTPPort, tenant.SMTPUsername, tenant.SMTPPassword, tenant.SMTPSender, tenant?.EmailSignoff ?? tenant.SMTPSender, tenant.SMTPSSL);
            }
            else if (tenant.EmailProvider == Tenant.EmailProviders.Exchange)
            {
                mailProvider = new ExchangeProvider(tenant.ExchangeUsername,tenant.ExchangePassword, tenant.ExchangeUrl);
            }
            return new MailSender(mailProvider);
        }

        private static string LogoUrl(ISessionService session, Tenant tenant)
        {
            var customLogo = tenant?.Logo?.FilePath;
            if (customLogo != null) { customLogo = session.ConvertToWebPath(customLogo); }
            return customLogo ?? Type.GetType("MoltenCore.Web.UI.CoreUI+AssetPaths, MoltenCore.Web.UI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null").GetField("LogoTextUrl").GetValue(null)?.ToString();
        }

        public static string DefaultTemplate(ISessionService session, Tenant tenant)
        {
            var templates = CoreData.EmailTemplates.GetResource("EmailTemplates.Default.html");
            return templates.Replace("[url]", Settings.Current().Platform.RootUrl)
                    .Replace("[buttons]", "")
                    .Replace("[platformowner]", Settings.Current().Platform.Owner)
                    .Replace("[platformname]", Settings.Current().Platform.Name)
                     .Replace("[logo]", LogoUrl(session, tenant))
                     .Replace("[signoff]", tenant.EmailSignoff ?? (Settings.Current().Platform.Owner + " Team"))
                    .Replace("[primarycolor]", tenant.AccentColor ?? CoreData.Themes.CurrentTheme().PrimaryColor);
            return templates;
        }
        public static string DialogueTemplate(ISessionService session, Tenant tenant, string confirmurl, string cancelurl, string confirmTitle = "View Details", string cancelText = "Cancel", ColorType confirmColor = ColorType.Success, ColorType cancelColor = ColorType.Danger)
        {
            var logoUrl = Type.GetType("MoltenCore.Web.UI.CoreUI+AssetPaths, MoltenCore.Web.UI, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null").GetField("LogoTextUrl").GetValue(null)?.ToString();
            var templates = CoreData.EmailTemplates.GetResource("EmailTemplates.Default.html");
            var buttons = CoreData.EmailTemplates.GetResource("EmailTemplates.Buttons.html").
                Replace("[canceltext]", cancelText).
                Replace("[cancelcolor]", cancelColor.ToHexColor()).
                Replace("[cancelurl]", cancelurl).
                Replace("[confirmtext]", confirmTitle).
                Replace("[confirmcolor]", confirmColor.ToHexColor()).
                Replace("[confirmurl]", confirmurl);

            return templates.Replace("[url]", Settings.Current().Platform.RootUrl)
                    .Replace("[buttons]", buttons)
                    .Replace("[platformowner]", Settings.Current().Platform.Owner)
                    .Replace("[platformname]", Settings.Current().Platform.Name)
                     .Replace("[logo]", LogoUrl(session, tenant))
                     .Replace("[signoff]", tenant.EmailSignoff ?? (Settings.Current().Platform.Owner + " Team"))
                    .Replace("[primarycolor]", tenant.AccentColor ?? CoreData.Themes.CurrentTheme().PrimaryColor);
        }
        public static string LinkTemplate(ISessionService session, Tenant tenant, string url, string title = "View Details", ColorType color = ColorType.Primary)
        {
            var templates = CoreData.EmailTemplates.GetResource("EmailTemplates.Default.html");
            var button = CoreData.EmailTemplates.GetResource("EmailTemplates.Button.html").Replace("[linktext]", title).Replace("[linkcolor]", color.ToHexColor()).Replace("[link]", url);
            return templates.Replace("[url]", Settings.Current().Platform.RootUrl)
                    .Replace("[buttons]", button)
                    .Replace("[platformowner]", Settings.Current().Platform.Owner)
                    .Replace("[platformname]", Settings.Current().Platform.Name)
                     .Replace("[logo]", LogoUrl(session, tenant))
                     .Replace("[signoff]", tenant.EmailSignoff ?? (Settings.Current().Platform.Owner + " Team"))
                    .Replace("[primarycolor]", tenant.AccentColor ?? CoreData.Themes.CurrentTheme().PrimaryColor);
        }
    }
}
