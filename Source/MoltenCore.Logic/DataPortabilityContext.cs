using Microsoft.EntityFrameworkCore;
using MoltenCore.Data;
using MoltenCore.Data.DTO.DataPortability;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Data.SQL.Entities.System;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using MoltenCore.Constants;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;
using MoltenCore.Attributes;

namespace MoltenCore.Logic
{
    public class DataPortabilityContext
    {
        public string Status { get; set; }
        string WWWRoot { get; set; }
        string BackupPath => WWWRoot + "//backups//";
        public bool Busy { get; set; }

        public enum BackupType
        {
            Manual,
            Automated
        }

        public DataPortabilityContext(string wwwroot)
        {
            WWWRoot = wwwroot;
        }
        #region Restore
        int Types = 0;
        static object _locker2 = new object();
        ConcurrentDictionary<string, string> Keys = new ConcurrentDictionary<string, string>();
        public async Task Restore(ISessionService session, string filePath, bool deletefileafter = false)
        {
            Busy = true;
            try
            {
                var types = BaseDB.DataTypes;
                session.Data.DisableFK();
                foreach(var type in types.Where(w => w != typeof(Tenant)))
                {
                    Status = "Clearing " + type.Meta().Name + " data.";
                    session.Data.RemoveAllRecordsOfType(type);
                }
                session.Data.EnableFK();
                Keys = new ConcurrentDictionary<string, string>();
                Types = 0;

                var lookups = new ConcurrentBag<EntityLookupItem>();
                using (var zip = ZipFile.OpenRead(filePath))
                {
                    //Users
                    Status = "Parsing user backup data.";
                    var userlookups = await RestoreUsers(zip, session);
                    userlookups.ForEach(f => lookups.Add(f));

                    //Tenant
                    var done = 0;
                    var started = 0;
                    Task.Run(async delegate { 
                        foreach (var type in types)
                        {
                            var fileData = EntityFileData(zip, type);
                            if(fileData != null)
                            {
                                Task.Run(async delegate {
                                    try
                                    {
                                        var ret = await RestoreEntityType(fileData, type, session);
                                        ret.ForEach(f => lookups.Add(f));
                                        lock (_locker2)
                                        {
                                            done++;
                                        }
                                    }
                                    catch (Exception e)
                                    {

                                    }
                                });
                                started++;
                            }
                            else
                            {
                                started++;
                                done++;
                            }

                            while ((started - done) > 25)
                            {
                                await Task.Delay(1);
                            }
                        }
                    });
                    

                    while (done < types.Count())
                    {
                        Status = "Generating/Updating entity data " + (done + 1) + " / " + types.Count();
                        await Task.Delay(5);
                    }

                    var sql = new List<string>();
                    Status = "Generating entity relational linking queries";
                    /*
                    foreach (var lookup in lookups)
                    {
                        if (session.Data.ProperrtyIsPartOfModel(lookup.Model.GetType(), lookup.Property))
                        {
                            var key = Keys[lookup.Id];
                            if (lookup.Model.GetType() == typeof(DBUser))
                            {
                                if (lookup.SetType == typeof(DBUser))
                                {
                                    sql.Add("UPDATE [AspNetUsers] SET " + lookup.Property.Name + "Id = '" + key + "' WHERE Id = '" + (lookup.Model as DBUser).Id + "';");
                                }
                                else
                                {
                                    sql.Add("UPDATE [AspNetUsers] SET " + lookup.Property.Name + "Ref = " + key + " WHERE Id = '" + (lookup.Model as DBUser).Id + "';");
                                }
                            }
                            else
                            {
                                if (lookup.SetType == typeof(DBUser))
                                {
                                    sql.Add("UPDATE [" + lookup.Model.GetType().Name + "] SET " + lookup.Property.Name + "Id = '" + key + "' WHERE Id = '" + (lookup.Model as BaseEntity).Id + "';");
                                }
                                else
                                {
                                    sql.Add("UPDATE [" + lookup.Model.GetType().Name + "] SET " + lookup.Property.Name + "Ref = " + key + " WHERE Id = '" + (lookup.Model as BaseEntity).Id + "';");
                                }
                            }
                        }
                    }*/

                    foreach (var lookup in lookups.GroupBy(g => g.Model))
                    {
                        var modelQuery = "";
                        var assignments = new List<string>();
                        if (lookup.Key.GetType() == typeof(DBUser))
                        {
                            modelQuery = "UPDATE [AspNetUsers] SET [Assignments] WHERE Id = '" + (lookup.Key as DBUser).Id + "';";
                        }
                        else
                        {
                            modelQuery = "UPDATE [" + lookup.Key.GetType().Name + "] SET [Assignments] WHERE Id = '" + (lookup.Key as BaseEntity).Id + "';";
                        }
                        foreach(var update in lookup)
                        {
                            if (session.Data.ProperrtyIsPartOfModel(lookup.Key.GetType(), update.Property))
                            {
                                var key = Keys[update.Id];
                                if (update.SetType == typeof(DBUser))
                                {
                                    assignments.Add(update.Property.Name + "Id = '" + key + "'");
                                }
                                else
                                {
                                    assignments.Add(update.Property.Name + "Ref = " + key);
                                }
                            }
                        }
                        var joined = String.Join(",", assignments);
                        sql.Add(modelQuery.Replace("[Assignments]", joined));
                    }
                    //1 min 11 sec
                    var commandGrousp = sql.SplitList(100);
                    started = 0;
                    done = 0;
                    Task.Run(async delegate {
                        foreach (var page in commandGrousp)
                        {
                            Task.Run(async delegate {
                                var sq = string.Join("", page);
                                var success = false;
                                while(!success)
                                {
                                    success = session.Data.ExecuteQuery(sq);
                                    if(!success)
                                    {
                                        var rand = Utility.RandomUtility.Random.Next(100 - 10000);
                                        await Task.Delay(10000);
                                    }
                                }
                                
                                lock (_locker)
                                {
                                    done++;
                                }
                            });
                            started++;
                            while((started -done) > 75)
                            {
                                await Task.Delay(1);
                            }
                        }
                    });
                    
                    while(done < commandGrousp.Count())
                    {
                        Status = "Executing entity relational linking queries " + (done + 1) + " / " + commandGrousp.Count();
                        await Task.Delay(5);
                    }
                }
            }

            catch (Exception e)
            {

            }
            Busy = false;
        }

