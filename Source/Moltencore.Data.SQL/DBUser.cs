using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Utility;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.Owned;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading;
using System.Security.Principal;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MoltenCore.Data.SQL
{
    [TypeMeta(ModalFormSize = SizeType.Default)]
    public class DBUser : IdentityUser
    {
        public DBUser()
        {
            Created = DateTime.Now;
            UserColor = ColorUtility.RandomColor().ToHexColour();
            CoverStyle = ProfileCovers.CarbonFibre;
            UserName = Guid.NewGuid().ToString();
        }
        public static DBUser Current
        {
            get
            {
                var claim = Thread.CurrentPrincipal as GenericPrincipal;
                if (claim == null) { return null; }
                var claims = ((GenericIdentity)claim.Identity).Claims;
                var t = claims.FirstOrDefault(f => f.Type == "Id");
                if (t == null) { return null; }
                var id = t.Value;
                var db = new BaseDB();
                return db.Set<DBUser>().IgnoreQueryFilters().Where(w => w.Id == id).FirstOrDefault();
            }
        }

        public string DisplayName
        {
            get
            {
                return (FirstName ?? "") + " " + (LastName ?? "");
            }
        }

        public string Initials
        {
            get
            {
                return (FirstName?.Substring(0,1) ?? "?") + " " + (LastName?.Substring(0, 1) ?? "");
            }
        }

        public string UserColor { get; set; }
        public string Groups { get; set; }

        public DateTime? LastRequest { get; set; }
        public ProfileCovers CoverStyle { get; set; }
        public string ProfileBackgroundCss()
        {
            return ProfileCoversHelpers.Css(CoverStyle);
        }
        public bool Disabled { get; set; }
        public bool IsOnline
        {
            get
            {
                if (!LastRequest.HasValue) { return false; }
                if (LastRequest.Value > OnlineCutoff) { return true; }
                return false;
            }
        }

        public bool IsRecentlyOnline
        {
            get
            {
                if (!LastRequest.HasValue) { return false; }
                if (LastRequest.Value > RecentlyOnlineCutoff) { return true; }
                return false;
            }
        }

        public string StatusClass
        {
            get
            {
                if (IsOnline)
                {
                    return "status-success";
                }
                if (IsRecentlyOnline)
                {
                    return "status-warning";
                }
                return "status-dark";
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }

        public static DateTime OnlineCutoff
        {
            get
            {
                return DateTime.Now.AddMinutes(-3);
            }
        }

        public static DateTime RecentlyOnlineCutoff
        {
            get
            {
                return DateTime.Now.AddMinutes(-15);
            }
        }

        [CoreDictionary(SystemDictionayKeys.Titles)]
        public string Title { get; set; }

        [CoreDictionary(SystemDictionayKeys.Genders)]
        public string Gender { get; set; }


        [PropMeta(Icon = "fad fa-user", Group = "Account Details", GroupIcon = "fad fa-id-badge")]
        public string FirstName { get; set; }

        [PropMeta(Icon = "fad fa-signature", Group = "Account Details", GroupIcon = "fad fa-id-badge")]
        public string LastName { get; set; }
        [PropMeta(Icon = "fad fa-user-tie",Group = "Account Details", GroupIcon = "fad fa-id-badge")]
        public string JobTitle { get; set; }

        [PropMeta(Group = "Organisation Details", GroupIcon = "fad fa-sitemap")]
        public string Department { get; set; }
        [DataType(DataType.MultilineText)]


        [PropMeta(Group = "Organisation Details", GroupIcon = "fad fa-sitemap")]
        public virtual Tenant Tenant { get; set; }

        [PropMeta(DisplayName = "Organisation", Group = "Organisation Details", GroupIcon = "fad fa-sitemap")]
        public virtual Organisation Org { get; set; }


        [PropMeta(Group = "Contact Details", GroupIcon = "fad fa-bullhorn"), EmailAddress]
        public override string Email { get => base.Email; set => base.Email = value; }

        [PropMeta(Group = "Contact Details", GroupIcon = "fad fa-bullhorn"), DataType(DataType.PhoneNumber)]
        public override string PhoneNumber { get => base.PhoneNumber; set => base.PhoneNumber = value; }

        [PropMeta(Group = "Additional Info", GroupIcon = "fad fa-info-circle"), DataType(DataType.MultilineText)]
        public string Bio { get; set; }

        [PropMeta(Group = "Onboarding", GroupIcon = "fad fa-door-open"), NotMapped]
        public bool SendWelcomeEmail { get; set; } = true;

        [ImageUpload]
        public string Avatar { get; set; }

        public UploadedImage UploadedImage { get; set; }

        public DateTime Created { get; set; }
        public DateTime? LastLogin { get; set; }

        public virtual DBUser Manager { get; set; }

        [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool EmailNotifications { get; set; }

        [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool SMSNotifications { get; set; }

        [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool LoginNotifications { get; set; }

        public bool HasConfirmedAuthenticator { get; set; }

        public GeoLocation Location { get; set; }
        public virtual List<Organisation> AssignedOrgs { get;  set; }
    }
}
