using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MoltenCore.Constants.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System.Mobile
{
    [TypeMeta(AutoNav = AutoNav.None, CanBeCreated =false, Icon = "fab fa-phone-laptop")]
    public class MobileApp : BaseEntity
    {
        public MobileApp() : base()
        {

        }

        [PropMeta(Group = "General", GroupIcon = "fad fa-info-circle",ShowOnTable =true), MaxLength(200)]
        public string Name { get; set; }

        [PropMeta(Group = "General", GroupIcon = "fad fa-info-circle", ShowOnTable = true),ReadOnly, MaxLength(100)]
        public string XamarinApp { get; set; }
        [PropMeta(Group = "General", GroupIcon = "fad fa-info-circle", ShowOnTable = true)]
        public int Online
        {
            get
            {
                using (var ctx = BaseDB.Create())
                {
                    var me = ctx.Set<MobileApp>().IgnoreQueryFilters().Include(s => s.Tenant).Single(s => s.Id == Id);           
                    ctx.TenantId = me?.Tenant?.Id ?? new Guid();
                    var co = DateTime.Now.AddMinutes(-3);                    
                    var ret =  ctx.Set<MobileDevice>().Where(w => w.XamarinApp == XamarinApp && w.LastRequest > co).Count();
                    ctx.Database.CloseConnection();
                    return ret;
                }
            }
        }
        [PropMeta(Group = "General", GroupIcon = "fad fa-info-circle", ShowOnTable = true)]
        public int Users
        {
            get
            {
                using (var ctx = BaseDB.Create())
                {
                    var me = ctx.Set<MobileApp>().IgnoreQueryFilters().Include(s => s.Tenant).Single(s => s.Id == Id);
                    ctx.TenantId = me?.Tenant?.Id ?? new Guid();
                    var co = DateTime.Now.AddMinutes(-3);
                    var ret = ctx.Set<MobileDevice>().Where(w => w.XamarinApp == XamarinApp).Count();
                    ctx.Database.CloseConnection();
                    return ret;
                }
            }
        }



        [PropMeta(Group ="Apple",GroupIcon ="fab fa-app-store"), MaxLength(100)]
        public string AppleBundle { get; set; }
        [PropMeta(Group = "Apple", GroupIcon = "fab fa-app-store"), MaxLength(1000)]
        public string AppleVersions { get; set; }
        [PropMeta(Group = "Apple", GroupIcon = "fab fa-app-store"), MaxLength(1000)]
        public string AppleBuilds { get; set; }
        [PropMeta(Group = "Apple", GroupIcon = "fab fa-app-store"), MaxLength(400)]
        public string AppleStoreUrl { get; set; }
        [PropMeta(Group = "Apple", GroupIcon = "fab fa-app-store")]
        public AppleNotificationsMode NotificationsMode { get; set; }

        [PropMeta(Group = "Apple", GroupIcon = "fab fa-app-store")]
        public UploadedFile Certificate { get; set; }

        [PropMeta(Group = "Apple", GroupIcon = "fab fa-app-store"), MaxLength(100)]
        public string CertificatePassword { get; set; }

        public enum AppleNotificationsMode
        {
            Sandbox,
            Live
        }


        [PropMeta(Group = "Google", GroupIcon = "fab fa-google-play"), MaxLength(100)]
        public string GoogledBundle { get; set; }
        [PropMeta(Group = "Google", GroupIcon = "fab fa-google-play"), MaxLength(1000)]
        public string GoogleVersions { get; set; }
        [PropMeta(Group = "Google", GroupIcon = "fab fa-google-play"), MaxLength(1000)]
        public string GoogleBuilds { get; set; }
        [PropMeta(Group = "Google", GroupIcon = "fab fa-google-play"), MaxLength(400)]
        public string GoogleStoreUrl { get; set; }
        [PropMeta(Group = "Google", GroupIcon = "fab fa-google-play", Help = "Found on the cloud messaging tab of the project settings screen."), MaxLength(100)]
        public string FirebaseCloudMessagingClientId { get; set; }
        [PropMeta(Group = "Google", GroupIcon = "fab fa-google-play", Help = "Found on the cloud messaging tab of the project settings screen."), MaxLength(600)]
        public string FirebaseCloudMessagingKey { get; set; }



        [PropMeta(Group = "Settings", GroupIcon = "fad fa-cogs")]
        public bool ForceUpdates { get; set; }

    }
}
