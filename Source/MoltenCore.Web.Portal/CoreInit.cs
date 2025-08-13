using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Attributes;
using MoltenCore.Constants;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.Portal
{
    public static class CoreInit
    {
        static bool Done = false;
        public static async Task Init(ISessionService session)
        {
            if(!Done)
            {
                Done = true;
                try { MobileDeviceLogic.Init(); } catch { }
                try { PluginBase.InitPlugins(); } catch { }
                try {  Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mzc1MDQ5QDMxMzgyZTM0MmUzMEV2MUZlOENIejc2ZGZqWVpOTEtUT21iTnUrVDlPZWMwaUJiUm9maFFERHM9;Mzc1MDUwQDMxMzgyZTM0MmUzMElkWFlaOEdlNUlBN1JkRE1zd0I2aGpTVUwzQVgxMk9TU0IyQmVwSi9KTnc9;Mzc1MDUxQDMxMzgyZTM0MmUzMFo3bTlUR3RHSnNPTDNZM0g0Tnh3YkRnTU42VmlsWS95TDVZdjhoNVRLWkk9;Mzc1MDUyQDMxMzgyZTM0MmUzMG00dmJtQ1VsT0ZWalZlRC9aQkY4cmg4cTBnajBGQUlCSFlkY2RsQU1sbjQ9");} catch { }
                
                try { await PermissionRegister.InitPermissions(session); } catch { }
                try { await SeedDatabase(session); } catch { }
                try { await CoreLogic.Dictionaries.InitDictionaries(session);} catch { }
                try { await RoleLogic.Init(session); } catch { }
                try { SetupAssets(session);} catch { }
                try { CoreLogic.CoreService.Enabled = true;} catch { }
                try { Booted(); } catch { }
            }
        }
        public static void SetupAssets(ISessionService Session)
        {
            var iconPathPng = Session.ConvertToFilePath("/logo-icon.png");
            if (System.IO.File.Exists(iconPathPng))
            {
                CoreUI.AssetPaths.LogoIconUrl = "/logo-icon.png";
            }
            var textPathPng = Session.ConvertToFilePath("/logo.png");
            if (System.IO.File.Exists(textPathPng))
            {
                CoreUI.AssetPaths.LogoTextUrl = "/logo.png";
            }
            var textDarkPathPng = Session.ConvertToFilePath("/logo-dark.png");
            if (System.IO.File.Exists(textDarkPathPng))
            {
                CoreUI.AssetPaths.LogoTextDarkUrl = "/logo-dark.png";
            }
            var faviconPathPng = Session.ConvertToFilePath("/favicon.png");
            if (System.IO.File.Exists(faviconPathPng))
            {
                CoreUI.AssetPaths.FaviconUrl = "/favicon.png";
            }

            var iconPathsvg = Session.ConvertToFilePath("/logo-icon.svg");
            if (System.IO.File.Exists(iconPathsvg))
            {
                CoreUI.AssetPaths.LogoIconUrl = "/logo-icon.svg";
            }
            var textPathsvg = Session.ConvertToFilePath("/logo.svg");
            if (System.IO.File.Exists(textPathsvg))
            {
                CoreUI.AssetPaths.LogoTextUrl = "/logo.svg";
            }
            var textDarkPathsvg = Session.ConvertToFilePath("/logo-dark.svg");
            if (System.IO.File.Exists(textDarkPathsvg))
            {
                CoreUI.AssetPaths.LogoTextDarkUrl = "/logo-dark.svg";
            }
            var faviconPathsvg = Session.ConvertToFilePath("/favicon.svg");
            if (System.IO.File.Exists(faviconPathsvg))
            {
                CoreUI.AssetPaths.FaviconUrl = "/favicon.svg";
            }
        }
        private static void Booted()
        {
            CoreLogic.Events.System.Handlers.TriggerBoot(new CoreLogic.Events.System.Handlers.SystemBootEvent());
        }

        private static DBUser UserCreate(string firstName, string lastName, string email, string job, Tenant tenant)
        {
            var ret = new DBUser() { FirstName = firstName, LastName = lastName, Email = email, UserName = Guid.NewGuid().ToString(), JobTitle = job, Tenant = tenant };
            return ret;
        }
        private static async Task SeedDatabase(ISessionService session)
        {

            if (session.Data.Users.IgnoreQueryFilters().Count() == 0)
            {
                if (session.Data.Set<Tenant>().Count() == 0)
                {
                    var t = new Tenant();
                    t.Name = "Default Tenant";
                    t.IsDefault = true;
                    session.Data.Set<Tenant>().Add(t);
                    session.Data.PushChanges();
                }
                var tenant = session.Data.Set<Tenant>().FirstOrDefault();
                var james = UserCreate("James", "Roche", "james.roche@moltenmouse.co.uk", "Chief Technical Officer", tenant);
                var dave = UserCreate("David", "Claxton", "david.claxton@trivaeo.com", "Chief Executive Officer", tenant);
                var pat = UserCreate("Pat", "Graham", "pat.graham@trivaeo.com", "Chief Operations Officer", tenant);

                var users = new List<DBUser>() { james, dave, pat };
                var perms = new List<string>() { PermissionNames.MoltenMouse, PermissionNames.Staff, PermissionNames.User, PermissionNames.SuperAdmin };
                foreach (var user in users)
                {
                    var match = session.Data.SafeUsers.SingleOrDefault(s => s.Email == user.Email);
                    if (match == null)
                    {
                        var create = await session.UserManager.CreateAsync(user, "Oliver90!");
                        match = user;
                    }

                    foreach (var role in perms)
                    {
                        if (!(await session.UserManager.IsInRoleAsync(match, role)))
                        {
                            await session.UserManager.AddToRoleAsync(match, role);
                        }
                    }
                }
            }
            if (session.Data.Set<Tenant>().IgnoreQueryFilters().Count() == 0)
            {
                var t = new Tenant();
                t.Name = "Default Tenant";
                t.IsDefault = true;
                session.Data.Set<Tenant>().Add(t);
                session.Data.PushChanges();
                var types = BaseDB.DataTypes;
                foreach (var ty in types)
                {
                    var all = session.Data.GetTypedModels(ty.Name, false);
                    foreach (var item in all)
                    {
                        item.Tenant = t;
                    }
                    session.Data.PushChanges();
                }
            }
            if (session.Data.Users.Where(w => w.Tenant == null).Any())
            {
                foreach (var u in session.Data.Users.Where(w => w.Tenant == null))
                {
                    u.Tenant = session.Data.Set<Tenant>().IgnoreQueryFilters().First();
                }
                session.Data.PushChanges();
            }
        }
    }

}
