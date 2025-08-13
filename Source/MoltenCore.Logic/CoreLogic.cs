using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MoltenCore.Attributes;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using System.Reflection;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authentication;
using System.Diagnostics;
using MoltenCore.Web.UI;
using MoltenCore.Data.SQL.Entities.System;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data;

namespace MoltenCore.Logic
{
    public class CoreLogic
    {
        public static DateTime Booted = DateTime.Now;
        public static TimeSpan Uptime => DateTime.Now - Booted;

        public static double MaxCpu { get; set; }
        public static async Task<double> CpuUsage()
        {
            var startTime = DateTime.UtcNow;
            var startCpuUsage = Process.GetCurrentProcess().TotalProcessorTime;
            await Task.Delay(500);

            var endTime = DateTime.UtcNow;
            var endCpuUsage = Process.GetCurrentProcess().TotalProcessorTime;
            var cpuUsedMs = (endCpuUsage - startCpuUsage).TotalMilliseconds;
            var totalMsPassed = (endTime - startTime).TotalMilliseconds;
            var cpuUsageTotal = cpuUsedMs / (Environment.ProcessorCount * totalMsPassed);
            var ret =  Math.Round(cpuUsageTotal * 100, 2);
            if (ret > MaxCpu) { MaxCpu = ret; }
            return ret;
        }

        public static long MaxRam { get; set; }
        public static long RamUsage()
        {
            var ret =  ((Process.GetCurrentProcess().WorkingSet64 / 1024) / 1024);
            if (ret > MaxRam) { MaxRam = ret; }
            return ret;
        }

        public static class Reports
        {
            public static ReportDefinition RegisterReport(string name, string permissionKey, string description, string group, WebIcon icon, Func<ISessionService, ReportContext, Task<Report>> generator, Func<ISessionService,ReportContext> contextGenerator = null)
            {
                if (contextGenerator == null) { contextGenerator = ((x) => { return new ReportContext(); }); }
                var report = new ReportDefinition(name, permissionKey, description,group, icon, generator, contextGenerator);
                ReportDefinitions.Add(report);
                return report;
            }
            public static List<ReportDefinition> ReportDefinitions { get; set; } = new List<ReportDefinition>();
            public class ReportDefinition
            {
                public ReportDefinition(string name, string permissionKey, string description,string group, WebIcon icon, Func<ISessionService, ReportContext, Task<Report>> generator, Func<ISessionService, ReportContext> contextGenerator)
                {
                    Name = name;
                    Description = description;
                    Group = group;
                    _PermissionKey = permissionKey;
                    Icon = icon;
                    Generator = generator;
                    Id = Guid.NewGuid();
                    ContextGenerator = contextGenerator;
                }
                public Guid Id { get; set; }
                public string Name { get; set; }
                public string Group { get; set; }
                public WebIcon Icon { get; set; }
                public string Description { get; set; }
                private string _PermissionKey;
                public string PermissionKey
                {
                    get { return "REPORT_" + _PermissionKey; }
                }
                public Func<ISessionService, ReportContext, Task<Report>> Generator { get; set; }
                public Func<ISessionService, ReportContext> ContextGenerator { get; set; }
            }
        }

        public static class Dictionaries
        {
            private static Dictionary<string, Definition> DictionaryCache = new Dictionary<string, Definition>();
            private static bool HasInitialized = false;
            public static async Task InitDictionaries(ISessionService session)
            {
                if (HasInitialized) { return; }
                foreach (var tenant in session.Data.Set<Tenant>().IgnoreQueryFilters())
                {
                    using (var ctx = session.NewContext())
                    {
                        var t = ctx.Set<Tenant>().Single(s => s.Id == tenant.Id);
                        ctx.TenantId = t.Id;
                        var dics = CoreLogic.Dictionaries.DictionaryCache;
                        foreach (var dictionary in dics.Where(w => w.Value.Parent == null))
                        {
                            var values = dictionary.Value;
                            var match = ctx.Set<Dictionary>().SingleOrDefault(s => s.Key == dictionary.Key);
                            if (match == null)
                            {
                                match = AddDictionary(ctx, dictionary.Value, t);

                            }
                            else
                            {
                                match.Name = values.Name;
                                match.Description = values.Description;
                                match.Icon = values.Icon.CssClass;
                                match.SystemGenerated = true;

                                foreach (var member in values.Members)
                                {
                                    SyncDictionaryItem(match, null, ctx, member, t);
                                }

                                foreach (var dic in values.SubDictionaries)
                                {
                                    SyncChildDictionary(match, ctx, dic, t);
                                }
                            }
                        }
                        ctx.PushChanges();
                    }
                }
                HasInitialized = true;
            }

            private static void SyncChildDictionary(Dictionary dictionary, BaseDB ctx, CoreLogic.Dictionaries.Definition dic, Tenant tenant)
            {
                ctx.Entry(dictionary).Collection(nameof(dictionary.SubDictionaries));
                var found = dictionary.SubDictionaries.FirstOrDefault(f => f.Key == dic.Key);
                if (found == null)
                {
                    found = new Dictionary() { Parent = dictionary, Name = dic.Name, Key = dic.Key, Icon = dic.Icon.CssClass, SystemGenerated = true, Tenant = tenant };
                    ctx.Add(found);
                }
                else
                {
                    found.Name = dic.Name;
                    found.Icon = dic.Icon.CssClass;
                }

                foreach (var member in dic.Members)
                {
                    SyncDictionaryItem(found, null, ctx, member, tenant);
                }

                foreach (var childDic in dic.SubDictionaries)
                {
                    SyncChildDictionary(found, ctx, childDic, tenant);
                }
            }

            private static void SyncDictionaryItem(Dictionary dictionary, DictionaryItem item, BaseDB ctx, CoreLogic.Dictionaries.Definition.Member member, Tenant tenant)
            {
                ctx.Entry(dictionary).Collection(nameof(dictionary.Members));
                var found = dictionary.Members.FirstOrDefault(f => f.Key == member.Key);
                if (found == null)
                {
                    found = new DictionaryItem() { Dictionary = dictionary, Group = item, Name = member.Name, Icon = member.Icon.CssClass, Color = member.Color, SystemGenerated = true, Value = member.Key, Tenant = tenant };
                    ctx.Add(found);
                }
                else
                {
                    found.Name = member.Name;
                    found.Icon = member.Icon.CssClass;
                    found.Color = member.Color;
                }


                ctx.Entry(found).Collection(nameof(found.Members));
                foreach (var child in member.Members)
                {
                    SyncDictionaryItem(dictionary, found, ctx, child, tenant);
                }
            }

