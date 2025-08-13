using BlazorDownloadFile;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile.UI.Shell;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Logic; 
using MoltenCore.Utility;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI.ControllerPaths;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MoltenCore.Constants;
using System.Diagnostics;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI.Components;
using MoltenCore.Logic.Accounting;
using MoltenCore.Web.Models;
using MoltenCore.Data.DTO.App;

namespace MoltenCore.Web.UI
{
    public class CoreUI
    {
        public class AssetPaths
        {
            public static string LogoIconUrl = "/_content/MoltenCore.Web.UI/assets/img/logo-icon.png";
            public static string LogoTextUrl = "/_content/MoltenCore.Web.UI/assets/img/logo.png";
            public static string LogoTextDarkUrl = "/_content/MoltenCore.Web.UI/assets/img/logo-dark.png";
            public static string FaviconUrl = "/_content/MoltenCore.Web.UI/assets/img/favicon.png";
            public static string AppleIcon = "/_content/MoltenCore.Web.UI/assets/img/favicon.png";

            private static List<string> CssPaths { get; set; } = new List<string>();
            private static List<string> JsPaths { get; set; } = new List<string>();

            public static List<string> Css()
            {
                return CssPaths.ToList();
            }
            public static List<string> Js()
            {
                return JsPaths.ToList();
            }


            public static void RegisterPath(string webPath, Type type)
            {
                if (type == Type.Css)
                {
                    CssPaths.Add(webPath);
                }
                if (type == Type.Js)
                {
                    JsPaths.Add(webPath);
                }
            }

            public enum Type
            {
                Css,
                Js
            }

            public static class Emoji
            {
                private static Dictionary<string, string> _emojis;
                public static List<KeyValuePair<string, string>> Emojis()
                {
                    if (_emojis != null) { return _emojis.ToList(); }
                    _emojis = new Dictionary<string, string>();

                    _emojis.Add(":)", EmjoiPath + Smile);
                    _emojis.Add(":D", EmjoiPath + Happy);
                    _emojis.Add(":(", EmjoiPath + Sad);
                    _emojis.Add(";)", EmjoiPath + Wink);
                    _emojis.Add("<3", EmjoiPath + Love);
                    _emojis.Add("(smart)", EmjoiPath + Smart);
                    _emojis.Add(":P", EmjoiPath + TongueOut);
                    _emojis.Add("(sick)", EmjoiPath + Ill);
                    _emojis.Add(":'(", EmjoiPath + Crying);
                    _emojis.Add("(angry)", EmjoiPath + Angry);
                    _emojis.Add("(ninja)", EmjoiPath + Ninja);
                    _emojis.Add("(kiss)", EmjoiPath + Kiss);
                    _emojis.Add("(bored)", EmjoiPath + Bored);
                    _emojis.Add("(confused)", EmjoiPath + Confused);

                    return _emojis.ToList();
                }

                public static string EmjoiPath = "/_content/MoltenCore.Web.UI/assets/img/emoji/";
                public const string Smile = "smile.svg"; // :)
                public const string Happy = "happy-1.svg"; // :)
                public const string Sad = "sad.svg"; // :(
                public const string Wink = "wink.svg"; // ;)
                public const string Love = "in-love.svg"; // <3
                public const string Smart = "smart.svg"; // (smart)
                public const string TongueOut = "tongue-out.svg"; // :P
                public const string Ill = "ill.svg"; // (sick)
                public const string Crying = "crying.svg"; // :'(
                public const string Angry = "angry.svg"; // (angry)
                public const string Ninja = "ninja.svg"; // (ninja)
                public const string Kiss = "kissing.svg"; // (kiss)
                public const string Bored = "bored.svg"; // (kiss)
                public const string Confused = "confused.svg"; // (confused)
            }
        }

