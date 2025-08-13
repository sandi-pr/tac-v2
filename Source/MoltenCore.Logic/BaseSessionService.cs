using MoltenCore.Data.SQL;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Text;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using System.IO;
using MoltenCore.Constants;
using System.Reflection;
using MoltenCore.Attributes;
using Microsoft.AspNetCore.SignalR;
using Org.BouncyCastle.Bcpg.OpenPgp;
using MoltenCore.Data;
using MoltenCore.Data.DTO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading;

namespace MoltenCore.Logic
{
    public class BaseSessionService : ISessionService
    {

        IApplicationLifetime _appLifetime;
        public IApplicationLifetime AppLifetime
        {
            get
            {
                if (_signInManager != null) { return _appLifetime; }
                if (Disposed) { return null; }
                _appLifetime = ServiceProvider.GetTypeService<IApplicationLifetime>();
                return _appLifetime;
            }
        }
        public  virtual void PopulateThread()
        {
            
        }

        public static object locker = new object();
        public static int ActiveCount { get; set; }

        bool Disposed = false;
        public void Dispose()
        {
            if (!Disposed)
            { 
                Disposed = true;
                Data?.Dispose();
                _data = null;

                UserManager?.Dispose();
                _userManager = null;

                RoleManager?.Dispose();
                _roleManager = null;

                _signInManager = null;

                RootPath = null;
                HasDisposed = true;

                lock (locker)
                {
                    ActiveCount--;
                }
            }
        }

        public bool HasDisposed { get; set; }


      //  public IWebHostEnvironment WebHosting { get; set; }
        public string RootPath { get; set; }
        public string WWWPath
        {
            get
            {
                if (RootPath != null)
                {
                    //return Path.Join(RootPath, @"\wwwroot");
                    //Update: 11-08-2025 | Use Path.Combine for better cross-platform compatibility, By Nur Cholis
                    return Path.Combine(RootPath, "wwwroot");
                }
                return null;
            }
        }
        public Dictionary<string, object> DataStoreCacheForEntities { get; set; } = new Dictionary<string, object>();
        public virtual BaseDB NewContext()
        {
            if (true)//(!HasDisposed)
            {
                var contextType = BaseDB.SystemDBContextType;
                var optionsBuilder = new DbContextOptionsBuilder<BaseDB>();
                // optionsBuilder.UseMySql(Settings.Current().ConnectionString()).EnableSensitiveDataLogging();
                var ret = Activator.CreateInstance(contextType, optionsBuilder.Options) as BaseDB;
                if (Data != null && Data.TenantId != default(Guid))
                {
                    ret.TenantId = Data.TenantId;
                }
                else
                {
                    ret.TenantId = CurrentTenant?.Id ?? default(Guid);
                }
                return ret;
            }
            return null;
        }

        public ISessionService NewSession()
        {
            try
            {
                var context = NewContext();
                DBUser user = null;
                if (CurrentUser != null) { user = context.Users.Include(s => s.Tenant).Single(s => s.Id == CurrentUser.Id); }

               // var _store = new UserStore<DBUser>(context);
               // var userMan = new UserManager<DBUser>(_store, null, UserManager?.PasswordHasher, UserManager?.UserValidators, UserManager?.PasswordValidators, UserManager?.KeyNormalizer, UserManager?.ErrorDescriber, null, null);

               // var _roleStore = new RoleStore<IdentityRole>(context);
               // var roles = new RoleManager<IdentityRole>(_roleStore, RoleManager?.RoleValidators, RoleManager?.KeyNormalizer, RoleManager?.ErrorDescriber, null);

                var ret = new BaseSessionService(ServiceProvider, RootPath) { _data = context, _user = user, _userManager = null, _roleManager = null };
               // var signin = new SignInManager<DBUser>(userMan, con)
                return ret;
            }
            catch(Exception e)
            {
                return null;
            }
        }

        public string WebUploadPath
        {
            get
            {
                if (RootPath != null)
                {
                    //return Path.Join(WWWPath, @"\public");
                    //Update: 11-08-2025 | Use Path.Combine for better cross-platform compatibility, By Nur Cholis
                    return Path.Combine(WWWPath, "public");
                }
                return null;
            }
        }

        public string PrivateUploadPath
        {
            get
            {
                if (RootPath != null)
                {
                    //return Path.Join(RootPath, @"\private");
                    //Update: 11-08-2025 | Use Path.Combine for better cross-platform compatibility, By Nur Cholis
                    return Path.Combine(RootPath, "private");
                }
                return null;
            }
        }