        private string EntityFileData(ZipArchive zip, Type type)
        {
            var typeFilePath = zip.Entries.SingleOrDefault(w => w.Name == type.Name + ".json");
            if (typeFilePath != null)
            {
                using (var file = typeFilePath.Open())
                {
                    string fileContents;
                    using (StreamReader reader = new StreamReader(file))
                    {
                        fileContents = reader.ReadToEnd();
                    }
                    return fileContents;
                }
            }
            return null;
        }

        private async Task<List<EntityLookupItem>> RestoreEntityType(string fileContents, Type type, ISessionService session)
        {
            var ret = new List<EntityLookupItem>();
            var data = JsonConvert.DeserializeObject<KeyValuePair<string, List<EntityData>>>(fileContents);
            ret.AddRange(await GenerateEntityRecords(type, session, data));
            Types++;
            return ret;
        }
        private async Task<List<EntityLookupItem>> RestoreUsers(ZipArchive zip, ISessionService session)
        {
            var ret = new List<EntityLookupItem>();
            var typeFilePath = zip.Entries.SingleOrDefault(w => w.Name == "Users.json");
            if (typeFilePath != null)
            {
                Status = "Parsing user backup file.";
                using (var file = typeFilePath.Open())
                {
                    string fileContents;
                    using (StreamReader reader = new StreamReader(file))
                    {
                        fileContents = reader.ReadToEnd();
                    }
                    var data = JsonConvert.DeserializeObject<List<UserData>>(fileContents);
                    ret.AddRange(await GenerateUserRecords(session, data));
                }
            }
            return ret;
        }
        static object _locker = new object();
        static object _savelocker = new object();
        public int Saving = 0;
        private async Task<List<EntityLookupItem>> GenerateEntityRecords(Type type, ISessionService session, KeyValuePair<string, List<EntityData>> data)
        {
            var ret = new ConcurrentBag<EntityLookupItem>();
            var pages = data.Value.SplitList(750).ToList();
            var done = 0;
            var started = 0;
            try
            {
                Task.Run(delegate { 
                    foreach (var page in pages)
                    {
                        started++;
                        Task.Run(async delegate {
                            try
                            {
                                using (var ctx = session.NewContext())
                                {

                                    var genned = new List<BaseEntity>();
                                    foreach (var item in page)
                                    {
                                        var items = await CreateEntityRecord(type, ctx, item);
                                        genned.Add(items.Key);
                                        ctx.AddModel(items.Key);
                                        foreach (var res in items.Value)
                                        {
                                            ret.Add(res);
                                        }
                                    }
                                    while(Saving > 75)
                                    {
                                        var rand = Utility.RandomUtility.Random.Next(50, 500);
                                        await Task.Delay(100+ rand);
                                    }
                                    lock (_savelocker)
                                    {
                                        Saving++;
                                    }
                                    try
                                    {
                                        ctx.PushChanges();
                                    }
                                    catch (Exception e)
                                    {

                                    }
                                    lock (_savelocker)
                                    {
                                        Saving--;
                                    }
                                    var addedids = genned.Select(s => s.Id).ToList();
                                   var all =  ctx.GetTypedModels(type.Name, false).IgnoreQueryFilters().Where(w => addedids.Contains(w.Id)).ToList();
                                    //genned.ToList().ForEach(f => ctx.Entry(f).State = EntityState.Detached);
                                    genned.ToList().ForEach(f => Keys.TryAdd(f.Id.ToString(), f.Ref.ToString()));
                                    lock (_locker)
                                    {
                                        done++;
                                    }
                                    ctx.Database.CloseConnection();
                                }
                            }
                            catch(Exception e)
                            {

                            }
                        });
                        while(started - done > 10)
                        {
                            Thread.Sleep(5);
                        }
                    }
                });
                
                while (done < pages.Count)
                {
                    await Task.Delay(1);
                }
            }
            catch(Exception e)
            {

            }
            if(ret.Select(w => w.Model as BaseEntity).Where(w => w.Ref == 0).Any())
            {
                var x = ret.Select(w => w.Model as BaseEntity).Where(w => w.Ref == 0).ToList();
            }
            return ret.ToList();
        }