        public static class AccountingViews
        {
            public static void InitStandardUI()
            {
                CoreUI.ControllerPaths.RegisterView(new MoltenCore.Web.UI.ControllerPaths.DetailsControllerPath("settings", "accounting", (session, com) => {
                    if (Settings.Current().Features.AccountingSystem == false) { return new DetailsViewContext(); }
                    var ret = new DetailsViewContext();
                    ret.Title = "Accounting Manager";
                    
                    ret.ActionProvider = (com) => {
                        var current = new AccountingLogic(com.Session, com.Session.CurrentTenant).CurrentPlatform();
                        var ret = GetActions(com.Session,current?.GetType(), com.Session.CurrentTenant);
                        ret.Add(new CoreLogic.TypeActions.EntityInstanceAction("Sync Accounts", WebIcon.Duotone.Sync, async (ui, entity) =>
                        {
                            await ui.ShowLoading();
                            try
                            {
                                var accounts = (new AccountingLogic(ui.Session).Accounts(true));

                            }
                            catch { }
                            await ui.HideLoading();
                            return new EntityActionResult(true);
                        }));
                        ret.Add(new CoreLogic.TypeActions.EntityInstanceAction("Sync Users", WebIcon.Duotone.Sync, async (ui, entity) =>
                        {
                            await ui.ShowLoading();
                            try
                            {
                                var accounts = (new AccountingLogic(ui.Session).Users(true));

                            }
                            catch { }
                            await ui.HideLoading();
                            return new EntityActionResult(true);
                        }));
                        ret.Add(new CoreLogic.TypeActions.EntityInstanceAction("Sync Tax Rates", WebIcon.Duotone.Sync, async (ui, entity) =>
                        {
                            await ui.ShowLoading();
                            try
                            {
                                var accounts = (new AccountingLogic(ui.Session).TaxRates(true));

                            }
                            catch { }
                            await ui.HideLoading();
                            return new EntityActionResult(true);
                        }));
                        return ret;
                    };
                    ret.Tabs.Add(new DetailsViewTab("Settings", WebIcon.Duotone.cogs, (com) =>
                    {
                        var settings = com.Session.GetTenantSetting(typeof(Logic.Accounting.TenantAccountingSettings)) as Logic.Accounting.TenantAccountingSettings;
                        var ret = new PocoDetailsViewTabFormPanel(settings, null, () =>
                        {
                            com.Session.SetTenantSetting(settings);
                            com.Component.Redirect("/core/view/settings/accounting");
                        });
                        return ret;
                    }));

                    var currentPlatform = new AccountingLogic(session).CurrentPlatform();
                    if(currentPlatform != null)
                    {
                        foreach(var item in AccountingTabs.Where(w => w.Type.Name == currentPlatform.GetType().Name))
                        {
                            if(item.ShouldShow(session))
                            {
                                ret.Tabs.Add(item.Tab);
                            }
                        }
                    }

                    ret.Tabs.Add(new DetailsViewTab("Accounts", WebIcon.Duotone.List, (context) => {
                        return new DetailsViewTabListPanel("Description,Name,Code", session.CurrentTenant.AccountingAccounts(session).AsQueryable());
                    }));
                    ret.Tabs.Add(new DetailsViewTab("Tax Rates", WebIcon.Duotone.Percentage, (context) => {
                        return new DetailsViewTabListPanel("Name,Type,Rate,Revenue,Expense", session.CurrentTenant.AccountingTaxRates(session).AsQueryable());
                    }));
                    ret.Tabs.Add(new DetailsViewTab("Users", WebIcon.Duotone.Users, (context) => {
                        return new DetailsViewTabListPanel("FirstName,LastName,EmailAddress", session.CurrentTenant.AccountingUsers(session).AsQueryable());
                    }));

                    return ret;
                }, MoltenCore.Constants.PermissionNames.TenantAdmin));

                CoreUI.Navigation.RegisterNavItem("Accounting", WebIcon.Duotone.FileInvoice, "/core/view/settings/accounting", CoreUI.Navigation.Location.User, null, (sess) => {
                    if (Settings.Current().Features.AccountingSystem == false) { return false; }
                    if (sess.CurrentTenant == null) { return false; }
                    if (sess.IsInRole(MoltenCore.Constants.PermissionNames.TenantAdmin)) { return true; }
                    return false;
                });
            }
            public static void RegisterTab(Type type, DetailsViewTab tab, Func<ISessionService, bool> shouldShow = null, int index = 1)
            {
                Trace.WriteLine("Registered Tab for Accounting Platform: " + type.Name + " Named:" + tab.Name);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x) => { return true; };
                }