            private static Dictionary AddDictionary(BaseDB ctx, CoreLogic.Dictionaries.Definition dic, Tenant tenant)
            {
                var ret = new Data.SQL.Entities.System.Dictionary()
                {
                    Key = dic.Key,
                    Name = dic.Name,
                    Description = dic.Description,
                    Tenant = tenant,
                    Icon = dic.Icon.CssClass,
                    SystemGenerated = true
                };
                ctx.Set<Dictionary>().Add(ret);

                foreach (var member in dic.Members)
                {
                    AddItemToDictionary(ret, ctx, member, tenant);
                }

                foreach (var member in dic.SubDictionaries)
                {
                    AddSubDictionary(ret, ctx, member, tenant);
                }
                return ret;
            }

            private static Dictionary AddSubDictionary(Dictionary parent, BaseDB ctx, CoreLogic.Dictionaries.Definition dic, Tenant tenant)
            {
                var ret = new Data.SQL.Entities.System.Dictionary()
                {
                    Key = dic.Key,
                    Name = dic.Name,
                    Description = dic.Description,
                    Tenant = tenant,
                    Icon = dic.Icon.CssClass,
                    SystemGenerated = true,
                    Parent = parent
                };
                ctx.Set<Dictionary>().Add(ret);

                foreach (var member in dic.Members)
                {
                    AddItemToDictionary(ret, ctx, member, tenant);
                }

                foreach (var member in dic.SubDictionaries)
                {
                    AddSubDictionary(ret, ctx, member, tenant);
                }
                return ret;
            }

            private static void AddItemToDictionary(Dictionary dic, BaseDB ctx, CoreLogic.Dictionaries.Definition.Member member, Tenant tenant)
            {
                var item = new DictionaryItem() { Dictionary = dic, Name = member.Name, Icon = member.Icon.CssClass, Color = member.Color, SystemGenerated = true, Value = member.Key, Tenant = tenant };
                ctx.Add(item);
                foreach (var child in member.Members)
                {
                    AddItemToDictionaryItem(item, ctx, child, tenant);
                }
            }

            private static void AddItemToDictionaryItem(DictionaryItem parent, BaseDB ctx, CoreLogic.Dictionaries.Definition.Member member, Tenant tenant)
            {
                var item = new DictionaryItem() { Group = parent, Name = member.Name, Icon = member.Icon.CssClass, Color = member.Color, SystemGenerated = true, Value = member.Key, Tenant = tenant };
                ctx.Add(item);
                foreach (var child in member.Members)
                {
                    AddItemToDictionaryItem(item, ctx, child, tenant);
                }
            }
            public class Definition
            {
                public string Name { get; set; }
                public string Description { get; set; }
                public string Key { get; set; }
                public WebIcon Icon { get; set; }
                public bool IsChild { get; set; }
                public Definition Parent { get; set; }

                public List<Member> Members { get; set; } = new List<Member>();
                public List<Definition> SubDictionaries { get; set; } = new List<Definition>();

                public Member AddMember(string name, string key, WebIcon Icon, string color)
                {
                    var member = new Member()
                    {
                        Name = name,
                        Key = key,
                        Color = color,
                        Icon = Icon
                    };
                    Members.Add(member);
                    return member;
                }

                public Definition AddDictionary(string name, string key, string description, WebIcon Icon)
                {
                    var ret = new Definition()
                    {
                        Name = name,
                        Description = description,
                        Key = key,
                        Icon = Icon,
                        IsChild = true,
                        Parent = this
                    };
                    SubDictionaries.Add(ret);
                    DictionaryCache.Add(key, ret);
                    return ret;
                }

                public class Member
                {
                    public string Name { get; set; }
                    public string Key { get; set; }
                    public WebIcon Icon { get; set; }
                    public string Color { get; set; }
                    public List<Member> Members { get; set; } = new List<Member>();

                    public Member AddMember(string name, string key, WebIcon Icon, string color)
                    {
                        var member = new Member()
                        {
                            Name = name,
                            Key = key,
                            Color = color,
                            Icon = Icon
                        };
                        Members.Add(member);
                        return member;
                    }
                }
            }
            public static Definition RegisterDictionary(string name, string key, string description, WebIcon Icon)
            {
                var ret = new Definition()
                {
                    Name = name,
                    Description = description,
                    Key = key,
                    Icon = Icon
                };
                DictionaryCache.Add(key, ret);
                return ret;
            }
        }

        public static class TypeActions
        {
            private static Dictionary<Type, Entry> Current = new Dictionary<Type, Entry>();

            public static void RegisterInstanceAction(Type type, EntityInstanceAction action, string description, Func<ISessionService, object, bool> shouldShow = null, bool details = true, bool tableRow = false, int index = 1)
            {
                action.Description = description;
                Trace.WriteLine("Registered Instance Action for Type:" + type.Name + " Named:" + action.Name + " Description:" + description);
                var entry = GetEntry(type);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x, y) => { return true; };
                }
                entry.InstanceActions.Add(new Entry.TypeAction() { Index = index, Action = action, ShouldShow = allow, ShowOnTable = tableRow, ShowOnDetails = details, Description = description });
            }