        private async Task<List<EntityLookupItem>> GenerateUserRecords(ISessionService session, List<UserData> data)
        {
            var ret = new List<EntityLookupItem>();
            using (var ctx = session.NewContext())
            {
                var toAdd = new List<DBUser>();
                var toUpdate = new List<DBUser>();
                foreach (var item in data)
                {
                    if(ctx.Users.SingleOrDefault(s => s.Id == item.Id) == null)
                    {
                        var user = await CreateUserRecord(item);
                        toAdd.Add(user.Key);
                        ret.AddRange(user.Value);
                    }
                    else
                    {
                        var user = ctx.Users.SingleOrDefault(s => s.Id == item.Id);
                        var update = BindUser(user, item);
                        toUpdate.Add(update.Key);
                        ret.AddRange(update.Value);
                    }                   
                   
                }
                ctx.Users.AddRange(toAdd);
                ctx.PushChanges();
                toAdd.ForEach(f => Keys.TryAdd(f.Id, f.Id));
                toUpdate.ForEach(f => Keys.TryAdd(f.Id, f.Id));
                toAdd.ForEach(f => RoleLogic.AddUser(f));
                ctx.ChangeTracker.Clear();
                ctx.Database.CloseConnection();
            }
            foreach(var user in data)
            {
                var id = user.Id;
               var u = session.Data.Users.Single(s => s.Id == id);
                foreach(var role in user.Roles)
                {
                    await session.AddUserToRole(role, u);
                }
            }
            return ret;
        }