        public string ConvertToWebPath(string filePath)
        {
            // Update: 11-08-2025 | Normalisasi full path & gunakan Path APIs agar portable (Windows/Linux), By Nur Cholis
            if (string.IsNullOrEmpty(filePath)) return null;

            var full = Path.GetFullPath(filePath);

            if (!string.IsNullOrEmpty(WWWPath))
            {
                var pubRoot = Path.GetFullPath(Path.Combine(WWWPath, "public"));
                if (full.StartsWith(pubRoot, StringComparison.OrdinalIgnoreCase))
                {
                    // Update: 11-08-2025 | Hitung relatif dari WWWPath lalu kembalikan sebagai URL, By Nur Cholis
                    var relative = Path.GetRelativePath(WWWPath, full); // ex: "public/xyz.png"
                    return "/" + relative.Replace('\\', '/');
                }
            }

            if (!string.IsNullOrEmpty(PrivateUploadPath))
            {
                var prvRoot = Path.GetFullPath(PrivateUploadPath);
                if (full.StartsWith(prvRoot, StringComparison.OrdinalIgnoreCase))
                {
                    // Update: 11-08-2025 | Mapping private => /core/file/* dengan separator URL, By Nur Cholis
                    var relative = Path.GetRelativePath(prvRoot, full);
                    return "/core/file/" + relative.Replace('\\', '/');
                }
            }

            return null;
        }