            public static void RegisterTypeAction(Type type, EntityInstanceAction action, string description, Func<ISessionService, object, bool> shouldShow = null, int index = 1)
            {
                action.Description = description;
                Trace.WriteLine("Registered Action for Type:" + type.Name + " Named:" + action.Name + " Description:" + description);
                var entry = GetEntry(type);
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x, y) => { return true; };
                }
                entry.InstanceActions.Add(new Entry.TypeAction() { Index = index, Action = action, ShouldShow = allow, IsTypeAction = true, Description = description });
            }

            public static void RegisterUserAction( EntityInstanceAction action, bool settings, bool admin, bool profile, string description, Func<ISessionService, object, bool> shouldShow = null, int index = 1)
            {
                action.Description = description;
                Trace.WriteLine("Registered User Action Named:" + action.Name);
                var entry = GetEntry(typeof(DBUser));
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x, y) => { return true; };
                }
                entry.InstanceActions.Add(new Entry.TypeAction() { Index = index, Action = action, ShouldShow = allow, ShowOnProfile = profile, ShowOnSettings = settings, ShowOnAdmin = admin, Description = description });
            }

            public static void RegisterTenantAction(EntityInstanceAction action, bool manager, string description, Func<ISessionService, object, bool> shouldShow = null, int index = 1)
            {
                action.Description = description;
                Trace.WriteLine("Registered Tenant Action Named:" + action.Name);
                var entry = GetEntry(typeof(Tenant));
                var allow = shouldShow;
                if (allow == null)
                {
                    allow = (x, y) => { return true; };
                }
                entry.InstanceActions.Add(new Entry.TypeAction() { Index = index, Action = action, ShouldShow = allow, Description = description });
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
                public List<TypeAction> InstanceActions { get; set; } = new List<TypeAction>();

                public class TypeAction
                {
                    public int Index { get; set; }
                    public bool ShowOnTable { get; set; }
                    public bool ShowOnDetails { get; set; }
                    public bool ShowOnSettings { get; set; }
                    public bool ShowOnAdmin { get; set; }
                    public bool ShowOnProfile { get; set; }
                    public bool ShowOnManager { get; set; }
                    public EntityInstanceAction Action { get; set; }
                    public Func<ISessionService, object, bool> ShouldShow { get; set; }
                    public bool IsTypeAction { get;  set; }
                    public string Description { get;  set; }
                }
            }

            public class EntityInstanceAction
            {
                public EntityInstanceAction(string generalName, Func<ISessionService, object, string> name, WebIcon icon, Func<IUserInteraction, object, Task<EntityActionResult>> action, string group = null)
                {
                    Icon = icon;
                    _name = generalName;
                    Name = name;
                    Action = action;
                    Type = ActionTypes.Action;
                    Group = group;
                }

                public EntityInstanceAction(string name, WebIcon icon, Func<IUserInteraction, object, Task<EntityActionResult>> action, string group = null)
                {
                    Icon = icon;
                    _name = name;
                    Action = action;
                    Name = (ui, instance) => {
                        return _name;
                    };
                    Type = ActionTypes.Action;
                    Group = group;
                }

                public EntityInstanceAction(string name, WebIcon icon, Func<IUserInteraction, object, string> urlBuilder, bool external = false, string group = null)
                {
                    Icon = icon;
                    _name = name;
                    Url = urlBuilder;
                    Type = ActionTypes.Url;
                    Name = (ui, instance) => {
                        return _name;
                    };
                    if (external)
                    {
                        Type = ActionTypes.ExternalUrl;
                    }
                    Group = group;
                }

                public string _name { get;  }
                public Func<ISessionService, object, string> Name { get; set; }
                public WebIcon Icon { get; set; }
                public Func<IUserInteraction, object, string> Url { get; set; }
                public Func<IUserInteraction, object, string> OnClick { get; set; }
                public Func<IUserInteraction, object, Task<EntityActionResult>> Action { get; set; }
                public string Group { get; set; }
                public ActionTypes Type { get; set; }
                

                public Type CreateType { get; set; }
                public object ParentModel { get; set; }
                public string Description { get;  set; }
            }

            public enum ActionTypes
            {
                Url,
                ExternalUrl,
                Action
            }

            public static List<Entry.TypeAction> InstanceLevelActions(Type type)
            {
                var entry = GetEntry(type);
                return entry.InstanceActions.Where(w => !w.IsTypeAction).ToList();
            }

            public static List<Entry.TypeAction> TypeLevelActions(Type type)
            {
                var entry = GetEntry(type);
                return entry.InstanceActions.Where(w => w.IsTypeAction).ToList();
            }

            public static List<Entry.TypeAction> TenantManagerActions()
            {
                var entry = GetEntry(typeof(Tenant));
                return entry.InstanceActions.ToList();
            }

            public static List<Entry.TypeAction> UserTableActions()
            {
                var entry = GetEntry(typeof(DBUser));
                return entry.InstanceActions.Where(w => w.ShowOnTable).ToList();
            }

            public static List<Entry.TypeAction> UserProfileActions()
            {
                var entry = GetEntry(typeof(DBUser));
                return entry.InstanceActions.Where(w => w.ShowOnProfile).ToList();
            }

            public static List<Entry.TypeAction> UserSettingsActions()
            {
                var entry = GetEntry(typeof(DBUser));
                return entry.InstanceActions.Where(w => w.ShowOnSettings).ToList();
            }
            public static List<Entry.TypeAction> UserAdminActions()
            {
                var entry = GetEntry(typeof(DBUser));
                return entry.InstanceActions.Where(w => w.ShowOnAdmin).ToList();
            }
        }

        public class Notifications
        {
            public static Dictionary<string, NotificationDelegate> Handlers { get; set; } = new Dictionary<string, NotificationDelegate>();
            public static NotificationDelegate EntityDetails { get; set; }
            public static NotificationDelegate EntityComment { get; set; }
            public static NotificationDelegate ProcessApproval { get;  set; }

            public static NotificationDelegate GetHandler(string identifier)
            {
                if(Handlers.ContainsKey(identifier))
                {
                    return Handlers[identifier];
                }
                return null;
            }
            public class CreateContext
            {
                public DBUser Sender { get; set; }
                public DBUser Receiver { get; set; }
                public BaseDB Data { get; set; }
                public ISessionService Session { get; set; }
                public object Context { get; set; }
                public string Message { get;  set; }
                public string Title { get;  set; }
                public WebIcon Icon { get;  set; }
            }
            public static NotificationDelegate RegisterHandler(string identifier, Func<CreateContext, Notification> notificationCreate, Func<ISessionService,Notification,NotificationModel> modelProvider,  Func<IUserInteraction, Notification, Task<NotificationHandlerResponse>> handler)
            {
                var ret = new NotificationDelegate(notificationCreate, modelProvider, handler) { 
                    Identifier = identifier
                };

                Handlers.Add(identifier, ret);
                return ret;
            }

            public class NotificationHandlerResponse
            {
                public string Message { get; set; }
                public bool Success { get; set; }
            }

            public class NotificationDelegate
            {
                public NotificationDelegate(Func<CreateContext, Notification> notificationCreate, Func<ISessionService, Notification, NotificationModel> modelProvider, Func<IUserInteraction, Notification, Task<NotificationHandlerResponse>> handler)
                {
                    CreateNotification = notificationCreate;
                    ProvideModel = modelProvider;
                    HandleClick = handler;
                }
                public string Identifier { get; set; }
                private Func<IUserInteraction, Notification, Task<NotificationHandlerResponse>> HandleClick { get; set; }
                private Func<ISessionService, Notification, NotificationModel> ProvideModel { get; set; }
                private Func<CreateContext, Notification> CreateNotification { get; set; }

                public async Task<NotificationHandlerResponse> Click(IUserInteraction ui, Notification not)
                {
                    not.Clicked = true;
                    ui.Session.SaveChanges();
                    return await HandleClick(ui, not);
                }

                public async Task<Notification> Send(ISessionService session, object context, DBUser sender, DBUser receiver, string title = null,  string message = null, WebIcon icon = null, Guid[] releatedEntities = null, BaseDB db = null)
                {
                    var notification =  CreateNotification(new CreateContext() { 
                         Context = context,
                         Sender = sender,
                         Session = session,
                         Data = db ?? session.Data,
                         Receiver = receiver,
                         Message = message,
                         Title = title,
                         Icon = icon
                    });

                    var userLogic = receiver.Logic();
                    var connectedEntities = new List<Guid>();
                    if (releatedEntities != null) { connectedEntities.AddRange(releatedEntities); }
                  
                    if(context is BaseEntity)
                    {
                        connectedEntities.Add((context as BaseEntity).Id);
                    }
                    else
                    {
                        var props = context.GetType().GetProperties().Where(w => typeof(BaseEntity).IsAssignableFrom(w.PropertyType)).ToList();
                        if (props.Any())
                        {
                            foreach(var prop in props)
                            {
                                var val = prop.GetValue(context);
                                if(val != null && val is BaseEntity)
                                {
                                    connectedEntities.Add((val as BaseEntity).Id);
                                }
                            }
                        }
                    }

                    connectedEntities = connectedEntities.Distinct().ToList();

                    if (receiver.EmailNotifications)
                    {
                        await userLogic.SendEmail(connectedEntities, session, receiver, CommunicationLog.Types.Notification, message, "You have a new notification");
                    }
                    if (receiver.SMSNotifications)
                    {
                        userLogic.SendSMS(connectedEntities, session, receiver, CommunicationLog.Types.Notification, Settings.Current().Platform.Name + " Notification: " + message + " " + Settings.Current().Platform.RootUrl);
                    }

                    if (session.Data.Set<MobileDevice>().Count(w => w.AssignedTo.Id == receiver.Id && w.PushToken != null) > 0)
                    {
                        var devices = session.Data.Set<MobileDevice>().Where(w => w.AssignedTo.Id == receiver.Id && w.PushToken != null).ToList();
                        foreach (var d in devices)
                        {
                            await userLogic.SendPush(connectedEntities, session, receiver, CommunicationLog.Types.Notification, d, message, "Notification", null);
                        }
                    }

                    return notification;
                }

                public NotificationModel Model(ISessionService session, Notification not)
                {
                    return ProvideModel(session, not);
                }
            }
        }

        public class ScheduledTasks
        {
            public static List<TaskContext> Tasks = new List<TaskContext>();
            public class TaskContext
            {
                public string Name { get; set; }
                public IntervalType Type { get; set; }
                public int Interval { get; set; }
                public Func<ISessionService,Task> Task { get; set; }

                public DateTime? LastRun { get; set; }
                public bool InProgress { get; set; }
                public TimeSpan LastDuration { get; set; }
                public string Message { get; set; }
                //public string Url => "/core/view/task/" + Name;

                public DateTime NextRun
                {
                    get
                    {
                        if (!LastRun.HasValue) { return DateTime.Now.AddDays(-1); }
                        switch (Type)
                        {
                            case IntervalType.Second:
                                return LastRun.Value.AddSeconds(Interval);
                            case IntervalType.Minute:
                                return LastRun.Value.AddMinutes(Interval);
                            case IntervalType.Hour:
                                return LastRun.Value.AddHours(Interval);
                            case IntervalType.Day:
                                return LastRun.Value.AddDays(Interval);
                        }
                        return DateTime.Now;
                    }
                }

                public bool Failed { get; set; }
            }

            public static List<TaskContext> NeedsRunning()
            {
                return Tasks.Where(w => w.NextRun < DateTime.Now && !w.InProgress).ToList();
            }

            public enum IntervalType
            {
                Second,
                Minute,
                Hour,
                Day
            }

            public static void RegisterTask(string name, IntervalType type, int interval, Func<ISessionService,Task> task)
            {
                Trace.WriteLine("Registered Task  Named:" + name);
                if (Tasks.Where(w => w.Name == name).Any()) { throw new Exception("Duplicate task name, unable to proceed."); }
                Tasks.Add(new TaskContext()
                {
                    Interval = interval,
                    Name = name,
                    Task = task,
                    Type = type
                });
            }
        }

        public class Events
        {
            public class System
            {
                public static void RegisterBootHandler(string name, Action<ISessionService, Handlers.Event<Handlers.SystemBootEvent>> handler)
                {
                    Handlers.SystemBoot.TryAdd(name, handler);
                }

                public static void RegisterSettingsSavedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.SettingsSavedEvent>> handler)
                {
                    Handlers.SettingsSaved.TryAdd(name, handler);
                }
                public static void RegisterThemeSavedHandlerHandler(string name, Action<ISessionService, Handlers.Event<Handlers.ThemeSavedEvent>> handler)
                {
                    Handlers.ThemeSaved.TryAdd(name, handler);
                }
                public static void RegisterWebRequestHandler(string name, Action<ISessionService, Handlers.Event<Handlers.WebRequestEvent>> handler)
                {
                    Handlers.WebRequest.TryAdd(name, handler);
                }

                public static void RegisterNotFoundHandler(string name, Action<ISessionService, Handlers.Event<Handlers.NotfoundEvent>> handler)
                {
                    Handlers.Notfound.TryAdd(name, handler);
                }

                public static void RegisterSendEmailHandler(string name, Action<ISessionService, Handlers.Event<Handlers.SentEmailEvent>> handler)
                {
                    Handlers.SentEmail.TryAdd(name, handler);
                }

                public static void RegisterSendSMSHandler(string name, Action<ISessionService, Handlers.Event<Handlers.SentSMSEvent>> handler)
                {
                    Handlers.SentSMS.TryAdd(name, handler);
                }



                public class Handlers
                {
                    public static void TriggerBoot(SystemBootEvent eventData)
                    {
                        var ev = new Event<SystemBootEvent>(Event<SystemBootEvent>.Types.SystemBoot, eventData);
                        var handlers = SystemBoot.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("System Event: Boot: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }
                    }

                    public static void TriggerSettingsSaved(SettingsSavedEvent eventData)
                    {
                        var ev = new Event<SettingsSavedEvent>(Event<SettingsSavedEvent>.Types.SystemBoot, eventData);
                        var handlers = SettingsSaved.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("System Event: Settings Saved: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }
                    }

                    public static void TriggerThemeSaved(ThemeSavedEvent eventData)
                    {
                        var ev = new Event<ThemeSavedEvent>(Event<ThemeSavedEvent>.Types.SystemBoot, eventData);
                        var handlers = ThemeSaved.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("System Event: Theme Saved: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }
                    }

                    public static void TriggerWebRequest(WebRequestEvent eventData)
                    {
                        Task.Run(delegate {
                            var ev = new Event<WebRequestEvent>(Event<WebRequestEvent>.Types.SystemBoot, eventData);
                            var handlers = WebRequest.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("System Event: Web Request: " + handler.Key, (session) => {
                                    handler.Value(session, ev);
                                });
                            }
                        });
                    }

                    public static void TriggerNotFound(NotfoundEvent eventData)
                    {
                        var ev = new Event<NotfoundEvent>(Event<NotfoundEvent>.Types.SystemBoot, eventData);
                        var handlers = Notfound.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("System Event: Not Found: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }
                    }

                    public static void TriggerSentSMS(SentSMSEvent eventData)
                    {
                        var ev = new Event<SentSMSEvent>(Event<SentSMSEvent>.Types.SystemBoot, eventData);
                        var handlers = SentSMS.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("System Event: Sent SMS: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }
                    }

                    public static void TriggerSentEmail(SentEmailEvent eventData)
                    {
                        var ev = new Event<SentEmailEvent>(Event<SentEmailEvent>.Types.SystemBoot, eventData);
                        var handlers = SentEmail.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("System Event: Sent Email: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }
                    }

                    public class Event<T>
                    {
                        public Event(Types type, T context)
                        {
                            Type = type;
                            Context = context;
                            Time = DateTime.Now;
                        }
                        public Types Type { get; set; }
                        public DateTime Time { get; set; }

                        public T Context { get; set; }

                        public enum Types
                        {
                            SystemBoot,
                            SettingsSaved,
                            ThemeChanged,
                            WebRequest,
                            NotFound,
                            SentEmail,
                            SentSMS
                        }
                    }

                    public class SystemBootEvent
                    {

                    }

                    public class SettingsSavedEvent
                    {

                    }

                    public class ThemeSavedEvent
                    {

                    }

                    public class WebRequestEvent
                    {
                        public WebRequestEvent(string url, Sources source, string userid, string ip) { Url = url; Source = source; UserId = userid; Ip = Ip; }
                        public string Url { get; set; }

                        public string UserId { get; set; }
                        public string Ip { get; set; }
                        public Sources Source { get; set; }
                        public enum Sources
                        {
                            Api,
                            Web
                        }
                    }

                    public class NotfoundEvent
                    {
                        public string Url { get; set; }
                    }

                    public class SentEmailEvent
                    {
                        public List<string> To { get; set; }
                        public string Message { get; set; }
                    }

                    public class SentSMSEvent
                    {
                        public List<string> To { get; set; }
                        public string Message { get; set; }
                    }

                    public static ConcurrentDictionary<string, Action<ISessionService, Event<SystemBootEvent>>> SystemBoot = new ConcurrentDictionary<string, Action<ISessionService, Event<SystemBootEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<SettingsSavedEvent>>> SettingsSaved = new ConcurrentDictionary<string, Action<ISessionService, Event<SettingsSavedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<ThemeSavedEvent>>> ThemeSaved = new ConcurrentDictionary<string, Action<ISessionService, Event<ThemeSavedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<WebRequestEvent>>> WebRequest = new ConcurrentDictionary<string, Action<ISessionService, Event<WebRequestEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<NotfoundEvent>>> Notfound = new ConcurrentDictionary<string, Action<ISessionService, Event<NotfoundEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<SentEmailEvent>>> SentEmail = new ConcurrentDictionary<string, Action<ISessionService, Event<SentEmailEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<SentSMSEvent>>> SentSMS = new ConcurrentDictionary<string, Action<ISessionService, Event<SentSMSEvent>>>();
                }
            }

            public class User
            {
                public static void RegisterUserCreatedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.UserCreatedEvent>> handler)
                {
                    Handlers.UserCreated.TryAdd(name, handler);
                }
                public static void RegisterUserUpdatedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.UserUpdatedEvent>> handler)
                {
                    Handlers.UserUpdated.TryAdd(name, handler);
                }
                public static void RegisterUserDeletedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.UserDeletedEvent>> handler)
                {
                    Handlers.UserDeleted.TryAdd(name, handler);
                }
                public static void RegisterLoginFailedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.LoginFailedEvent>> handler)
                {
                    Handlers.LoginFailed.TryAdd(name, handler);
                }
                public static void RegisterLoginSuccessHandler(string name, Action<ISessionService, Handlers.Event<Handlers.LoginSuccessEvent>> handler)
                {
                    Handlers.LoginSuccess.TryAdd(name, handler);
                }
                public static void RegisterUnauthorisedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.UnauthorisedEvent>> handler)
                {
                    Handlers.Unauthorised.TryAdd(name, handler);
                }
                public static void RegisterLogoutHandler(string name, Action<ISessionService, Handlers.Event<Handlers.LogoutEvent>> handler)
                {
                    Handlers.Logout.TryAdd(name, handler);
                }
                public class Handlers
                {
                    public static void TriggerUserCreated(UserCreatedEvent eventData)
                    {

                        var ev = new Event<UserCreatedEvent>(Event<UserCreatedEvent>.Types.UserCreated, eventData);
                        var handlers = UserCreated.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("User Event: User Created: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }

                    }

                    public static void TriggerUserUpdated(UserUpdatedEvent eventData)
                    {

                        var ev = new Event<UserUpdatedEvent>(Event<UserUpdatedEvent>.Types.UserUpdated, eventData);
                        var handlers = UserUpdated.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("User Event: User Updated: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }

                    }

                    public static void TriggerUserDeleted(UserDeletedEvent eventData)
                    {

                        var ev = new Event<UserDeletedEvent>(Event<UserDeletedEvent>.Types.UserDeleted, eventData);
                        var handlers = UserDeleted.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("User Event: User Deleted: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }

                    }

                    public static void TriggerLoginFailed(LoginFailedEvent eventData)
                    {

                        var ev = new Event<LoginFailedEvent>(Event<LoginFailedEvent>.Types.LoginFailed, eventData);
                        var handlers = LoginFailed.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("User Event: Login Failed: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }

                    }

                    public static void TriggerLoginSuccess(LoginSuccessEvent eventData)
                    {

                        var ev = new Event<LoginSuccessEvent>(Event<LoginSuccessEvent>.Types.LoginSuccess, eventData);
                        var handlers = LoginSuccess.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("User Event: Login Success: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }

                    }

                    public static void TriggerUnauthorised(UnauthorisedEvent eventData)
                    {

                        var ev = new Event<UnauthorisedEvent>(Event<UnauthorisedEvent>.Types.Unauthorised, eventData);
                        var handlers = Unauthorised.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("User Event: Unauthorised: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }

                    }


                    public static void TriggerLogout(LogoutEvent eventData)
                    {

                        var ev = new Event<LogoutEvent>(Event<LogoutEvent>.Types.Logout, eventData);
                        var handlers = Logout.ToList();
                        foreach (var handler in handlers)
                        {
                            CoreService.FireAndForget("User Event: Logout: " + handler.Key, (session) => {
                                handler.Value(session, ev);
                            });
                        }

                    }


                    public class Event<T>
                    {
                        public Event(Types type, T context)
                        {
                            Type = type;
                            Time = DateTime.Now;
                            Context = context;
                        }
                        public Types Type { get; set; }
                        public DateTime Time { get; set; }
                        public T Context { get; set; }

                        public enum Types
                        {
                            UserCreated,
                            UserUpdated,
                            UserDeleted,
                            LoginFailed,
                            LoginSuccess,
                            Unauthorised,
                            Logout
                        }
                    }

                    public class BaseUserEvent
                    {
                        public string UserId { get; set; }
                        public string Email { get; set; }
                        public string DisplayName { get; set; }
                        public string TenantId { get; set; }
                    }
                    public class UserCreatedEvent : BaseUserEvent
                    {
                        public UserCreatedEvent(Types type, DBUser user) { Type = type; DisplayName = user?.DisplayName; UserId = user?.Id; Email = user?.Email; TenantId = user.Tenant?.Id.ToString(); }
                        public Types Type { get; set; }
                        public enum Types
                        {
                            Registered,
                            AdminCreated
                        }
                    }
                    public class UserUpdatedEvent : BaseUserEvent
                    {
                        public string PropertyName { get; set; }
                        public object NewValue { get; set; }
                        public UserUpdatedEvent(DBUser user, string propertyName, object newValue) { PropertyName = propertyName; NewValue = newValue; DisplayName = user?.DisplayName; UserId = user?.Id; Email = user?.Email; TenantId = user.Tenant?.Id.ToString(); }
                    }
                    public class UserDeletedEvent : BaseUserEvent
                    {
                        public UserDeletedEvent(DBUser user) { DisplayName = user?.DisplayName; UserId = user?.Id; Email = user?.Email; }
                    }
                    public class LoginFailedEvent : BaseUserEvent
                    {
                        public LoginFailedEvent(string email, string ip) { Email = email; IpAddress = ip; }
                        public string IpAddress { get; set; }
                    }
                    public class LoginSuccessEvent : BaseUserEvent
                    {
                        public LoginSuccessEvent(DBUser user) { DisplayName = user?.DisplayName; UserId = user?.Id; Email = user?.Email; }
                    }
                    public class LogoutEvent : BaseUserEvent
                    {
                        public LogoutEvent(DBUser user) { DisplayName = user?.DisplayName; UserId = user?.Id; Email = user?.Email; }
                    }
                    public class UnauthorisedEvent : BaseUserEvent
                    {
                        public UnauthorisedEvent(DBUser user) { DisplayName = user?.DisplayName; UserId = user?.Id; Email = user?.Email; }
                        public string Url { get; set; }
                    }

                    public static ConcurrentDictionary<string, Action<ISessionService, Event<UserCreatedEvent>>> UserCreated = new ConcurrentDictionary<string, Action<ISessionService, Event<UserCreatedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<UserUpdatedEvent>>> UserUpdated = new ConcurrentDictionary<string, Action<ISessionService, Event<UserUpdatedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<UserDeletedEvent>>> UserDeleted = new ConcurrentDictionary<string, Action<ISessionService, Event<UserDeletedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<LoginFailedEvent>>> LoginFailed = new ConcurrentDictionary<string, Action<ISessionService, Event<LoginFailedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<LoginSuccessEvent>>> LoginSuccess = new ConcurrentDictionary<string, Action<ISessionService, Event<LoginSuccessEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<UnauthorisedEvent>>> Unauthorised = new ConcurrentDictionary<string, Action<ISessionService, Event<UnauthorisedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<LogoutEvent>>> Logout = new ConcurrentDictionary<string, Action<ISessionService, Event<LogoutEvent>>>();
                }
            }

            public class Entity
            {
                public static void RegisterEntityCreatedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.EntityCreatedEvent>> handler)
                {
                    Handlers.EntityCreated.TryAdd(name, handler);
                }
                public static void RegisterEntityUpdatedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.EntityUpdatedEvent>> handler)
                {
                    Handlers.EntityUpdated.TryAdd(name, handler);
                }
                public static void RegisterViewedDetailsHandler(string name, Action<ISessionService, Handlers.Event<Handlers.ViewedDetailsEvent>> handler)
                {
                    Handlers.ViewedDetails.TryAdd(name, handler);
                }
                public static void RegisterViewedTableHandler(string name, Action<ISessionService, Handlers.Event<Handlers.ViewedListingEvent>> handler)
                {
                    Handlers.ViewedListing.TryAdd(name, handler);
                }
                public static void RegisterViewedDashboardHandler(string name, Action<ISessionService, Handlers.Event<Handlers.ViewedDashboardEvent>> handler)
                {
                    Handlers.ViewedDashboard.TryAdd(name, handler);
                }
                public static void RegisterEntityDeletedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.EntityDeletedEvent>> handler)
                {
                    Handlers.EntityDeleted.TryAdd(name, handler);
                }
                public static void RegisterMetaDataUpdatedHandler(string name, Action<ISessionService, Handlers.Event<Handlers.MetaDataUpdatedEvent>> handler)
                {
                    Handlers.MetaDataUpdated.TryAdd(name, handler);
                }


                public class Handlers
                {
                    public static void TriggerEntityCreated(EntityCreatedEvent eventData)
                    {
                        Task.Run(delegate
                        {
                            var ev = new Event<EntityCreatedEvent>(Event<EntityCreatedEvent>.Types.EntityCreated, eventData);
                            var handlers = EntityCreated.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("Entity Event: Entity Created: " + handler.Key, (session) =>
                                {
                                    handler.Value(session, ev);
                                });
                            }
                        });
                    }

                    public static void TriggerViewedDetails(ViewedDetailsEvent eventData)
                    {
                        Task.Run(delegate
                        {
                            var ev = new Event<ViewedDetailsEvent>(Event<ViewedDetailsEvent>.Types.ViewedDetails, eventData);
                            var handlers = ViewedDetails.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("Entity Event: Viewed Details: " + handler.Key, (session) =>
                                {
                                    handler.Value(session, ev);
                                });
                            }
                        });
                    }

                    public static void TriggerViewedListing(ViewedListingEvent eventData)
                    {
                        Task.Run(delegate
                        {
                            var ev = new Event<ViewedListingEvent>(Event<ViewedListingEvent>.Types.ViewedListing, eventData);
                            var handlers = ViewedListing.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("Entity Event: Viewed Table: " + handler.Key, (session) =>
                                {
                                    handler.Value(session, ev);
                                });
                            }
                        });
                    }

                    public static void TriggerViewedDashboard(ViewedDashboardEvent eventData)
                    {
                        Task.Run(delegate { 
                            var ev = new Event<ViewedDashboardEvent>(Event<ViewedDashboardEvent>.Types.ViewedDashboard, eventData);
                            var handlers = ViewedDashboard.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("Entity Event: Viewed Dashboard: " + handler.Key, (session) => {
                                    handler.Value(session, ev);
                                });
                            }
                        });                        
                    }

                    public static void TriggerEntityDeleted(EntityDeletedEvent eventData)
                    {
                        Task.Run(delegate {
                            var ev = new Event<EntityDeletedEvent>(Event<EntityDeletedEvent>.Types.EntityDeleted, eventData);
                            var handlers = EntityDeleted.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("Entity Event: Entity Deleted: " + handler.Key, (session) => {
                                    handler.Value(session, ev);
                                });
                            }
                        });                        
                    }

                    public static void TriggerEntityUpdated(EntityUpdatedEvent eventData)
                    {
                        Task.Run(delegate { 
                            var ev = new Event<EntityUpdatedEvent>(Event<EntityUpdatedEvent>.Types.EntityUpdated, eventData);
                            var handlers = EntityUpdated.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("Entity Event: Entity Updated: " + handler.Key, (session) => {
                                    handler.Value(session, ev);
                                });
                            }
                        });                        
                    }

                    public static void TriggerMetaDataUpdated(MetaDataUpdatedEvent eventData)
                    {
                        Task.Run(delegate
                        {
                            var ev = new Event<MetaDataUpdatedEvent>(Event<MetaDataUpdatedEvent>.Types.EntityCreated, eventData);
                            var handlers = MetaDataUpdated.ToList();
                            foreach (var handler in handlers)
                            {
                                CoreService.FireAndForget("Entity Event: Meta Data Updated: " + handler.Key, (session) =>
                                {
                                    handler.Value(session, ev);
                                });
                            }
                        });
                    }


                    public class Event<T>
                    {
                        public Event(Types type, T context)
                        {
                            Type = type;
                            Time = DateTime.Now;
                            Context = context;
                        }
                        public Types Type { get; set; }
                        public DateTime Time { get; set; }
                        public T Context { get; set; }

                        public enum Types
                        {
                            EntityCreated,
                            ViewedDetails,
                            ViewedListing,
                            ViewedDashboard,
                            EntityDeleted,
                            EntityUpdated,
                            MetaDataUpdated
                        }
                    }
                    public class BaseEntityEvent
                    {
                        public Guid? Id { get; set; }
                        public Type EntityType { get; set; }
                        public string AsString { get; set; }
                    }
                    public class EntityCreatedEvent : BaseEntityEvent
                    {
                        public EntityCreatedEvent(BaseEntity entity) { EntityType = entity?.GetType(); Id = entity?.Id; AsString = entity?.ToString(); }
                    }
                    public class EntityUpdatedEvent : BaseEntityEvent
                    {
                        public EntityUpdatedEvent(BaseEntity entity) { EntityType = entity?.GetType(); Id = entity?.Id; AsString = entity?.ToString(); }
                    }
                    public class ViewedDetailsEvent : BaseEntityEvent
                    {
                        public ViewedDetailsEvent(Type type, Guid id) { EntityType = type; Id = id; }
                    }
                    public class ViewedListingEvent : BaseEntityEvent
                    {
                        public ViewedListingEvent(Type type) { EntityType = type; }
                    }
                    public class ViewedDashboardEvent : BaseEntityEvent
                    {
                        public ViewedDashboardEvent(Type type) { EntityType = type; }
                    }
                    public class EntityDeletedEvent : BaseEntityEvent
                    {
                        public EntityDeletedEvent(BaseEntity entity) { EntityType = entity?.GetType(); Id = entity?.Id; AsString = entity?.ToString(); }
                    }
                    public class MetaDataUpdatedEvent : BaseEntityEvent
                    {
                        public MetaDataUpdatedEvent(Type type) { EntityType = type; }
                    }

                    public static ConcurrentDictionary<string, Action<ISessionService, Event<EntityCreatedEvent>>> EntityCreated = new ConcurrentDictionary<string, Action<ISessionService, Event<EntityCreatedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<ViewedDetailsEvent>>> ViewedDetails = new ConcurrentDictionary<string, Action<ISessionService, Event<ViewedDetailsEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<ViewedListingEvent>>> ViewedListing = new ConcurrentDictionary<string, Action<ISessionService, Event<ViewedListingEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<ViewedDashboardEvent>>> ViewedDashboard = new ConcurrentDictionary<string, Action<ISessionService, Event<ViewedDashboardEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<EntityDeletedEvent>>> EntityDeleted = new ConcurrentDictionary<string, Action<ISessionService, Event<EntityDeletedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<EntityUpdatedEvent>>> EntityUpdated = new ConcurrentDictionary<string, Action<ISessionService, Event<EntityUpdatedEvent>>>();
                    public static ConcurrentDictionary<string, Action<ISessionService, Event<MetaDataUpdatedEvent>>> MetaDataUpdated = new ConcurrentDictionary<string, Action<ISessionService, Event<MetaDataUpdatedEvent>>>();
                }
            }
        }


        public class CoreService : IHostedService, IDisposable
        {
            private static ConcurrentDictionary<string, Action<ISessionService>> QueuedActions = new ConcurrentDictionary<string, Action<ISessionService>>();
            public static void FireAndForget(string name, Action<ISessionService> action)
            {
                Trace.WriteLine(name); 
                QueuedActions.TryAdd(name + "_" + Guid.NewGuid().ToString(), action);
            }
            public static CoreService Current;
            private int executionCount = 0;
            private readonly ILogger<CoreService> _logger;
            private Timer _timer;
            public static bool Enabled { get; set; }
            public IServiceProvider Services { get; }
            DateTime Started = DateTime.Now;
            public CoreService(IServiceProvider services, ILogger<CoreService> logger)
            {
                _logger = logger;
                Current = this;
                Services = services;
                Started = DateTime.Now;
            }


            private void DoWork(object context)
            {
                //Blocks running until any migrations have been applied.
                if (Started > DateTime.Now.AddSeconds(-60)) { return; }

                var tenants = new List<KeyValuePair<string,Guid>>();
                using (var scope = Services.CreateScope())
                {
                    using (var session = scope.ServiceProvider.GetRequiredService<ISessionService>())
                    {
                        try
                        {
                            CpuUsage();
                            RamUsage();
                            var t = AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault(s => s.GetName().Name == "MoltenCore.Web.UI")?.GetType("MoltenCore.Web.UI.Components.BaseComponent");
                            tenants.AddRange(session.Data.Set<Tenant>().IgnoreQueryFilters().ToList().Select(s => new KeyValuePair<string, Guid>(s.Name, s.Id)));
                        }
                        catch(Exception e)
                        {
                            return;
                        }

                    }
                }
                if (Enabled)
                {
                    DoTenantWork(tenants);
                }
            }
            static object _locker { get; set; } = new object();
            public async void DoTenantWork(List<KeyValuePair<string, Guid>> tenants)
            {
                var count = Interlocked.Increment(ref executionCount);
                var needs = CoreLogic.ScheduledTasks.NeedsRunning();
                var db = new DBUser();

                foreach (var task in needs)
                {
                    task.LastRun = DateTime.Now;
                    task.InProgress = true;
                    var started = DateTime.Now;
                    var tenantTasks = new List<Task>();
                    var fails = new List<KeyValuePair<string, Guid>>();
                    foreach (var tenant in tenants)
                    {
                        Trace.WriteLine("Running Scheduled Task: " + task.Name + " [" + tenant.Key + "]");
                        tenantTasks.Add(Task.Run(async delegate
                        {
                            using (var scope = Services.CreateScope())
                            {
                                using (var session = scope.ServiceProvider.GetRequiredService<ISessionService>())
                                {
                                    session.Data.TenantId = tenant.Value;
                                    var tenantEntity = session.Data.Set<Tenant>().IgnoreQueryFilters().First(f => f.Id == tenant.Value);
                                    try
                                    {
                                        await task.Task(session);
                                    }
                                    catch (Exception e)
                                    {
                                        Trace.WriteLine("Scheduled Task: " + task.Name + " [" + tenant.Key + "] FAILED");
                                        lock (_locker)
                                        {
                                            fails.Add(tenant);
                                        }
                                        Trace.WriteLine(e.Message);
                                    }
                                }
                            }
                        }));
                    }
                    await Task.WhenAll(tenantTasks);
                    if (fails.Any()) { task.Failed = true; }
                    task.InProgress = false;
                    var ended = DateTime.Now;
                    task.LastDuration = ended - started;
                }

                var queue = QueuedActions.ToList();
                QueuedActions.Clear();

                foreach (var action in queue)
                {
                    // _logger.LogInformation("Running Fire & Forget Task: " + action.Key);
                    Task.Run(delegate
                    {
                        using (var scope = Services.CreateScope())
                        {
                            var session = scope.ServiceProvider.GetRequiredService<ISessionService>();
                            action.Value(session);
                        }
                    });
                }

                //  _logger.LogInformation("Core Service is finished loop: {Count}", count);
            }
            public Task PerformTasks(ISessionService session)
            {
                foreach(var tenant in session.Data.Set<Tenant>().IgnoreQueryFilters().ToList())
                {
                  //  _logger.LogInformation("Core Service performing tasks [" + tenant.Name + "].");
                  //  DoWork(tenant);
                }
                return Task.CompletedTask;
            }
            
            public Task StartAsync(CancellationToken stoppingToken)
            {
                _logger.LogInformation("Core Service running.");
                _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(15));
                return Task.CompletedTask;
            }

            public Task StopAsync(CancellationToken stoppingToken)
            {
                _logger.LogInformation("Core Service is stopping.");

                _timer?.Change(Timeout.Infinite, 0);

                return Task.CompletedTask;
            }

            public void Dispose()
            {
                _timer?.Dispose();
            }
        }

        public static List<SearchResult> Search(List<Type> types, string q, ISessionService session)
        {
            if (q == null || q.Length == 0 || q.Trim().Length == 0) { return new List<SearchResult>(); }
            if (types.Count == 0) { types = BaseDB.DataTypes; }
            var searchable = TypeMeta.MetaCache.ToList().Where(w => w.Value.GlobalSearch).Select(s => s.Key).ToList();
            var allResults = new List<BaseEntity>();
            foreach (var search in searchable)
            {
                allResults.AddRange(DynamicQueries.Search(q, session.GetModels(search.Name)).Cast<BaseEntity>().ToList());
                if(false)
                {
                    var props = search.GetProperties();//.Where(w => w.IsIndexable()).ToList();
                    var set = session.GetModels(search.Name);
                    foreach (var prop in props)
                    {
                        if (prop.PropertyType == typeof(string))
                        {
                            var query = prop.Name + ".Contains(@0, \"InvariantCultureIgnoreCase\")";
                            var results = set.Where(query, q).Take(100).ToList();
                            allResults.AddRange(results);
                        }
                    }
                }
            }

            var ret = new List<SearchResult>();
            foreach (var result in allResults.Distinct())
            {
                var logic = result.Logic(session);
                var meta = result.GetType().Meta();
                ret.Add(new SearchResult()
                {
                    Title = logic.SearchResultTitle,
                    Data = logic.SearchResultDescription,
                    Icon = meta.Icon,
                    Type = result.GetType().Name,
                    TypeName = meta.Name,
                    Url = logic.Url
                });
            }
            return ret;
        }
    }
}
