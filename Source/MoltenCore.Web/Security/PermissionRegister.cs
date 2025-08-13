using Microsoft.AspNetCore.Identity;
using MoltenCore.Constants;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.Security
{
    public class PermissionRegister
    {
        public static void RegisterPermission(string role, string name, string group, string subgroup)
        {
            CustomPermissions.Add(new PermissionRegisterItem()
            {
                Name = name,
                Group = group,
                Role = role,
                SubGroup = subgroup
            });
        }
        private static bool HasInitialized { get; set; }
        public static async Task InitPermissions(ISessionService Session)
        {
            if(!HasInitialized)
            {
                RegisterSystemPermission(PermissionNames.SuperAdmin, "Super Admininistrator", "Super Powers", "Admininistration", "Gives full access to every permission in the system.");
                RegisterSystemPermission(PermissionNames.Admin, "Admininistrator", "Super Powers", "Admininistration","TBD");
                RegisterSystemPermission(PermissionNames.MoltenMouse, "Molten Mouse", "Super Powers", "Admininistration", "TBD");
                RegisterSystemPermission(PermissionNames.TenantAdmin, "Tenant Administrator", "Super Powers", "Admininistration", "Give access to update and configure settings relating to their tenant.");

                RegisterSystemPermission(PermissionNames.Staff, "Staff", "General", "General", "TBD");
                RegisterSystemPermission(PermissionNames.User, "User", "General", "General", "TBD");

                RegisterSystemPermission(PermissionNames.Messaging, "Enable Messaging", "General", "Features", "TBD");
                RegisterSystemPermission(PermissionNames.Tasks, "Enable Tasks", "General", "Features", "TBD");
                RegisterSystemPermission(PermissionNames.UserDirectory, "Enable User Directory", "General", "Features", "TBD");
                RegisterSystemPermission(PermissionNames.Calendar, "Enable Calendar", "General", "Features", "TBD");

                foreach(var report in CoreLogic.Reports.ReportDefinitions)
                {
                    RegisterSystemPermission(report.PermissionKey, report.Name, "General", "Reports", "Allows user to access the reporting features for " + report.Name + ".");
                }

                HasInitialized = true;
                var roles = Session.DataPermissions.AvailablePermissions();
                foreach (var role in roles)
                {
                    if (!(Session.RoleExists(role.Role)))
                    {
                        var ret = await Session.RoleManager.CreateAsync(new IdentityRole(role.Role));
                    }
                }

                foreach (var role in SystemPermissions)
                {
                    if (!(Session.RoleExists(role.Role)))
                    {
                        var ret = await Session.RoleManager.CreateAsync(new IdentityRole(role.Role));
                    }
                }

                foreach (var role in CustomPermissions)
                {
                    if (!(Session.RoleExists(role.Role)))
                    {
                        var ret = await Session.RoleManager.CreateAsync(new IdentityRole(role.Role));
                    }
                }

                foreach (var role in Session.Data.Set<UserGroup>().ToList())
                {
                    if (!(Session.RoleExists(role.RoleKey)))
                    {
                        var ret = await Session.RoleManager.CreateAsync(new IdentityRole(role.RoleKey));
                    }
                }
            }
        }

        private static void RegisterSystemPermission(string role, string name, string group, string subgroup, string description)
        {
            SystemPermissions.Add(new PermissionRegisterItem()
            {
                Name = name,
                Group = group,
                Role = role,
                Description = description,
                SubGroup = subgroup
            });
        }
        public static List<PermissionRegisterItem> SystemPermissions { get; set; } = new List<PermissionRegisterItem>();
        public static List<PermissionRegisterItem> CustomPermissions { get; set; } = new List<PermissionRegisterItem>();
    }

    public class PermissionRegisterItem
    {
        public string Role { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return Role ?? "ERROR";
        }
    }
}