        private class EntityLookupItem
        {
            public PropertyInfo Property { get; set; }
            public Type SetType { get; set; }
            public string Id { get; set; }
            public object Model { get; set; }
            public object ResultToBind { get; set; }
        }

        private async Task<KeyValuePair<BaseEntity, List<EntityLookupItem>>> CreateEntityRecord(Type type, BaseDB ctx, EntityData item)
        {
            var ret = Activator.CreateInstance(type) as BaseEntity;
            ret.Id = item.Id;
            ret.Key = item.Key;

            var lookups = new List<EntityLookupItem>();
            try
            {
                var props = type.GetProperties().Where(w => w.CanWrite);
                foreach (var prop in item.Properties)
                {
                    var propInfo = props.SingleOrDefault(s => s.Name == prop.Name);
                    if (propInfo != null)
                    {
                        object val = null;
                        if (prop.Type == PropertyData.StorageType.Json)
                        {
                            val = JsonConvert.DeserializeObject(prop.Value, propInfo.PropertyType);
                        }
                        else if (prop.Type == PropertyData.StorageType.String)
                        {
                            if (propInfo.PropertyType == typeof(DBUser))
                            {
                                var id = prop.Value;
                                var propType = propInfo.PropertyType;
                                lookups.Add(new EntityLookupItem()
                                {
                                    Id = id,
                                    Property = propInfo,
                                    SetType = propType,
                                    Model = ret
                                });
                            }
                            else if (typeof(BaseEntity).IsAssignableFrom(propInfo.PropertyType))
                            {
                                var id = prop.Value;
                                var propType = propInfo.PropertyType;
                                lookups.Add(new EntityLookupItem()
                                {
                                    Id = id,
                                    Property = propInfo,
                                    SetType = propType,
                                    Model = ret
                                });

                            }
                            else if (propInfo.PropertyType == typeof(string))
                            {
                                val = prop.Value;
                            }
                            else
                            {
                                var tmp = prop.Value;
                                var option = tmp.DetectPotentialTypes(new List<Type>() { propInfo.PropertyType });
                                if (option.Length == 1)
                                {
                                    val = option.First().Result;
                                }
                            }
                        }
                        propInfo.SetValue(ret, val);
                    }
                }

            }
            catch(Exception e)
            {
            }
          
            return new KeyValuePair<BaseEntity, List<EntityLookupItem>>(ret, lookups);
        }

        private async Task<KeyValuePair<DBUser, List<EntityLookupItem>>> CreateUserRecord(UserData item)
        {
            var type = typeof(DBUser);
            var ret = Activator.CreateInstance(type) as DBUser;
            ret.Id = item.Id;
            return BindUser(ret, item);
        }

        private KeyValuePair<DBUser, List<EntityLookupItem>> BindUser(DBUser ret, UserData item)
        {
            var lookups = new List<EntityLookupItem>();
            var type = typeof(DBUser);
            var props = type.GetProperties().Where(w => w.CanWrite);
            foreach (var prop in item.Properties)
            {
                var propInfo = props.SingleOrDefault(s => s.Name == prop.Name);
                if (propInfo != null)
                {
                    object val = null;
                    if (prop.Type == PropertyData.StorageType.Json)
                    {
                        val = JsonConvert.DeserializeObject(prop.Value, propInfo.PropertyType);
                    }
                    else if (prop.Type == PropertyData.StorageType.String)
                    {
                        if (propInfo.PropertyType == typeof(DBUser))
                        {
                            var id = prop.Value;
                            var propType = propInfo.PropertyType;
                            lookups.Add(new EntityLookupItem()
                            {
                                Id = id,
                                Property = propInfo,
                                SetType = propType,
                                Model = ret
                            });
                        }
                        else if (typeof(BaseEntity).IsAssignableFrom(propInfo.PropertyType))
                        {
                            var id = prop.Value;
                            var propType = propInfo.PropertyType;
                            lookups.Add(new EntityLookupItem()
                            {
                                Id = id,
                                Property = propInfo,
                                SetType = propType,
                                Model = ret
                            });

                        }
                        else if (propInfo.PropertyType == typeof(string))
                        {
                            val = prop.Value;
                        }
                        else
                        {
                            var tmp = prop.Value;
                            var option = tmp.DetectPotentialTypes(new List<Type>() { propInfo.PropertyType });
                            if (option.Length == 1)
                            {
                                val = option.First().Result;
                            }
                        }
                    }
                    propInfo.SetValue(ret, val);
                }
            }
            return new KeyValuePair<DBUser, List<EntityLookupItem>>(ret, lookups);
        }


