using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class RoleLogic
    {
        public static Dictionary<string, RoleCacheItem> RoleCache = new Dictionary<string, RoleCacheItem>();
        public static List<string> Roles = new List<string>();
        public static List<string> Errors = new List<string>();

        public static List<string> UserRoles(DBUser user)
        {
            Trace.WriteLine("Getting roles : " + user.DisplayName);
            var entry = GetEntry(user.Id);
            if(entry == null)
            {
                entry =  GenerateUserEntry(user);
            }
            return entry.Roles;
        }

        private static RoleCacheItem GetEntry(string id)
        {
            if (RoleCache.ContainsKey(id)) { return RoleCache[id]; }
            return null;
        }

        private static RoleCacheItem GenerateUserEntry(DBUser user)
        {
            var ret = new RoleCacheItem() { UserId = user.Id, Roles = new List<string>() };
            RoleCache[user.Id] = (ret);
            return ret;
        }

        public static bool IsInRole(DBUser user, string role)
        {
            if (role == null || role == "") { return true; }
            var entry = GetEntry(user.Id);
            if (entry == null)
            {
                entry = GenerateUserEntry(user);
            }
            if (entry.Roles.Contains(Constants.PermissionNames.SuperAdmin)) { return true; }
            if (entry.Roles.Contains(role)) { return true; }
            return false;
        }

        public static bool IsInRoles(DBUser user, string roles)
        {
            if (roles == null || roles == "") { return true; }
           var entry = GetEntry(user.Id);
            if (entry == null)
            {
                entry = GenerateUserEntry(user);
            }
            if (entry.Roles.Contains(Constants.PermissionNames.SuperAdmin)) { return true; }
            var roleList = roles.Split(new string[] {"," }, StringSplitOptions.RemoveEmptyEntries);
            foreach(var role in roleList)
            {
                if (entry.Roles.Contains(role)) { return true; }
            }
            return false;
        }

        public static bool IsInRoles(DBUser user, List<string> roles)
        {
            if (roles.Count == 0) { return true; }
           var entry = GetEntry(user.Id);
            if (entry == null)
            {
                entry = GenerateUserEntry(user);
            }
            if (entry.Roles.Contains(Constants.PermissionNames.SuperAdmin)) { return true; }
            foreach (var role in roles)
            {
                if (entry.Roles.Contains(role)) { return true; }
            }
            return false;
        }

        public static List<DBUser> UsersInGroup(ISessionService session, UserGroup group)
        {
            var key = group.RoleKey;
            var users = RoleCache.ToList().Select(s => s.Value).Where(w => w.Roles.Contains(key)).ToList();
            var ids = users.Select(s => s.UserId).ToList();
            return session.Data.SafeUsers.Where(w => ids.Contains(w.Id)).ToList();
        }

        public static void RoleAdded(string role)
        {
            Trace.WriteLine("Added role: " + role);
            Roles.Add(role);
        }

        public static void RoleRemoved(string role)
        {
            Trace.WriteLine("Removed role: " + role);
            Roles.Remove(role);
        }


        public static void UserRemovedFromRole(DBUser user, string role)
        {
            Trace.WriteLine("Removed user from role: " + user.DisplayName);
           var entry = GetEntry(user.Id);
            if (entry == null)
            {
                entry = GenerateUserEntry(user);
            }
            entry.Remove(role);
        }

        public static void UserAddedToRole(DBUser user, string role)
        {
            Trace.WriteLine("Added user to role: " + user.DisplayName);
           var entry = GetEntry(user.Id);
            if (entry == null)
            {
                entry = GenerateUserEntry(user);
            }
            entry.Add(role);
        }

        public static void RemovedGroupRole(UserGroup group, string role)
        {
            Trace.WriteLine("Removed group from role: " + role);
            var users = RoleCache.ToList().Select(s => s.Value).Where(w => w.Roles.Contains(group.RoleKey)).ToList();
            foreach (var user in users)
            {
                user.Roles.Remove(role);
            }
        }

        public static void AddedGroupRole(UserGroup group, string role)
        {
            Trace.WriteLine("Added role to group : " + role);
            var users = RoleCache.ToList().Select(s => s.Value).Where(w => w.Roles.Contains(group.RoleKey)).ToList();
            foreach (var user in users)
            {
                user.Roles.Add(role);
            }
        }

        public static void AddUserToGroup(DBUser user, UserGroup group)
        {
            Trace.WriteLine("Added user to  group: " + user.DisplayName);
            var grouproles = group.Roles.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
           var entry = GetEntry(user.Id);
            if (entry == null)
            {
                entry = GenerateUserEntry(user);
            }
            entry.Add(group.RoleKey);
            foreach(var role in grouproles)
            {
                entry.Add(role);
            }
        }

        public static void AddUser(DBUser user)
        {
            Trace.WriteLine("Add new user: " + user.DisplayName);
            var entry = new RoleCacheItem() { UserId = user.Id, Roles = new List<string>() };
            RoleCache[user.Id] = (entry);
        }

        public static void RemoveUserFromGroup(DBUser user, UserGroup group, ISessionService session)
        {
            Trace.WriteLine("Removed user from group: " + user.DisplayName);
            var complete = false;
            Task.Run(async delegate {
                try
                {
                    Roles = session.RoleManager.Roles.ToList().Select(s => s.Name).ToList();
                    var groups = session.Data.Set<UserGroup>().IgnoreQueryFilters().ToList();
                    var entry = GetEntry(user.Id);
                    if (entry == null)
                    {
                        entry = GenerateUserEntry(user);
                    }
                    entry.Roles = (await session.UserManager.GetRolesAsync(user)).ToList();
                    foreach (var groupRole in entry.Roles.Where(w => w.StartsWith("GROUP_")))
                    {
                        var memberGroups = groups.FirstOrDefault(w => w.RoleKey == groupRole);
                        if (memberGroups != null)
                        {
                            entry.Roles.AddRange(memberGroups.Roles.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList());
                        }
                    }
                }
                catch { }
                complete = true;
            });
            while(!complete)
            {
                Thread.Sleep(1);
            }
        }
        static bool setup = false;
        public static async Task Init(ISessionService session, bool reinit = false)
        {
            if(!setup || reinit)
            {
                setup = true;
                if(reinit)
                {
                    RoleCache.Clear();
                }
                var users = session.Data.Users.IgnoreQueryFilters().ToList();
                Roles = session.RoleManager.Roles.ToList().Select(s => s.Name).ToList();
                var groups = session.Data.Set<UserGroup>().IgnoreQueryFilters().ToList();
                foreach(var user in users)
                {
                    try
                    {
                        Trace.WriteLine("Setting up role cache for: " + user.DisplayName);
                        var entry = new RoleCacheItem() { UserId = user.Id, Roles = new List<string>() };
                        entry.Roles = (await session.UserManager.GetRolesAsync(user)).ToList();
                        RoleCache[user.Id] = (entry);
                        Trace.WriteLine("Setting up role cache for: " + user.DisplayName);
                        foreach (var groupRole in entry.Roles.Where(w => w.StartsWith("GROUP_")).ToList())
                        {
                            var memberGroups = groups.FirstOrDefault(w => w.RoleKey == groupRole);
                            if(memberGroups != null)
                            {
                                entry.Roles.AddRange((memberGroups.Roles?.Split(new string[] { "," } , StringSplitOptions.RemoveEmptyEntries)?? new string[] { }).ToList());
                            }
                        }
                        entry.Roles.ForEach(f => Trace.WriteLine("Adding role: " + f));
                    }
                    catch (Exception e)
                    {
                        Errors.Add(e.Message + Environment.NewLine + e.StackTrace);
                    }
                }
            }
        }

        internal static List<UserGroup> GroupsForUser(DBUser user, ISessionService session)
        {
            var cache = RoleCache.ToList().Select(s => s.Value).FirstOrDefault(w => w.UserId == user.Id);
            var groupKeys = cache.Roles.Where(w => w.StartsWith("GROUP_")).Select(w => new Guid(w.Split(new String[] { "GROUP_" }, StringSplitOptions.None).Last())).ToList();
            var groups = session.Data.Set<UserGroup>().Where(w => groupKeys.Contains(w.Id)).ToList();
            return groups;
        }

        public class RoleCacheItem
        {
            public string UserId { get; set; }
            public List<string> Roles { get; set; }

            public void Remove(string role)
            {
                if (Roles.Contains(role))
                {
                    Roles.Remove(role);
                }
            }

            public void Add(string role)
            {
                if(!Roles.Contains(role))
                {
                    Roles.Add(role);
                }
            }
        }

        internal static List<DBUser> UsersInRole(string role, ISessionService session)
        {
            var userids = RoleCache.ToList().Select(s => s.Value).Where(w => w.Roles.Contains(role)).Select(s => s.UserId);
            return session.Data.Users.Where(w => userids.Contains(w.Id)).ToList();
        }
    }
}