                var tabItem = new TabItem() { Index = index, Tab = tab, ShouldShow = allow, Type = type };
                AccountingTabs.Add(tabItem);
            }
            public static void RegisterAction(Type type, CoreLogic.TypeActions.EntityInstanceAction action, Func<ISessionService,Tenant, bool> shouldShow = null)
            {
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x,y) => { return true; };
                }

                var ret = new ActionItem() { Action = action, PlatformType = type, ShouldShow = allow };
                Actions.Add(ret);
            }

            public static List<TabItem> AccountingTabs { get; set; } = new List<TabItem>();
            public static List<ActionItem> Actions { get; set; } = new List<ActionItem>();
            public static List<CoreLogic.TypeActions.EntityInstanceAction> GetActions(ISessionService session, Type type, Tenant tenant)
            {
                return Actions.Where(w => w.PlatformType == type).Where(w => w.ShouldShow(session, tenant)).Select(s => s.Action).ToList();
            }

            public class TabItem
            {
                public int Index { get; set; }
                public DetailsViewTab Tab { get; set; }
                public Func<ISessionService, bool> ShouldShow { get; set; }
                public Type Type { get; internal set; }
            }

            public class ActionItem
            {
                public Type PlatformType { get; set; }
                public CoreLogic.TypeActions.EntityInstanceAction Action { get; set; }
                public Func<ISessionService, Tenant, bool> ShouldShow { get; set; }
            }
        }

        public class TenantViews
        {
            public static void RegisterTab(Location location, DetailsViewTab tab, Func<ISessionService, bool> shouldShow = null, int index = 1)
            {
                Trace.WriteLine("Registered UI Details Tab for Tenant Named:" + tab.Name);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x) => { return true; };
                }

                var tabItem = new TabItem() { Index = index, Tab = tab, ShouldShow = allow };
                if (location == Location.TenantManager)
                {
                    TenantManagerTabs.Add(tabItem);
                }
            }

            public static List<TabItem> TenantManagerTabs { get; set; } = new List<TabItem>();

            public enum Location
            {
                TenantManager
            }

            public class TabItem
            {
                public int Index { get; set; }
                public DetailsViewTab Tab { get; set; }
                public Func<ISessionService, bool> ShouldShow { get; set; }
            }

            public class ActionItem
            {
                public int Index { get; set; }
                public Func<ISessionService, bool> ShouldShow { get; set; }
            }
        }

        public class UserViews
        {
            public static void RegisterTab(UserActionLocations location, DetailsViewTab tab, Func<ISessionService, bool> shouldShow = null, int index = 1)
            {
                Trace.WriteLine("Registered UI Details Tab for Users Named:" + tab.Name);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x) => { return true; };
                }

                var tabItem = new TabItem() { Index = index, Tab = tab, ShouldShow = allow };
                if (location == UserActionLocations.Admin)
                {
                    AdminTabs.Add(tabItem);
                }
                else if (location == UserActionLocations.Settings)
                {
                    SettingsTabs.Add(tabItem);
                }
                else if (location == UserActionLocations.Profile)
                {
                    ProfileTabs.Add(tabItem);
                }
                else if (location == UserActionLocations.Home)
                {
                    HomeTabs.Add(tabItem);
                }
            }


            public enum UserActionLocations
            {
                Settings,
                Admin,
                Profile,
                Home
            }

            public static List<TabItem> AdminTabs { get; set; } = new List<TabItem>();
            public static List<TabItem> SettingsTabs { get; set; } = new List<TabItem>();
            public static List<TabItem> ProfileTabs { get; set; } = new List<TabItem>();
            public static List<TabItem> HomeTabs { get; set; } = new List<TabItem>();

            public class TabItem
            {
                public int Index { get; set; }
                public DetailsViewTab Tab { get; set; }
                public Func<ISessionService, bool> ShouldShow { get; set; }
            }
        }

        public class DashboardViews
        {
            private static Dictionary<Type, Entry> Current = new Dictionary<Type, Entry>();

            public static void RegisterItem(Type type, DashboardItem item, Func<ISessionService, bool> shouldShow = null, int index = 1)
            {
                Trace.WriteLine("Registered Dashboard Item for Type:" + type.Name + " Named:" + item.Title);
                var entry = GetEntry(type);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x) => { return true; };
                }
                entry.DashboardItems.Add(new Entry.Item() { Index = index, DashboardItem = item, ShouldShow = allow });
            }

            public static Entry GetEntry(Type type)
            {
                if (!Current.ContainsKey(type))
                {
                    Current[type] = new Entry() { Type = type };
                }
                return Current[type];
            }

            public class Entry
            {
                public Type Type { get; set; }
                public List<Item> DashboardItems { get; set; } = new List<Item>();

                public class Item
                {
                    public int Index { get; set; }
                    public Func<ISessionService, bool> ShouldShow { get; set; }
                    public DashboardItem DashboardItem { get; set; }
                }
            }
        }


        public class DetailsViews
        {
            private static Dictionary<Type, Entry> Current = new Dictionary<Type, Entry>();

            public static void RegisterTab(Type type, DetailsViewTab tab, Func<ISessionService, bool> shouldShow = null, int index = 1)
            {
                Trace.WriteLine("Registered UI Details Tab for Type:" + type.Name + " Named:" + tab.Name);
                var entry = GetEntry(type);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x) => { return true; };
                }
                entry.Tabs.Add(new Entry.TabItem() { Index = index, Tab = tab, ShouldShow = allow });
            }
            /*
            public static void RegisterAction(Type type, DetailsViewActions action, Func<ISessionService,object, bool> shouldShow = null, int index = 1)
            {
                var entry = GetEntry(type);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x,y) => { return true; };
                }
                entry.Actions.Add(new Entry.ActionItem() { Index = index, Action = action, ShouldShow = allow });
            }*/

            public static Entry GetEntry(Type type)
            {
                if (!Current.ContainsKey(type))
                {
                    Current[type] = new Entry() { Type = type };
                }
                return Current[type];
            }

            public class Entry
            {
                public Type Type { get; set; }
                public List<TabItem> Tabs { get; set; } = new List<TabItem>();
                //public List<ActionItem> Actions { get; set; } = new List<ActionItem>();

                public class TabItem
                {
                    public int Index { get; set; }
                    public DetailsViewTab Tab { get; set; }
                    public Func<ISessionService, bool> ShouldShow { get; set; }
                }
                /*
                public class ActionItem
                {
                    public int Index { get; set; }
                    public DetailsViewActions Action { get; set; }
                    public Func<ISessionService,object, bool> ShouldShow { get; set; }
                }*/
            }
        }

        public class ControllerPaths
        {
            public static ConcurrentBag<BaseControllerPath> Paths = new ConcurrentBag<BaseControllerPath>();

            public static void RegisterView(BaseControllerPath view)
            {
                Trace.WriteLine("Registered Controller Path: /core/view/" + view.Group + "/" + view.Name);
                Paths.Add(view);
            }

            public static BaseControllerPath Find(string group, string name)
            {
                var result = Paths.Where(w => w.Group.ToLower() == group.ToLower() && w.Name.ToLower() == name.ToLower());
                if (result.Any())
                {
                    return result.First();
                }
                return null;
            }
        }

        public class Navigation
        {
            public static ConcurrentBag<NavigationEntry> Items = new ConcurrentBag<NavigationEntry>();

            public static void RegisterNavItem(string title, WebIcon icon, string url, Location location, string roles = null, Func<ISessionService, bool> shouldShow = null, int index = 0)
            {
                Trace.WriteLine("Registered Nav item named:" + title + " Location:" + location.ToString() + " URL:" + url);
                if (shouldShow == null) { shouldShow = (s) => { return true; }; }
                Items.Add(new NavigationItem()
                {
                    Icon = icon,
                    Roles = roles,
                    Title = title,
                    Url = url,
                    Location = location,
                    Index = index,
                    ShouldShow = shouldShow
                });
            }

            public static NavigationGroup RegisterNavGroup(string title, WebIcon icon, Location location, string roles = null, int index = 0)
            {
                var ret = new NavigationGroup()
                {
                    Icon = icon,
                    Roles = roles,
                    Title = title,
                    Location = location,
                    Index = index
                };

                Items.Add(ret);
                return ret;
            }

            public class NavigationEntry
            {
                public Location Location { get; set; }
                public int Index { get; set; }
                public string Title { get; set; }
                public string Roles { get; set; }
                public WebIcon Icon { get; set; }
            }

            public class NavigationItem : NavigationEntry
            {
                public string Url { get; set; }
                public Func<ISessionService, bool> ShouldShow { get; set; }
            }

            public class NavigationGroup : NavigationEntry
            {
                public List<NavigationItem> Items { get; set; } = new List<NavigationItem>();
            }

            public enum Location
            {
                Admin,
                User,
                MyCore,
                TopBarRight,
                TopBarLeft
            }

            private static ShellFlyoutItemContext SingleLevelContent(string title, string route, string icon, ContentType type)
            {
                var tli = new ShellFlyoutItemContext() { Title = title, Icon = icon, Route = route, TabBarVisible = false };
                var root = new ShellTabContext()
                {
                    Title = title,
                    Icon = icon,
                    Route = route
                };
                tli.Tabs.Add(root);
                root.Content.Add(new ShellContentContext()
                {
                    Title = title,
                    Icon = WebIcon.Duotone.Tachometer.CssClass,
                    Route = route,
                    Type = type,
                    TabBarVisible = false
                });
                return tli;
            }
            public static void GenerateAppUIContext(ISessionService session, ShellNavigationContext nav)
            {
                var types = BaseDB.DataTypes.Select(s => new { Type = s, Meta = s.Meta() });

                if (Settings.Current().Features.Notifications)
                {
                    nav.FlyoutItems.Add(SingleLevelContent("Notifications", "notifications", "fad fa-bell", ContentType.Notifications));
                }
                if (Settings.Current().Features.Messaging)
                {
                    nav.FlyoutItems.Add(SingleLevelContent("Messaging", "chat", "fad fa-comments", ContentType.Messaging));
                }
                //if (Settings.Current().Features.Tasks)
                //{
                //    //nav.FlyoutItems.Add(SingleLevelContent("Tasks", "tasks", "fad fa-tasks", ContentType.Tasks));
                //}
                if (Settings.Current().Features.UserDirectory && RoleLogic.IsInRole(session.CurrentUser, Constants.PermissionNames.UserDirectory))
                {
                    nav.FlyoutItems.Add(SingleLevelContent("User Directory", "directory", "fad fa-users", ContentType.UserDirectory));
                }



                foreach (var group in types.GroupBy(g => g.Meta.App).OrderBy(o => o.Key))
                {
                    var heading = new ShellFlyoutItemContext() { Title = group.Key ?? "Misc.", IsMenuItem = true };
                    nav.FlyoutItems.Add(heading);
                    int headingcount = 0;
                    foreach (var type in group)
                    {
                        var meta = type.Meta;



                        if (meta.AutoNav != AutoNav.None)
                        {
                            var tli = new ShellFlyoutItemContext() { Title = meta.Plural, Icon = meta.Icon, Route = type.Type.Name, TabBarVisible = false };

                            var dash = (meta.AutoNav & AutoNav.Dashboard) == AutoNav.Dashboard;
                            var create = (meta.AutoNav & AutoNav.Create) == AutoNav.Create;
                            var list = (meta.AutoNav & AutoNav.Listing) == AutoNav.Listing;
                            var details = (meta.AutoNav & AutoNav.Details) == AutoNav.Details;

                            var homeRoot = new ShellTabContext()
                            {
                                Title = meta.Plural,
                                Icon = meta.Icon,
                                Route = "home"
                            };
                            tli.Tabs.Add(homeRoot);

                            if (true)
                            {
                                if (dash)
                                {
                                    if (type.Type.HasDashboardPermissions(session))
                                    {
                                        if ((meta.CoreController & CoreController.Dashboard) == CoreController.Dashboard)
                                        {
                                            homeRoot.Content.Add(new ShellContentContext()
                                            {
                                                Title = "Dashboard",
                                                Icon = WebIcon.Duotone.Tachometer.CssClass,
                                                Route = "dashboard",
                                                Type = ContentType.Dashboard,
                                                TabBarVisible = false
                                            });
                                        }
                                    }

                                }
                                if (list)
                                {
                                    if (type.Type.HasListPermissions(session) ||type.Type.HasListTaggedPermissions(session) ||type.Type.HasListAssignedToPermissions(session) || type.Type.HasListMinePermissions(session) || type.Type.HasListOrgPermissions(session) || type.Type.HasListTeamPermissions(session) || type.Type.HasListDepartmentPermissions(session))
                                    {
                                        if ((meta.CoreController & CoreController.Listing) == CoreController.Listing)
                                        {
                                            var listing = new ShellContentContext()
                                            {
                                                Title = "Listing",
                                                Icon = WebIcon.Duotone.AlternateList.CssClass,
                                                Route = "listing",
                                                Type = ContentType.Listing,
                                                TabBarVisible = false
                                            };
                                            listing.Parameters.Add(new ShellContentContext.PageParameter() { Type = typeof(string).AssemblyQualifiedName, Value = type.Type.Name });
                                            homeRoot.Content.Add(listing);
                                            if (type.Type.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation)).Any())
                                            {
                                                homeRoot.Content.Add(new ShellContentContext()
                                                {
                                                    Title = "Map",
                                                    Icon = WebIcon.Duotone.AlternateList.CssClass,
                                                    Route = "map",
                                                    Type = ContentType.Map,
                                                    TabBarVisible = false
                                                });
                                            }
                                        }
                                    }
                                }
                                if (type.Type.HasAdminPermissions(session))
                                {
                                    homeRoot.Content.Add(new ShellContentContext()
                                    {
                                        Title = "Settings",
                                        Icon = WebIcon.Duotone.SquareVerticalSliders.CssClass,
                                        Route = "settings",
                                        Type = ContentType.TypeAdminSettings,
                                        TabBarVisible = false
                                    });
                                }
                                if (type.Type.HasViewPermissions(session))
                                {
                                    var detailsroot = new ShellTabContext()
                                    {
                                        Title = meta.Plural,
                                        Icon = meta.Icon,
                                        Route = "details",
                                        TabBarVisible = false
                                    };
                                    tli.Tabs.Add(detailsroot);

                                    if (type.Meta.ShowInfoPanel)
                                    {
                                        detailsroot.Content.Add(new ShellContentContext()
                                        {
                                            Title = "Info",
                                            Icon = WebIcon.Duotone.InfoSquare.CssClass,
                                            Route = "info",
                                            Type = ContentType.Info,
                                            TabBarVisible = false
                                        });
                                    }

                                    if (type.Meta.CanBeEdited && type.Type.HasEditPermissions(session))
                                    {
                                        detailsroot.Content.Add(new ShellContentContext()
                                        {
                                            Title = "Edit",
                                            Icon = WebIcon.Duotone.Edit.CssClass,
                                            Route = "edit",
                                            Type = ContentType.Edit,
                                            TabBarVisible = false
                                        });
                                    }

                                    if (type.Meta.Comments && type.Type.HasCommentsPermissions(session))
                                    {
                                        detailsroot.Content.Add(new ShellContentContext()
                                        {
                                            Title = "Comments",
                                            Icon = WebIcon.Duotone.comments.CssClass,
                                            Route = "comments",
                                            Type = ContentType.Comments,
                                            TabBarVisible = false
                                        });
                                    }

                                    if (type.Meta.Attachments && type.Type.HasCommentsPermissions(session))
                                    {
                                        detailsroot.Content.Add(new ShellContentContext()
                                        {
                                            Title = "Attachments",
                                            Icon = WebIcon.Duotone.comments.CssClass,
                                            Route = "attachments",
                                            Type = ContentType.Attachments,
                                            TabBarVisible = false
                                        });
                                    }

                                    if (type.Meta.AuditTrail && type.Type.HasAuditPermissions(session))
                                    {
                                        detailsroot.Content.Add(new ShellContentContext()
                                        {
                                            Title = "Audit",
                                            Icon = WebIcon.Duotone.ShieldCheck.CssClass,
                                            Route = "audit",
                                            Type = ContentType.Audit,
                                            TabBarVisible = false
                                        });
                                    }
                                }
                            }

                            if (homeRoot.Content.Any()) { nav.FlyoutItems.Add(tli); headingcount++; }
                        }
                    }
                    if (headingcount == 0) { nav.FlyoutItems.Remove(heading); }
                }
            }
            public static void GenerateWebUIContext(ISessionService session, UINavigationContext nav)
            {
                foreach (var adminView in CoreUI.ControllerPaths.Paths.Where(w => w.Group.ToLower() == "admin").Where(w => w.EnableMenu).OrderBy(o => o.Name))
                {
                    nav.AdminMenu.AddItem(adminView.Name.AddSpaces(), adminView.Icon ?? WebIcon.Duotone.UsersCog, "admin", "/core/view/admin/" + adminView.Name.ToLower());
                }
                foreach (var item in Items.Where(w => w.Location == Location.Admin && w is NavigationItem && (w as NavigationItem).ShouldShow(session)).Cast<NavigationItem>())
                {
                    nav.AdminMenu.AddItem(item.Title, item.Icon ?? WebIcon.Duotone.UsersCog, item.Roles, item.Url);
                }

                foreach (var report in CoreLogic.Reports.ReportDefinitions.OrderBy(o => o.Name))
                {
                    if(session.IsInRole(report.PermissionKey))
                    {
                        nav.ReportMenu.AddItem(report.Name,report.Icon,"", report.Group, null, BadgeType.danger, "showReport('"+ report.Id +"')", report.Description);
                    }
                }

                if (Settings.Current().Features.Social)
                {
                    nav.UserMenu.AddItem("Profile", WebIcon.Duotone.User, null, "/core/view/user/profile");
                }

                nav.UserMenu.AddItem("My Settings", WebIcon.Duotone.UserCog, null, "/core/view/user/settings");

                nav.UserMenu.AddItem("Tenant Manager", WebIcon.Duotone.PeopleCarry, Constants.PermissionNames.TenantAdmin, "/core/view/tenant/manager");


                foreach (var item in Items.Where(w => w.Location == Location.User && w is NavigationItem && (w as NavigationItem).ShouldShow(session)).Cast<NavigationItem>())
                {
                    nav.UserMenu.AddItem(item.Title, item.Icon ?? WebIcon.Duotone.Bug, item.Roles, item.Url);
                }
                if(session.IsAdmin)
                {
                    nav.UserMenu.AddItem("Documentation", WebIcon.Duotone.Books, null, "/core/view/support/documentation");
                }

                var my = nav.LeftNav("My Core", WebIcon.Duotone.Globe, null);
                var home = my.AddItem("Home", WebIcon.Duotone.home, null, "/core/view/user/home");
                if (Settings.Current().Features.UserDirectory)
                {
                    var dir = my.AddItem("User Directory", WebIcon.Duotone.AddressCard, null, "/core/view/user/directory");
                }
                foreach (var item in Items.Where(w => w.Location == Location.MyCore && w is NavigationItem && (w as NavigationItem).ShouldShow(session)).Cast<NavigationItem>())
                {
                    my.AddItem(item.Title, item.Icon ?? WebIcon.Duotone.UsersCog, item.Roles, item.Url);
                }
                /*
                var online = session.Data.Users.Where(w => w.LastRequest > DBUser.OnlineCutoff || w.LastRequest > DBUser.RecentlyOnlineCutoff).ToList();

                var onlineUsers = nav.RightNav("Online Users", WebIcon.Duotone.Users, RightNavTabStyle.Media);

                var onlineNow = onlineUsers.AddCategory("Online", WebIcon.Duotone.Globe, "user");
                var recentlyonline = onlineUsers.AddCategory("Recently Online", WebIcon.Duotone.UserCLock, "user");
                foreach (var user in online)
                {
                    if (user.IsOnline)
                    {
                        onlineNow.AddItem(user.DisplayName, new Guid(user.Id), RightNavItemStatus.success, "user", user.Logic(session).ProfileUrl);
                    }
                    else if (user.IsRecentlyOnline)
                    {
                        recentlyonline.AddItem(user.DisplayName, new Guid(user.Id), RightNavItemStatus.warning, "user", user.Logic(session).ProfileUrl);
                    }
                }*/

                nav.LeftSidebar.AddRange(StaticTypeMenus(session));

                var apps = session.Data.Set < DynamicApp>().Include(s => s.Definitions).Where(w => w.Definitions.Where(w => w.SidebarNavigation != Data.SQL.Entities.Dynamic.DynamicSidebarNavigation.Disabled).Any());

                foreach (var app in apps.OrderBy(o => o.Name))
                {
                    var heading = new LeftNavBarCategory() { Name = app.Name };
                    foreach (var def in app.Definitions.Where(w => w.SidebarNavigation != Data.SQL.Entities.Dynamic.DynamicSidebarNavigation.Disabled).OrderBy(o => o.Name))
                    {
                        if (def.SidebarNavigation == Data.SQL.Entities.Dynamic.DynamicSidebarNavigation.HomeGroup)
                        {
                            var roles = new List<string>() {
                                        session.DataPermissions.AdminPermission(def).Role,
                                        session.DataPermissions.ListMinePermission(def).Role,
                                        session.DataPermissions.ListPermission(def).Role,
                                        session.DataPermissions.DashboardPermission(def).Role
                                    };

                            var tli = heading.AddItem(def.Plural, WebIcon.FromString(def.Icon), String.Join(",", roles), "/core/d_" + def.Name + "/home");
                        }
                        if (def.SidebarNavigation == Data.SQL.Entities.Dynamic.DynamicSidebarNavigation.ListGroup)
                        {
                            var tli = heading.AddItem(def.Plural, WebIcon.FromString(def.Icon), null);

                            if (def.DashboardView)
                            {
                                if (def.HasDashboardPermissions(session))
                                {
                                    tli.AddItem("Dashboard", WebIcon.Duotone.Tachometer, null, "/core/d_" + def.Name.ToString().ToLower() + "/dashboard");
                                }

                            }
                            if (def.ListingView)
                            {
                                if (def.HasListPermissions(session) || def.HasListMinePermissions(session))
                                {
                                    tli.AddItem("List", WebIcon.Duotone.AlternateList, null, "/core/d_" + def.Name.ToString().ToLower() + "/listing");
                                }
                            }
                            if (def.CreateView && def.CanBeCreated)
                            {
                                if (def.HasCreatePermissions(session))
                                {
                                    tli.AddItem("Create", WebIcon.Duotone.PlusCircle, null, "/core/d_" + def.Name.ToString().ToLower() + "/create");
                                }
                            }
                        }
                    }
                    if (heading.Items.Any())
                    {
                        nav.LeftSidebar.Add(heading);
                    }
                }

            }

            public static void GenerateAppNavigation(SessionService session, NavigationViewModel ret)
            {
                var types = BaseDB.DataTypes.Where(w => w.Meta().AutoNav != AutoNav.None).Where(w => w.HasViewPermissions(session)).GroupBy(g => g.Meta().App);
                foreach(var app in types)
                {
                    var a = new NavigationViewModel.App() { Title = app.Key};
                    ret.Apps.Add(a);
                    foreach(var type in app)
                    {
                        a.Items.Add(new NavigationViewModel.App.Item() { Title = type.Meta().Plural, DataType = type.Name, Icon = type.Meta().Icon });
                    }
                }
            }
        }

        private static List<LeftNavBarCategory> _StaticTypeMenus = null;
        private static List<LeftNavBarCategory> StaticTypeMenus(ISessionService session)
        {
            if (true)//_StaticTypeMenus == null)
            {
                _StaticTypeMenus = new List<LeftNavBarCategory>();
                var types = BaseDB.DataTypes.Select(s => new { Type = s, Meta = s.Meta() });
                if (Settings.Current().UI.AppMenuStyle == Settings.UISettings.AppMenuStyles.Collapsed)
                {
                    var heading = new LeftNavBarCategory() { Name = "Apps" };
                    _StaticTypeMenus.Add(heading);
                    //var customOrder = new List<string>
                    //    {
                    //        "My Centre", "Service Centre", "CRM", "Billing & Charging", "HR", "Stock Manager", "Logistics & WHM"
                    //    };


                    // Custom Order for Integrity, Rivapharm
                    // var customOrder = new List<string>
                    //     {
                    //         "Service Centre", "CRM", "Billing & Charging", "HR", "Procurement", "Stock Manager", "Logistics & WHM"
                    //     };

                    // Custom Order for Tac V2
                    var customOrder = new List<string>
                    {
                        "Service Centre", "CRM", "Operations", "HR", "Procurement", "Online Store"
                    };

                    var subOrder = new Dictionary<string, List<string>>
                    {
                        ["Service Centre"] = new() { "Job Requests", "Tasks" },
                        ["CRM"] = new() { "Contacts", "Customers", "Address", "Orders", "Invoices", "Return Request" },
                        ["Operations"] = new() { "Consignments", "Sales Listings", "Sales Channels", "Locations", "Products and Services", "Stock", "Vehicles", "Routes" },
                        ["HR"] = new() { "Holiday Manager", "Employees", "Employee Attendance", "Department", "Team" },
                        ["Procurement"] = new() { "Purchase Orders", "Supplier Management" },
                        ["Online Store"] = new() { "Stores", "Shopping Cart", "Categories", "Store Listings", "Payments" }
                    };

                    foreach (var group in types
                        .GroupBy(g => g.Meta.App)
                        .OrderBy(g =>
                            customOrder.IndexOf(g.Key ?? "") >= 0
                                ? customOrder.IndexOf(g.Key ?? "")
                                : int.MaxValue))
                    {
                        var icon = group.Select(s => s.Meta.AppIcon).Where(w => w != null).FirstOrDefault() ?? "fad fa-circle";
                        var appgroup = heading.AddItem(group.Key, WebIcon.FromString(icon), String.Join(",", group.SelectMany(s => new List<string>() {
                              session.DataPermissions.AdminPermission(s.Type.Name).Role,
                              session.DataPermissions.ListMinePermission(s.Type.Name).Role,
                              session.DataPermissions.ListAssignedToPermission(s.Type.Name).Role,
                              session.DataPermissions.ListTaggedPermission(s.Type.Name).Role,
                                        session.DataPermissions.ListPermission(s.Type.Name).Role,
                                        session.DataPermissions.ListMyOrganisationPermission(s.Type.Name).Role,
                                         session.DataPermissions.ListMyDepartmentPermission(s.Type.Name).Role,
                                           session.DataPermissions.ListMyTeamPermission(s.Type.Name).Role,
                                        session.DataPermissions.DashboardPermission(s.Type.Name).Role
                        })), null);

                        //TAC V2 Sub menu ordering
                        var orderedItems = subOrder.ContainsKey(group.Key ?? "")
                            ? group.OrderBy(x => subOrder[group.Key].IndexOf(x.Meta.Name ?? "")).ToList()
                            : group.ToList();

                        foreach (var type in orderedItems)
                        {
                            var roles = new List<string>() {
                                    session.DataPermissions.AdminPermission(type.Type.Name).Role,
                                    session.DataPermissions.ListMinePermission(type.Type.Name).Role,
                                    session.DataPermissions.ListAssignedToPermission(type.Type.Name).Role,
                                    session.DataPermissions.ListTaggedPermission(type.Type.Name).Role,
                                    session.DataPermissions.ListPermission(type.Type.Name).Role,
                                       session.DataPermissions.ListMyOrganisationPermission(type.Type.Name).Role,
                                     session.DataPermissions.ListMyDepartmentPermission(type.Type.Name).Role,
                                       session.DataPermissions.ListMyTeamPermission(type.Type.Name).Role,
                                    session.DataPermissions.DashboardPermission(type.Type.Name).Role
                                };

                            var meta = type.Meta;
                            //if (meta.Name == "Task" && meta.AutoNav == AutoNav.None) { 
                            //    var tli = appgroup.AddItem(meta.Plural, WebIcon.FromString(meta.Icon), String.Join(",", roles), "/core/view/user/tasks");
                            //}
                            if (meta.AutoNav != AutoNav.None)
                            {
                                var tli = appgroup.AddItem(meta.Plural, WebIcon.FromString(meta.Icon), String.Join(",", roles), "/core/" + type.Type.Name + "/home");
                            }
                        }
                        if (!appgroup.Items.Any())
                        {
                            heading.Items.Remove(appgroup);
                        }
                    }
                }
                else
                {
                    foreach (var group in types.GroupBy(g => g.Meta.App).OrderBy(o => o.Key))
                    {
                        var heading = new LeftNavBarCategory() { Name = group.Key ?? "Misc." };
                        foreach (var type in group)
                        {
                            var meta = type.Meta;
                            if (meta.AutoNav != AutoNav.None)
                            {
                                if (meta.AutoNav == AutoNav.Home)
                                {
                                    var roles = new List<string>()
                                    {
                                        session.DataPermissions.AdminPermission(type.Type.Name).Role,
                                        session.DataPermissions.ListMinePermission(type.Type.Name).Role,
                                        session.DataPermissions.ListAssignedToPermission(type.Type.Name).Role,
                                        session.DataPermissions.ListTaggedPermission(type.Type.Name).Role,
                                        session.DataPermissions.ListPermission(type.Type.Name).Role,
                                        session.DataPermissions.ListMyOrganisationPermission(type.Type.Name).Role,
                                        session.DataPermissions.ListMyDepartmentPermission(type.Type.Name).Role,
                                        session.DataPermissions.ListMyTeamPermission(type.Type.Name).Role,
                                        session.DataPermissions.DashboardPermission(type.Type.Name).Role
                                    };

                                    var tli = heading.AddItem(meta.Plural, WebIcon.FromString(meta.Icon), String.Join(",", roles), "/core/" + type.Type.Name + "/home");
                                }
                                else
                                {
                                    var tli = heading.AddItem(meta.Plural, WebIcon.FromString(meta.Icon), null);

                                    var dash = (meta.AutoNav & AutoNav.Dashboard) == AutoNav.Dashboard;
                                    var create = (meta.AutoNav & AutoNav.Create) == AutoNav.Create;
                                    var list = (meta.AutoNav & AutoNav.Listing) == AutoNav.Listing;
                                    var details = (meta.AutoNav & AutoNav.Details) == AutoNav.Details;

                                    if (true)
                                    {
                                        if (dash)
                                        {
                                            if (type.Type.HasDashboardPermissions(session))
                                            {
                                                if ((meta.CoreController & CoreController.Dashboard) == CoreController.Dashboard)
                                                {
                                                    tli.AddItem("Dashboard", WebIcon.Duotone.Tachometer, null, "/core/" + type.Type.Name.ToString().ToLower() + "/dashboard");
                                                }
                                            }

                                        }
                                        if (list)
                                        {
                                            if (type.Type.HasListPermissions(session) ||type.Type.HasListTaggedPermissions(session) ||type.Type.HasListAssignedToPermissions(session) || type.Type.HasListMinePermissions(session) || type.Type.HasListDepartmentPermissions(session) || type.Type.HasListTeamPermissions(session) || type.Type.HasListOrgPermissions(session))
                                            {
                                                if ((meta.CoreController & CoreController.Listing) == CoreController.Listing)
                                                {
                                                    tli.AddItem("List", WebIcon.Duotone.AlternateList, null, "/core/" + type.Type.Name.ToString().ToLower() + "/listing");
                                                }
                                            }
                                        }
                                        if (create && type.Type.Meta().CanBeCreated)
                                        {
                                            if (type.Type.HasCreatePermissions(session))
                                            {
                                                if ((meta.CoreController & CoreController.Create) == CoreController.Create)
                                                {
                                                    tli.AddItem("Create", WebIcon.Duotone.PlusCircle, null, "/core/" + type.Type.Name.ToString().ToLower() + "/create");
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (details)
                                        {
                                            if ((meta.CoreController & CoreController.Details) == CoreController.Details)
                                            {
                                                tli.AddItem("Home", WebIcon.Duotone.home, null, "/core/" + type.Type.Name.ToString().ToLower() + "/cover");
                                            }
                                        }
                                    }
                                    if (type.Type.HasAdminPermissions(session))
                                    {
                                        tli.AddItem("Settings", WebIcon.Duotone.SquareVerticalSliders, null, "/core/" + type.Type.Name.ToString().ToLower() + "/type");
                                    }
                                    if (!tli.Items.Any()) { heading.Items.Remove(tli); }
                                }
                            }
                        }
                        if (heading.Items.Any())
                        {
                            _StaticTypeMenus.Add(heading);
                        }
                    }
                }
            }
            return _StaticTypeMenus;
        }

        public CoreUI(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddBlazorDownloadFile();
            
            /*
            var containers =
            from assembly in AppDomain.CurrentDomain.GetAssemblies().Where(w => !w.FullName.Contains("Pomelo"))
            from type in assembly.GetTypes()
            where type.IsSubclassOf(typeof(ControllerPathContainer))
            select type;*/
          
            foreach (var container in BaseDB.AllTypes?.Where(w =>w != null && w.IsSubclassOf(typeof(ControllerPathContainer))) ?? new List<Type>())
            {
                ((ControllerPathContainer)Activator.CreateInstance(container)).Init();
            }


        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

        }

        static List<ListItem> _IconListPicker;
        public static List<ListItem> IconListPicker()
        {
            if (_IconListPicker != null) { return _IconListPicker; }
            var ret = WebIcon.AllIcons().Select(s => WebIcon.FromString(s)).Select(s => new ListItem(s.Name.Replace("-", " ").AddSpaces().AddCapital(), s.CssClass, s.CssClass)).ToList();
            _IconListPicker = ret;
            return _IconListPicker;
        }
    }
}