        #endregion
        #region Backing up
        public async Task<string> Backup(ISessionService session, bool backupFiles, bool backupEntities, BackupType type = BackupType.Manual, Tenant tenant = null)
        {
            var start = DateTime.Now;
            Busy = true;
            try
            {
                int typeCount = 0;
                int modelCount = 0;
                int filecount = 0;
                var tenantName = tenant?.Name?.Replace(" ", "") ?? "All";
                var archivePath = BackupPath + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + "_" + tenantName + "_" + type.ToString() + "_" + backupFiles.ToString().Replace("True", "Y").Replace("False", "N") + "_" + backupEntities.ToString().Replace("True", "Y").Replace("False", "N");
                //0 == date, 1 == tenant, 2 == type, 3 == files, 4 == entities
                archivePath += ".zip";

                var zipPath = System.IO.Path.GetTempFileName();
                System.IO.File.Delete(zipPath);
                System.IO.Directory.CreateDirectory(zipPath);

                var entityData = await GenerateEntityBackup(session, tenant);
                var files = new List<string>();
                foreach (var entityType in entityData)
                {
                    var count = entityType.Value.Count;
                    if (count > 0)
                    {
                        typeCount++;
                        modelCount = modelCount + count;
                        files.AddRange(entityType.Value.SelectMany(s => s.Files).ToList());
                        Status = "Serializing " + entityType.Key + " data to disk.";
                        byte[] bytes = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(entityType, Formatting.Indented));
                        Status = "Writing " + entityType.Key + " data.";
                        System.IO.File.WriteAllBytes(zipPath + "\\" + entityType.Key + ".json", bytes);
                    }
                }
                filecount = files.Count;
                entityData.Clear();

                var userData = await GenerateUserData(session, tenant);
                files.AddRange(userData.SelectMany(s => s.Files).ToList());
                Status = "Serializing User data.";
                byte[] ub = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(userData, Formatting.Indented));
                Status = "Writing User data to disk.";
                System.IO.File.WriteAllBytes(zipPath + "\\Users.json", ub);

                var metaPrefs = MetaPreferences.Current();
                Status = "Serializing meta preference data.";
                byte[] mb = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(metaPrefs, Formatting.Indented));
                Status = "Writing  meta preference data to disk.";
                System.IO.File.WriteAllBytes(zipPath + "\\MetaPreferences.json", mb);

