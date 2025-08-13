using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Data.SQL.Entities.Owned;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Principal;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
  App = "System",
  AutoNav = AutoNav.None,
  Name = "Tenant",
  Description = "All system objects can belong to a tenant, tenants have full data seperation from eachother.",
  Plural = "Tenants",
        Icon = "fad fa-layer-group",
            AuditTrail = false,
        ShowInfoPanel =false)]
    public class Tenant : BaseEntity
    {

        //[NotMapped] // EF Core akan mengabaikan properti ini
        //[JsonIgnore] // JSON.NET akan mengabaikan properti ini saat serialisasi
        //[IgnoreDataMember] // DataContractSerializer akan mengabaikan properti ini
        public static Tenant Current()
        {
            if (Thread.CurrentPrincipal is not GenericPrincipal principal ||
                principal.Identity is not GenericIdentity identity)
                return null;

            var tenantClaim = identity.Claims.FirstOrDefault(f => f.Type == "Tenant");
            if (tenantClaim == null)
                return null;

            if (!Guid.TryParse(tenantClaim.Value, out var tenantId))
                return null;

            using var db = new BaseDB();
            return db.Set<Tenant>()
                     .IgnoreQueryFilters()
                     .Where(t => t.Id == tenantId)
                     .Select(t => new Tenant { Id = t.Id, Name = t.Name })
                     .FirstOrDefault();
        }
        //public static Tenant Current
        //{
        //    get
        //    {
        //        var claim = Thread.CurrentPrincipal as GenericPrincipal;
        //        if (claim == null) { return null; }
        //        var claims = ((GenericIdentity)claim.Identity).Claims;
        //        var t = claims.FirstOrDefault(f => f.Type == "Tenant");
        //        if (t == null) { return null; }
        //        var id = new Guid(t.Value);
        //        var db = new BaseDB();
        //        return db.Set<Tenant>().IgnoreQueryFilters().Where(w => w.Id == id).Select(s => new Tenant() { Id = s.Id, Name = s.Name }).FirstOrDefault();
        //    }
        //}

        [PropMeta(Group = "General Info", GroupIcon = "fad fa-info-circle", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), MaxLength(100)]
        public string Name { get; set; }

        [PropMeta(Group = "General Info", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [PropMeta(Group = "Contact Details", ShowOnTable = false, GroupIcon = "fad fa-id-badge", ShowOnCreate = true, ShowOnEdit = true), MaxLength(100)]
        public string ContactName { get; set; }

        [PropMeta(Group = "Contact Details", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }

        [PropMeta(Group = "Contact Details", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [PropMeta(Group = "Contact Details", ShowOnTable = false, ShowOnCreate = true, ShowOnEdit = true), DataType(DataType.Url)]
        public string WebAddress { get; set; }

        [PropMeta(Group = "Platform Settings", GroupIcon = "fad fa-cogs", ShowOnTable = false, ShowOnEdit = true), Color]
        public string AccentColor { get; set; }


        [PropMeta(Group = "Platform Settings", ShowOnTable = false, ShowOnEdit = true, MaximumFileSizeKB = 200, AllowedExtensions = ".png")]
        public UploadedImage Logo { get; set; }


        [PropMeta(Group = "Communication", GroupIcon = "fad fa-bullhorn", ShowOnTable = false, ShowOnEdit = true, ColSpan = 12)]
        public string EmailSignoff { get; set; }

        [PropMeta(Group = "Communication", ShowOnTable = true, ShowOnEdit = true)]
        public EmailProviders EmailProvider { get; set; }


        [PropMeta(DisplayName = "Sender",  Group = "SMTP Settings", GroupIcon = "fad fa-mailbox", ShowOnTable = false, ShowOnEdit = true), DataType(DataType.EmailAddress)]
        public string SMTPSender { get; set; }

        [PropMeta(DisplayName = "SenderName", Group = "SMTP Settings", ShowOnTable = false, ShowOnEdit = true)]
        public string SMTPSenderName { get; set; }

        [PropMeta(DisplayName = "Server", Group = "SMTP Settings", ShowOnTable = false, ShowOnEdit = true)]
        public string SMTPServer { get; set; }

        [PropMeta(DisplayName = "Username", Group = "SMTP Settings", ShowOnTable = false, ShowOnEdit = true)]
        public string SMTPUsername { get; set; }

        [PropMeta(DisplayName = "Password", Group = "SMTP Settings", ShowOnTable = false, ShowOnEdit = true), DataType(DataType.Password)]
        public string SMTPPassword { get; set; }

        [PropMeta(DisplayName = "SSL", Group = "SMTP Settings", ShowOnTable = false, ShowOnEdit = true)]
        public bool SMTPSSL { get; set; }

        [PropMeta(DisplayName = "Port", Group = "SMTP Settings", ShowOnTable = false, ShowOnEdit = true)]
        public int SMTPPort { get; set; }


        [PropMeta(DisplayName = "Username", GroupIcon = "fab fa-microsoft", Group = "Exchange Settings", ShowOnTable = false, ShowOnEdit = true)]
        public string ExchangeUsername { get; set; }
        [PropMeta(DisplayName = "Password", Group = "Exchange Settings", ShowOnTable = false, ShowOnEdit = true), DataType(DataType.Password)]
        public string ExchangePassword { get; set; }
        [PropMeta(DisplayName = "Service Address", Group = "Exchange Settings", ShowOnTable = false, ShowOnEdit = true), DataType(DataType.Url)]
        public string ExchangeUrl { get; set; } = "https://outlook.office365.com/EWS/Exchange.asmx";


        [PropMeta(NavTab =false)]
        [NotMapped]
        public virtual List<Tenant> Tenants { get; set; }
        public virtual List<DBUser> Users { get;  set; }
        public bool IsDefault { get; set; }

        public enum EmailProviders
        {
            [PropMeta(Icon = "fad fa-server")]
            System,
            [PropMeta(Icon = "fad fa-mailbox")]
            CustomSMTP,
            [PropMeta(Icon = "fab fa-microsoft")]
            Exchange
        }
    }

}