        public string ConvertToFilePath(string webPath)
        {
            // Update: 11-08-2025 | Normalisasi input URL & gunakan Path.Combine agar portable (Windows/Linux), By Nur Cholis
            if (string.IsNullOrEmpty(webPath)) return null;

            var wp = webPath.Replace('\\', '/');

            if (wp.StartsWith("/public", StringComparison.OrdinalIgnoreCase))
            {
                var rel = wp.TrimStart('/'); // "public/.."
                var combined = Path.Combine(WWWPath, rel);

                // Update: 11-08-2025 | Hardening: cegah path traversal, pastikan masih di bawah WWWPath, By Nur Cholis
                var full = Path.GetFullPath(combined);
                var wwwFull = Path.GetFullPath(WWWPath);
                if (full.StartsWith(wwwFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(full, wwwFull, StringComparison.OrdinalIgnoreCase))
                {
                    return full;
                }
                return null;
            }
            else if (wp.StartsWith("/core/file/", StringComparison.OrdinalIgnoreCase))
            {
                var rel = wp.Substring("/core/file/".Length); // ".."
                var combined = Path.Combine(PrivateUploadPath, rel);

                // Update: 11-08-2025 | Hardening: cegah path traversal untuk private files juga, By Nur Cholis
                var full = Path.GetFullPath(combined);
                var prvFull = Path.GetFullPath(PrivateUploadPath);
                if (full.StartsWith(prvFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(full, prvFull, StringComparison.OrdinalIgnoreCase))
                {
                    return full;
                }
                return null;
            }

            // Update: 11-08-2025 | Fallback: anggap relatif ke WWWPath (public root) dengan validasi, By Nur Cholis
            var fallback = Path.Combine(WWWPath, wp.TrimStart('/'));
            var fallbackFull = Path.GetFullPath(fallback);
            var wwwRoot = Path.GetFullPath(WWWPath);
            if (fallbackFull.StartsWith(wwwRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(fallbackFull, wwwRoot, StringComparison.OrdinalIgnoreCase))
            {
                return fallbackFull;
            }
            return null;
        }

        BaseDB _data;
        public BaseDB Data
        {
            get
            {
                if (_data != null) { return _data; }
                if (Disposed) { return null; }
                _data = ServiceProvider.GetDBService();
                return _data;
            }
            set
            {
                _data = value;
            }
        }
        UserManager<DBUser> _userManager;
        public UserManager<DBUser> UserManager
        {
            get
            {
                if (_userManager != null) { return _userManager; }
                if (Disposed) { return null; }
                _userManager = ServiceProvider.GetTypeService<UserManager<DBUser>>();
                return _userManager;
            }
        }
        RoleManager<IdentityRole> _roleManager;
        public RoleManager<IdentityRole> RoleManager
        {
            get
            {
                if (_roleManager != null) { return _roleManager; }
                if (Disposed) { return null; }
                _roleManager = ServiceProvider.GetTypeService<RoleManager<IdentityRole>>();
                return _roleManager;
            }
        }
        SignInManager<DBUser> _signInManager;
        public SignInManager<DBUser> SignInManager
        {
            get
            {
                if (_signInManager != null) { return _signInManager; }
                if (Disposed) { return null; }
                _signInManager = ServiceProvider.GetTypeService<SignInManager<DBUser>>();
                return _signInManager;
            }
        }
        IServiceProvider ServiceProvider;
        public BaseSessionService(IServiceProvider services, string rootPath)
        {
            RootPath = rootPath;
            ServiceProvider = services;

            lock (locker)
            {
                ActiveCount++;
            }           
        }

        public class PreSaveResults
        {
            public List<BaseEntity> Created { get; set; } = new List<BaseEntity>();
            public List<BaseEntity> Modified { get; set; } = new List<BaseEntity>();
            public List<BaseEntity> Deleted { get; set; } = new List<BaseEntity>();

            public List<DBUser> CreatedUsers { get; set; } = new List<DBUser>();
            public List<DBUser> ModifiedUsers { get; set; } = new List<DBUser>();
            public List<DBUser> DeletedUsers { get; set; } = new List<DBUser>();
        }

        public PreSaveResults PreSave()
        {
            var mstart = DateTime.Now;
            var session = this;
            var modified = Data.ChangeTracker.Entries().Where(w => w.State == EntityState.Modified).ToList();
            var added = Data.ChangeTracker.Entries().Where(w => w.State == EntityState.Added).ToList();
            var deleted = Data.ChangeTracker.Entries().Where(w => w.State == EntityState.Deleted).ToList();
            var createdModels = new List<BaseEntity>();
            var modifiedModels = new List<BaseEntity>();
            var deletedModels = new List<BaseEntity>();

            var createdUsers = new List<DBUser>();
            var editedUsers = new List<DBUser>();
            var deletedUsers = new List<DBUser>();


            var addbench = new List<TimeSpan>();
            var edbench = new List<TimeSpan>();
            var delbench = new List<TimeSpan>();

            var contextTenant = Data.GetCurrentTenant();

            foreach (var item in Data.ChangeTracker.Entries().Where(w => w.State == EntityState.Modified || w.State == EntityState.Added || w.State == EntityState.Deleted).ToList())
            {
                if (item.Entity.GetType().GetCustomAttribute(typeof(OwnedAttribute)) != null) { continue; }
                var model = item.Entity;
                if (item.Entity is BaseEntity)
                {
                    try
                    {
                    (item.Entity as BaseEntity).PopulateMetaDescription();                    

                    }
                    catch
                    {
                        
                    }
                }
                if (item.State == EntityState.Modified)
                {
                    if(item.Entity is DBUser)
                    {
                        Task.Run(delegate {
                            var startingValues = item.OriginalValues;
                            var currentValues = item.CurrentValues;
                            var changes = new List<ChangedStateModel>();
                            foreach (var val in startingValues.Properties)
                            {
                                var record = new ChangedStateModel();
                                record.Property = val.Name;
                                record.Original = val.PropertyInfo?.GetValue(startingValues.ToObject())?.ToString() ?? "NULL";
                                record.New = val.PropertyInfo?.GetValue(currentValues.ToObject())?.ToString() ?? "NULL";
                                if (record.New != record.Original)
                                {
                                    CoreLogic.Events.User.Handlers.TriggerUserUpdated(new CoreLogic.Events.User.Handlers.UserUpdatedEvent(item.Entity as DBUser, record.Property, record.New));
                                }

                            }

                            session.AddAuditLog(session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.ObjectEdit, model.GetType(), new Guid(model.GetType().GetProperty("Id").GetGetMethod().Invoke(model, null).ToString()));
                        });
                        editedUsers.Add(item.Entity as DBUser);
                    }
                    var start = DateTime.Now;
                    if (model.GetType().Meta().AuditTrail)
                    {
                        var tenant = contextTenant;
                        if (model is BaseEntity) {
                            if ((model as BaseEntity).Tenant != null) { tenant = (model as BaseEntity).Tenant; }
                        }

                        Task.Run(delegate {                         
                            var startingValues = item.OriginalValues;
                            var currentValues = item.CurrentValues;
                            var changes = new List<ChangedStateModel>();
                            int i  = 0;
                            foreach (var val in startingValues.Properties.Where(w => w.Name != "LastUpdated"))
                            {
                                var record = new ChangedStateModel();
                                record.Property = val.Name;
                                record.Original = item.Property(val.Name).OriginalValue?.ToString() ?? "NULL";
                                record.New = item.Property(val.Name).CurrentValue?.ToString() ?? "NULL";

                                try
                                {
                                    if(record.Original != record.New && val.Name != "Ref" && val.Name.EndsWith("Ref"))
                                    {
                                        record.Property = val.Name.Substring(0,val.Name.Length -3);

                                        int? origi = (int?)item.Property(val.Name).OriginalValue;
                                        var now = item.Navigation(record.Property).CurrentValue;
                                        record.New = now?.ToString();

                                        if (origi != null && origi != 0)
                                        {
                                            if(now != null)
                                            {
                                                var t = now.GetType();
                                                var db = new BaseDB();
                                                var gg = GetModels(t.Name, false, db).IgnoreQueryFilters().FirstOrDefault(f => f.Ref == origi.Value);
                                                record.Original = gg?.ToString() ?? "NULL";
                                            }
                                        }
                                        else
                                        {
                                            record.Original = "NULL";
                                        }
                                    }
                                }
                                catch { }


                                if (record.New != record.Original)
                                {
                                    changes.Add(record);
                                    session.AddAuditLog(session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.PropertyEdit, model.GetType(), new Guid(model.GetType().GetProperty("Id").GetGetMethod().Invoke(model, null).ToString()), record.Original, record.New, record.Property);
                                }
                                i++;

                            }
                            if (i > 0)
                            { 
                                session.AddAuditLog(session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.ObjectEdit, model.GetType(), new Guid(model.GetType().GetProperty("Id").GetGetMethod().Invoke(model, null).ToString()));
                            }

                        });                       
                    }

                    if (model is BaseEntity)
                    {
                        modifiedModels.Add(model as BaseEntity);

                        if ((model as BaseEntity).Meta == null) { (model as BaseEntity).Meta = new BaseEntityMeta(); }
                        (model as BaseEntity).Meta.Version++;
                        (model as BaseEntity).Meta.LastedEditor = session.CurrentUser;
                        (model as BaseEntity).LastUpdated = DateTime.Now;
                        (model as BaseEntity).Logic(session).OnSave();
                    }
                    var end = DateTime.Now;
                    edbench.Add(end - start);
                }
                if (item.State == EntityState.Added)
                {
                    var start = DateTime.Now;
                    if (model.GetType().Meta().AuditTrail)
                    {
                        var tenant = contextTenant;
                        if (model is BaseEntity)
                        {                            
                            if ((model as BaseEntity).Tenant != null) { tenant = (model as BaseEntity).Tenant; }
                        }
                        session.AddAuditLog(session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.Created, model.GetType(), new Guid(model.GetType().GetProperty("Id").GetGetMethod().Invoke(model, null).ToString()));                       
                    }
                    if (item.Entity is DBUser)
                    {
                        var logic = (item.Entity as DBUser).Logic();
                        logic.BeforeCreate(this, (item.Entity as DBUser));
                        createdUsers.Add(model as DBUser);
                    }
                    if (model is BaseEntity)
                    {
                        if (CurrentUser != null)
                        {
                            Data.Entry(CurrentUser).Navigation(nameof(CurrentUser.Org)).Load();
                        }
                        if (CurrentUser != null && CurrentUser.Org != null)
                        {
                            var orgProps = model.GetType().GetProperties().Where(w => w.PropertyType.IsAssignableFrom(typeof(Organisation))).ToList();
                            if (orgProps.Any())
                            {
                                var prop = orgProps.First();
                                var hasPermission = prop.HasWritePermission(this);
                                if (!hasPermission)
                                {
                                    prop.SetValue(model, CurrentUser.Org);
                                }
                            }
                        }
                        if((model as BaseEntity).Creator == null)
                        {
                            (model as BaseEntity).Creator = session.CurrentUser;
                        }
                        (model as BaseEntity).Created = DateTime.Now;
                        (model as BaseEntity).Logic(session).BeforeCreate();
                        if((model as BaseEntity).Tenant == null)
                        {
                            (model as BaseEntity).Tenant = contextTenant;
                        }
                        createdModels.Add(model as BaseEntity);
                    }
                    var end = DateTime.Now;
                    addbench.Add(end - start);
                }
                if (item.State == EntityState.Deleted)
                {
                    var start = DateTime.Now;
                    if(model.GetType().Meta().AuditTrail)
                    {
                        session.AddAuditLog(session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.Deleted, model.GetType(), new Guid(model.GetType().GetProperty("Id").GetGetMethod().Invoke(model, null).ToString()));
                        var tenant = contextTenant;
                        if (model is BaseEntity)
                        {
                            if ((model as BaseEntity).Tenant != null) { tenant = (model as BaseEntity).Tenant; }
                        }
                        /*
                        var deleteLog = new AuditLog()
                        {
                            Type = Constants.AuditLogTypes.Deleted,
                            ModelId = new Guid(model.GetType().GetProperty("Id").GetGetMethod().Invoke(model, null).ToString()),
                            ModelType = model.GetType().Name,
                            Creator = session.CurrentUser,
                            Owner = session.CurrentUser,
                            Tenant = tenant
                        };
                        deleteLog.Meta = new BaseEntityMeta()
                        {
                            LastedEditor = session.CurrentUser
                        };
                        Data.AuditLog.Add(deleteLog);*/
                    }
                    if (model is BaseEntity)
                    {
                        (model as BaseEntity).Logic(session).OnDelete();
                        (model as BaseEntity).GetBaseEntityLogic().LoadNavigationProperties(this, model as BaseEntity);
                        deletedModels.Add(model as BaseEntity);
                    }
                    if (model is DBUser)
                    {
                        (model as DBUser).Logic().OnDelete(this, model as DBUser);
                        deletedUsers.Add(model as DBUser);
                    }
                    var end = DateTime.Now;
                    delbench.Add(end - start);
                }
            }

            var avgAdd = "";
            var avgDel = "";
            var avgEd = "";

            if (addbench.Any()) { avgAdd = addbench.Average(s => (int)s.TotalMilliseconds).ToString(); }
            if (edbench.Any()) { avgEd = edbench.Average(s => (int)s.TotalMilliseconds).ToString(); }
            if (delbench.Any()) { avgDel = delbench.Average(s => (int)s.TotalMilliseconds).ToString(); }
            var mend = DateTime.Now;
            Trace.WriteLine("PreSave: [" + (mend -mstart).TotalMilliseconds + "] avg = (Add[" + createdModels.Count +"] : " + avgAdd + "ms /  Modify[" + modifiedModels.Count + "] : " + avgEd + "ms /  Delete[" + deletedModels.Count + "] : " + avgDel + "ms)");
            return new PreSaveResults() {  
                Created = createdModels, 
                Modified = modifiedModels, 
                Deleted = deletedModels,
                CreatedUsers = createdUsers,
                DeletedUsers = deletedUsers,
                ModifiedUsers = editedUsers
            };
        }

        public void PostSave(PreSaveResults saved)
        {
            foreach (var model in saved.Created)
            {
                if ((model is BaseEntity))
                {
                    (model as BaseEntity).Logic(this).AfterCreate();
                    var navlinks = model.Logic(this).GetNavigationModels();
                    foreach (var nav in navlinks)
                    {
                        var val = nav.GetValue(model);
                        if (val != null)
                        {
                            (val as BaseEntity).Logic(this).OnAfterChildCreated(model);
                        }
                    }
                }
            }
            foreach (var model in saved.CreatedUsers)
            {
                if ((model is DBUser))
                {
                    Trace.WriteLine("DEBUG NEW: CREATED USER: " + model.Id);
                    var logic = (model as DBUser).Logic();
                    logic.AfterCreate(this, (model as DBUser));
                }
            }
            foreach (var model in saved.Modified)
            {
                var navlinks = model.Logic(this).GetNavigationModels();
                foreach (var nav in navlinks)
                {
                    var val = nav.GetValue(model);
                    if (val != null)
                    {
                        (val as BaseEntity).Logic(this).OnAfterChildUpdated(model);
                    }
                }
            }
            foreach (var model in saved.Deleted)
            {
                Trace.WriteLine($"Saved Deleted: {model.Id}");
                model.GetBaseEntityLogic().AfterDelete(this, model);

                var navlinks = model.Logic(this).GetNavigationModels();
                foreach (var nav in navlinks)
                {
                    var val = nav.GetValue(model);
                    if (val != null)
                    {
                        Trace.WriteLine($"Entry to Logic On AfterChildDeleted: {model}");
                        (val as BaseEntity).Logic(this).OnAfterChildDeleted(model);
                    }
                }
            }
            foreach (var model in saved.DeletedUsers)
            {
                Trace.WriteLine($"Saved Deleted Users: {model.Id}");
                if ((model is DBUser))
                {
                    var logic = (model as DBUser).Logic();
                    logic.OnDelete(this, (model as DBUser));
                }
            }

            saved.Modified.Clear();
            saved.Deleted.Clear();
            saved.Created.Clear();
            saved.DeletedUsers.Clear();
        }
        public void AddAuditLog(DBUser user, Guid tenant, AuditLogTypes logType, Type type, Guid id, string original = null, string nuw = null, string property = null)
        {
            Task.Run(delegate { 
                using(var ctx = BaseDB.Create())
                {
                    ctx.TenantId = tenant;
                    if(user != null)
                    {
                        ctx.TenantId = user.Tenant?.Id ?? tenant;
                        user = ctx.SafeUsers.Single(s => s.Id == user.Id);
                    }

                    var log = new AuditLog()
                    {
                        Creator = user,
                        Created = DateTime.Now,
                        Type = logType,
                        ModelType = type?.Name,
                        ModelId = id,
                        LastUpdated = DateTime.Now,
                        Tenant = ctx.GetCurrentTenant(),
                        OldValue = original != null ? new String (original?.Take(399).ToArray() ) : null,
                        NewValue = nuw != null ? new String(nuw?.Take(399).ToArray()) : null, 
                        Property = property
                    };
                    log.Meta.LastedEditor = user;
                    log.AssignedTo = user;
                    ctx.Add(log);
                    ctx.PushChanges();
                }            
            });            
        }
        public async Task SaveChangesAsync(bool final = false)
        {
            var start = DateTime.Now;
            var created = PreSave();
            await Data.SaveChangesAsync();
            PostSave(created);
            var end = DateTime.Now;
            Trace.WriteLine("Session Saved: " + (end - start).Milliseconds + "ms (Added : " + created.Created.Count + " /  Modified : " + created.Modified.Count + "  /  Deleted : " + created.Deleted.Count + ")");
            if (!final)
            {
                SaveChanges(true);
            }
        }

        int saveRetry = 0;
        public void SaveChanges(bool final = false)
        {
            try
            {
                var start = DateTime.Now;
                var created = PreSave();
                Data.PushChanges();
                PostSave(created);
                var end = DateTime.Now;
                Trace.WriteLine("Session Saved: " + (end - start).Milliseconds + "ms (Added : " + created.Created.Count + " /  Modified : " + created.Modified.Count + "  /  Deleted : " + created.Deleted.Count + ")");
                if (!final)
                {
                    SaveChanges(true);
                }
            }
            catch (Exception e)
            {
                Trace.WriteLine($"Error: {e.Message}");
                if (e.InnerException != null)
                {
                    Trace.WriteLine($"Inner Exception: {e.InnerException.Message}");
                }

                Thread.Sleep(1000);
                if (saveRetry < 3)
                {
                    saveRetry++;
                    SaveChanges(final);
                }
                else
                {
                    saveRetry = 0;
                    throw;
                }
            }

        }

        private class ChangedStateModel
        {
            public string Property { get; set; }
            public string Original { get; set; }
            public string New { get; set; }
        }

        public bool IsAuthenticated
        {
            get { return CurrentUser != null; }
        }

        private DBUser _user;
        public virtual DBUser CurrentUser
        {
            get { 
                return _user; 
            }
        }

        public Tenant CurrentTenant
        {
            get
            {
                if(Data != null && CurrentUser == null)
                {
                    if(Data.TenantId != default(Guid))
                    {
                        return Data.Set < Tenant>().IgnoreQueryFilters().FirstOrDefault(f => f.Id == Data.TenantId);
                    }
                }
                try
                {
                    return CurrentUser?.Tenant;
                }
                catch { return null; }
            }
        }

        public T GetTenantSetting<T>() where T : IDataStoreEntity
        {
            if (CurrentTenant == null) { return default(T); }
            var tLogic = new TenantLogic();
            return tLogic.GetTenantSetting<T>(this, CurrentTenant);
        }

        public object GetTenantSetting(Type type)
        {
            var tLogic = new TenantLogic();
            return tLogic.GetTenantSetting(this, CurrentTenant,type);
        }

        public void SetTenantSetting(object model)
        {
            if (CurrentTenant == null) { return; }
            var tLogic = new TenantLogic();
            tLogic.SetTenantSetting(this, CurrentTenant,model);
        }

        public DBUser GetUserFromId(string id)
        {
            if (IsSuperAdmin) { return Data.Users.IgnoreQueryFilters().SingleOrDefault(s => s.Id == id); }
            return Data.SafeUsers.SingleOrDefault(s => s.Id == id);
        }

        public UserFeed GetUserFeed(DBUser user)
        {
            var match = Data.Set < UserFeed>().SingleOrDefault(s => s.AssignedTo.Id == user.Id);
            if(match == null)
            {
                match = new UserFeed();
                match.AssignedTo = user;
                Data.Add(match);
                SaveChanges();
            }
            return match;
        }
        public BaseEntity GetModel(string type, Guid id, bool includeParents = false)
        {
            var t = BaseDB.GetDBTypeFromName(type);
            return t.GetBaseEntityLogic().GetModel(this.Data, this,id, includeParents);
        }

        public BaseEntity GetModel(string type, string id, bool includeParents = false)
        {
            return GetModel(type, new Guid(id), includeParents);
        }

        public IQueryable<BaseEntity> SearchModels(string type, string search, string searchProperty = null, bool includeParents = false, BaseDB db = null)
        {
            var t = BaseDB.GetDBTypeFromName(type);
            if (db == null) { db = this.Data; }
            if (search == null || search == "")
            {
                return t.GetBaseEntityLogic().GetModels(db, this, includeParents);
            }
            else
            {
                var fields = (searchProperty == null && searchProperty != "") ? null : new string[] { searchProperty };
                return DynamicQueries.Search(search, t.GetBaseEntityLogic().GetModels(db, this, includeParents), fields, t).Cast<BaseEntity>();
            }

        }

        public IQueryable<BaseEntity> GetModels(string type, bool includeParents = false, BaseDB db = null)
        {
            var t = BaseDB.GetDBTypeFromName(type);
            if (db == null) { db = this.Data; }
            return t.GetBaseEntityLogic().GetModels(db, this, includeParents);
        }

        public DBUser GetUserFromEmail(string email)
        {
            return Data.SafeUsers.SingleOrDefault(s => s.Email == email);
        }

        public async Task<bool> AddUserToRole(string role, DBUser user)
        {
            if (!(RoleExists(role))) { return true; }
            var r = await UserManager.AddToRoleAsync(user, role);
            if(r.Succeeded)
            {
                RoleLogic.UserAddedToRole(user, role);
                return true;
            }
            if(r.Errors != null && r.Errors.Any() && r.Errors.First().Code == "UserAlreadyInRole")
            {
                RoleLogic.UserAddedToRole(user, role);
            }
            return false;
        }


        public async Task<bool> RemoveUserFromRole(string role, DBUser user)
        {
            if (!(RoleExists(role))) { return true; }
            var r = await UserManager.RemoveFromRoleAsync(user, role);
            if (r.Succeeded)
            {
                RoleLogic.UserRemovedFromRole(user, role);
                return true;
            }
            if (r.Errors != null && r.Errors.Any() && r.Errors.First().Code == "UserAlreadyInRole")
            {
                RoleLogic.UserAddedToRole(user, role);
            }
            return false;
        }


        public async Task AddGroupToRole(string role, UserGroup group)
        {
            try
            {
                if (!(RoleExists(role))) { return; }
                var roles = GroupRoles(group);
                roles.Add(role);
                roles = roles.Distinct().ToList();
                group.Roles = String.Join(",",roles);
                Data.PushChanges();
                RoleLogic.AddedGroupRole(group, role);
            }
            catch (Exception e)
            {
            }
        }

        public async Task RemoveGroupFromRole(string role, UserGroup group)
        {
            if (!(RoleExists(role))) { return; }
            var roles = GroupRoles(group);
            if(roles.Contains(role))
            {
                roles.Remove(role);
                group.Roles = String.Join(",",roles);
                Data.PushChanges();
                RoleLogic.RemovedGroupRole(group, role);
            }
        }

        public async Task<bool> AddUserToRole(string role)
        {
            if (!(RoleExists(role))) { return true; }
            var r = UserManager.AddToRoleAsync(CurrentUser, role).Result;
            if(r.Succeeded)
            {
                RoleLogic.UserAddedToRole(CurrentUser, role);
                return true;
            }
            return false;
        }

        public async Task<bool> RemoveUserFromRole(string role)
        {
            if (!(RoleExists(role))) { return true; }
            var removed = await UserManager.RemoveFromRoleAsync(CurrentUser, role);
            if(removed.Succeeded)
            {
                RoleLogic.UserRemovedFromRole(CurrentUser, role);
                return true;
            }
            return false;
        }


        public bool IsInRole(string role, DBUser user)
        {
            return RoleLogic.IsInRole(user, role);
        }


        List<string> ExistingRoles = null;
        public bool RoleExists(string role)
        {
            if(ExistingRoles == null)
            {
                ExistingRoles = RoleManager.Roles.Select(s => s.Name).ToList();
            }
            return ExistingRoles.Contains(role);
        }

        public List<string> RolesAsync()
        {
            return RoleLogic.UserRoles(CurrentUser);
        }


        public List<string> Roles(DBUser user)
        {
            return RoleLogic.UserRoles(user);
        }

        public List<string> Roles()
        {
            return RoleLogic.UserRoles(CurrentUser);
        }

        public async Task<List<UserGroup>> Groups(DBUser user)
        {
            var perms =  (await UserManager.GetRolesAsync(user)).ToList();
            var grps = perms.Where(w => w.StartsWith("GROUP_")).ToList();
            var ret = Data.Set < UserGroup>().Where(w => grps.Contains(w.RoleKey)).ToList();
            return ret;
        }

        public async Task AddToGroup(UserGroup group, DBUser user)
        {
            var roles = Roles(user);
            if(!roles.Contains(group.RoleKey))
            {
                var result = await AddUserToRole(group.RoleKey, user);
                if(result)
                {
                    RoleLogic.AddUserToGroup(user, group);
                }
            }
        }
        public async Task RemoveFromGroup(UserGroup group, DBUser user)
        {
            var roles = Roles(user);
            if (roles.Contains(group.RoleKey))
            {
                var result = await RemoveUserFromRole(group.RoleKey);
                if (result)
                {
                    RoleLogic.RemoveUserFromGroup(user, group, this);
                }
            }
        }

        public List<DBUser> UsersInRole(string role)
        {
            return RoleLogic.UsersInRole(role, this);
        }

        public List<DBUser> UsersInGroup(UserGroup group)
        {
            return  UsersInRole(group.RoleKey);
        }


        public  List<string> GroupRoles(UserGroup group)
        {
            return (group.Roles??"").Split(new string[] { ","}, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        public bool IsAdmin
        {
            get
            {
                return Roles().Contains(PermissionNames.SuperAdmin) || Roles().Contains(PermissionNames.Admin) || Roles().Contains(PermissionNames.MoltenMouse);
            }
        }

        public bool IsTenantAdmin
        {
            get
            {
                return Roles().Contains(PermissionNames.TenantAdmin);
            }
        }

        public bool IsSuperAdmin
        {
            get
            {
                return Roles().Contains(PermissionNames.SuperAdmin);
            }
        }

        public bool IsMoltenMouse
        {
            get
            {
                return Roles().Contains(PermissionNames.MoltenMouse);
            }
        }

        public string CurrentUsername
        {
            get { return null; }
        }

        public DBPermissionLogic DataPermissions => new DBPermissionLogic(this);

        public bool IsInRole(string role)
        {
            try
            {
                return IsInRole(role, CurrentUser);

            }
            catch(Exception e)
            {
                return false;
            }
        }

        public bool IsInAnyRoles(string roles)
        {
            return RoleLogic.IsInRoles(CurrentUser,roles);
        }

        public bool IsInAnyRoles(IEnumerable<string> roles)
        {
            return RoleLogic.IsInRoles(CurrentUser, roles.ToList());
        }

        public ChatLogic ChatLogic()
        {
            return new ChatLogic(CurrentUser, this);
        }

        public IHubContext<T> GetHub<T>() where T : Hub
        {
            return ServiceProvider.GetService(typeof(IHubContext<T>)) as IHubContext<T>;
        }

        public virtual void SetSessionUser(DBUser user)
        {
            _user = user;
        }

        public virtual async Task SyncClaims(DBUser user)
        {
           
        }
    }
}