                var settingsPrefs = Settings.Current();
                Status = "Serializing settings data.";
                byte[] ms = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(settingsPrefs, Formatting.Indented));
                Status = "Writing  settings data to disk.";
                System.IO.File.WriteAllBytes(zipPath + "\\Settings.json", ms);

                var themes = CoreData.Themes.Current();
                Status = "Serializing theme data.";
                byte[] ts = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(themes, Formatting.Indented));
                Status = "Writing  theme data to disk.";
                System.IO.File.WriteAllBytes(zipPath + "\\Settings.json", ts);


                Status = "Compressing serialized data.";
                ZipFile.CreateFromDirectory(zipPath, archivePath);
                Status = "Deleting contents of backup staging area.";
                System.IO.Directory.Delete(zipPath, true);

                using (var zip = ZipFile.Open(archivePath, ZipArchiveMode.Update))
                {
                    var pub = zip.CreateEntry("public/");
                    var priv = zip.CreateEntry("private/");
                    foreach (var file in files)
                    {
                        Status = "Backing up and compressing attachment file " + (files.IndexOf(file) + 1) + " / " + files.Count + ".";
                        var name = file.Split(new string[] { "wwwroot" }, StringSplitOptions.None).Last().Replace("//", "\\").Replace("\\", "//").Replace("//", "/");
                        name = name.Substring(1, name.Length - 1);
                        zip.CreateEntryFromFile(file, name);
                    }

                }
                var end = DateTime.Now;
                var dur = end - start;
                Status = "Sucessfully backed up and compressed platform settings, users accounts, " + typeCount + " entity types, " + modelCount + " records and " + filecount + " files in ";
                if (dur.TotalSeconds < 60)
                {
                    Status += Math.Round(dur.TotalSeconds, 2) + " seconds.";
                }
                else
                {
                    Status += Math.Round(dur.TotalMinutes, 2) + " minutes.";
                }
                Busy = false;
                return Status;

            }
            catch (Exception e)
            {
                Status = e.Message;
                Busy = false;
                return Status;
            }
        }

        public async Task<ConcurrentDictionary<string, List<EntityData>>> GenerateEntityBackup(ISessionService session, Tenant tenant = null)
        {
            var ret = new ConcurrentDictionary<string, List<EntityData>>();
            try
            {
                var types = BaseDB.DataTypes;
                foreach (var type in types)
                {
                    Task.Run(delegate {
                        try
                        {
                            var gen = GenerateEntityData(type, session, tenant);
                            ret.TryAdd(type.Name, gen);
                        }
                        catch (Exception e)
                        {
                        
                        }
                    });
                }
                while (types.Count > ret.Count)
                {
                    Status = "Backing up entity data model " + (ret.Count + 1) + " / " + types.Count;
                    await Task.Delay(1);
                }
            }
            catch(Exception e)
            {

            }

            return ret;
        }
        public List<EntityData> GenerateEntityData(Type type, ISessionService session, Tenant tenant = null)
        {
            using (var ctx = session.NewContext())
            {
                var set = session.GetModels(type.Name, true, ctx).IgnoreQueryFilters();
                if (tenant != null && type != typeof(Tenant)) { set = set.Where(w => w.Tenant.Ref == tenant.Ref); }
                // var ret = set.Select(s => CreateEntityData(s,session));
                var ret = new ConcurrentBag<EntityData>();
                var data = set.ToList();
                foreach (var item in data)
                {
                    Task.Run(delegate {
                        ret.Add(CreateEntityData(item, session));
                    });
                }
                while (data.Count > ret.Count)
                {
                    Thread.Sleep(1);
                }
                return ret.ToList();
            }
        }

        public async Task<List<UserData>> GenerateUserData(ISessionService session, Tenant tenant = null)
        {
            using (var ctx = session.NewContext())
            {
                var set = ctx.Users.IgnoreQueryFilters();
                if (tenant != null) { set = set.Where(w => w.Tenant.Ref == tenant.Ref); }
                var data = ctx.Eager(set).ToList();
                // var ret = set.Select(s => CreateEntityData(s,session));
                var ret = new ConcurrentBag<UserData>();
                foreach (var item in data)
                {
                    Task.Run(async delegate {
                        ret.Add(await CreateUserData(item, session));
                    });
                }
                while (data.Count > ret.Count)
                {
                    Status = "Backing up system user " + (ret.Count + 1) + " / " + data.Count;
                    await Task.Delay(1);
                }
                return ret.ToList();
            }
        }

        private async Task<UserData> CreateUserData(DBUser user, ISessionService session)
        {
            var type = user.GetType();
            var props = type.GetProperties();
            var ret = new UserData() { Id = user.Id, Roles = RoleLogic.UserRoles(user) };

            foreach (var prop in props.Where(w => w.CanWrite && w.Name != "Id" && w.Name != "Ref"))
            {
                var val = prop.GetValue(user);
                var p = new PropertyData() { Name = prop.Name, Type = PropertyData.StorageType.String };
                p.Value = val?.ToString();
                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                {
                    //key
                    p.Type = PropertyData.StorageType.String;
                    if (val != null)
                    {
                        p.Value = (val as BaseEntity).Id.ToString();
                    }
                }
                else if (typeof(DBUser).IsAssignableFrom(prop.PropertyType))
                {
                    //user id
                    p.Type = PropertyData.StorageType.String;
                    if (val != null)
                    {
                        p.Value = (val as DBUser).Id;
                    }
                }
                else if (prop.PropertyType == typeof(BaseEntityMeta))
                {

                }
                else if (prop.PropertyType.GetCustomAttributes(typeof(OwnedAttribute), true).ToList().Any())
                {
                    //Json
                    p.Type = PropertyData.StorageType.Json;
                    if (val != null)
                    {
                        if (typeof(UploadedFileBase).IsAssignableFrom(prop.PropertyType))
                        {
                            var oldPath = (val as UploadedFileBase).FilePath;
                            if (oldPath != null && System.IO.File.Exists(oldPath))
                            {
                                var filePath = (val as UploadedFileBase).FilePath.Split(new string[] { "wwwroot" }, StringSplitOptions.None).Last();
                                var copy = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(val), prop.PropertyType);
                                (copy as UploadedFileBase).FilePath = filePath;
                                p.Value = JsonConvert.SerializeObject(copy);
                                ret.Files.Add(oldPath);
                            }
                        }
                        else
                        {
                            p.Value = JsonConvert.SerializeObject(val);
                        }
                    }
                    else
                    {
                        p.Value = null;
                    }
                }
                if (p.Value != null)
                {
                    ret.Properties.Add(p);
                }
            }
            return ret;
        }

        private EntityData CreateEntityData(BaseEntity entity, ISessionService session)
        {
            var type = entity.GetType();
            var props = type.GetProperties();
            var ret = new EntityData() { Id = entity.Id, Key = entity.Key, Ref = entity.Ref, Type = type.Name };

            foreach (var prop in props.Where(w => w.CanWrite && w.Name != "Id" && w.Name != "Ref"))
            {
                var val = prop.GetValue(entity);
                var p = new PropertyData() { Name = prop.Name, Type = PropertyData.StorageType.String };
                p.Value = val?.ToString();
                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                {
                    //key
                    p.Type = PropertyData.StorageType.String;
                    if (val != null)
                    {
                        p.Value = (val as BaseEntity).Id.ToString(); ;
                    }
                }
                else if (typeof(DBUser).IsAssignableFrom(prop.PropertyType))
                {
                    //user id
                    p.Type = PropertyData.StorageType.String;
                    if (val != null)
                    {
                        p.Value = (val as DBUser).Id;
                    }
                }
                else if (prop.PropertyType == typeof(BaseEntityMeta))
                {

                }
                else if (prop.PropertyType.GetCustomAttributes(typeof(OwnedAttribute), true).ToList().Any())
                {
                    //Json
                    p.Type = PropertyData.StorageType.Json;
                    if (val != null)
                    {
                        if (typeof(UploadedFileBase).IsAssignableFrom(prop.PropertyType))
                        {
                            var oldPath = (val as UploadedFileBase).FilePath;
                            if (oldPath != null && System.IO.File.Exists(oldPath))
                            {
                                var filePath = (val as UploadedFileBase).FilePath.Split(new string[] { "wwwroot" }, StringSplitOptions.None).Last();
                                var copy = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(val), prop.PropertyType);
                                (copy as UploadedFileBase).FilePath = filePath;
                                p.Value = JsonConvert.SerializeObject(copy);
                                ret.Files.Add(oldPath);
                            }
                        }
                        else
                        {
                            p.Value = JsonConvert.SerializeObject(val);
                        }
                    }
                    else
                    {
                        p.Value = null;
                    }
                }
                if (p.Value != null)
                {
                    ret.Properties.Add(p);
                }
            }


            return ret;
        }
        #endregion
    }
}
