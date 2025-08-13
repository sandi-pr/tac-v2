using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Data.SQL.Entities.Tasks;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Threading.Tasks;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Data.SQL.Entities.System.DataStore; 
using MoltenCore.Data.SQL.Entities.Dynamic;
using System.Linq.Expressions;
using CsvHelper.Configuration.Attributes;
using Org.BouncyCastle.Asn1.X509.Qualified;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MoltenCore.Data.SQL.Raw;
using System.Diagnostics;

namespace MoltenCore.Data.SQL
{
    public interface IDB
    {

    }
    public class BaseDB : IdentityDbContext<DBUser>, IDB
    {
        public Guid TenantId { get; set; }

        public Tenant GetCurrentTenant()
        {
            return Set<Tenant>().SingleOrDefault(s => s.Id == TenantId);
        }
        public static object locker = new object();
        public static int ActiveCount { get; set; }
        public bool IsDisposed = false;

        public static System.Collections.Concurrent.ConcurrentBag<BaseDB> Instances = new System.Collections.Concurrent.ConcurrentBag<BaseDB>();

        public BaseDB() : base(new DbContextOptions<BaseDB>())
        {
            Id = Guid.NewGuid().ToString();
            if (!HasMigrated)
            {
                //TAC V2 Database.Migrate() dikomen
                HasMigrated = true;
                //Database.Migrate();
            }
        }

        public static bool HasMigrated = false;
        public BaseDB(DbContextOptions<BaseDB> options) : base(options)
        {
            Id = Guid.NewGuid().ToString();
            if(!HasMigrated)
            {
                HasMigrated = true;
                Database.Migrate();
            }
        }
        public override void Dispose()
        {
            try
            {
            IsDisposed = true; 
                foreach (var dbEntityEntry in ChangeTracker.Entries())
                {
                    var type = dbEntityEntry.Entity.GetType();
                    var dispose = type.GetMethod("Dispose");
                    if(dispose != null)
                    {
                        dispose.Invoke(dbEntityEntry.Entity, null);
                    }
                }
            base.Dispose();
            }
            catch { }
        }

        /*
        public DbSet<Organisation> Organisation { get; set; }
        public DbSet<AdditionalReference> AdditionalReference { get; set; }
        public DbSet<Tenant> Tenant { get; set; }
        public DbSet<Reminder> Reminder { get; set; }
        public DbSet<CommunicationLog> CommunicationLog { get; set; }
        public DbSet<DataStoreEntity> DataStoreEntity { get; set; }
        public DbSet<DataStoreValue> DataStoreValue { get; set; }
        public DbSet<MobileApp> MobileApp { get; set; }
        public DbSet<MobileDevice> MobileDevice { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<Notification> Notification { get; set; }
        public DbSet<Comment> Comment { get; set; }
        public DbSet<Like> Like { get; set; }
        public DbSet<Attachment> Attachment { get; set; }
        public DbSet<Rating> Rating { get; set; }
        public DbSet<Bookmark> Bookmark { get; set; }

        public DbSet<ImageAttachment> ImageAttachment { get; set; }

        public DbSet<Room> Room { get; set; }
        public DbSet<RoomMember> RoomMember { get; set; }
        public DbSet<RoomMessage> RoomMessage { get; set; }
        public DbSet<RoomMessageState> RoomMessageState { get; set; }

        public DbSet<TaskList> TaskList { get; set; }
        public DbSet<TaskListMember> TaskListMember { get; set; }
        public DbSet<TaskListItem> TaskListItem { get; set; }
        public DbSet<TodaysTasks> TodaysTasks { get; set; }

        public DbSet<Dictionary> Dictionary { get; set; }
        public DbSet<DictionaryItem> DictionaryItem { get; set; }

        public DbSet<UserFeed> UserFeed { get; set; }
        public DbSet<NotificationPreference> NotificationPreference { get; set; }
        public DbSet<UserGroup> UserGroup { get; set; }


        public  DbSet<DynamicApp> DynamicApp { get; set; }
        public DbSet<DynamicDefinition> DynamicDefinition { get; set; }
        public DbSet<DynamicSectionDefinition> DynamicSectionDefinition { get; set; }
        public  DbSet<DynamicEntity> DynamicEntity { get; set; }
        public  DbSet<DynamicEntityProperty> DynamicEntityProperty { get; set; }
        public  DbSet<DynamicPropertyDefinition> DynamicPropertyDefinition { get; set; }

        */
        public static Type SystemDBContextType { get; set; }
        /*
        public IQueryable<DBUser> Users 
        { 
            get
            {
                if (TenantId != null) { return base.Users.AsQueryable(); }
                return base.Users.IgnoreQueryFilters();
            }
        }*/


        public static BaseDB Create()
        {
            return Activator.CreateInstance(SystemDBContextType) as BaseDB;
        }

        public static void AddAuditLog(DBUser user, AuditLogTypes logType, Type type, Guid id)
        {
            using (var ctx = BaseDB.Create())
            {
                ctx.TenantId = user?.Tenant?.Id ?? default(Guid);
                    if (user != null)
                    {
                        user = ctx.Users.IgnoreQueryFilters().Single(s => s.Id == user.Id);
                    }

                var log = new AuditLog()
                {
                    Creator = user,
                    Created = DateTime.Now,
                    Type = logType,
                    ModelType = type?.Name,
                    ModelId = id,
                    LastUpdated = DateTime.Now,
                    Tenant = ctx.GetCurrentTenant()
                };
                log.Meta.LastedEditor = user;
                log.AssignedTo = user;
                ctx.Set<AuditLog>().Add(log);
                ctx.PushChanges();
            }
        }

        public IQueryable<DBUser> SafeUsers => Users.Where(w => w.Tenant.Id == TenantId);
    

        private string Id { get; set; }
        private DateTime Created = DateTime.Now;
        public override string ToString()
        {
            return Id + " - " + (DateTime.Now - Created).ToString();
        }

    
        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            if (!builder.IsConfigured)
            {
                string conn = Settings.Current().ConnectionString();
                if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MySQL)
                {
                    builder.UseMySql(conn, ServerVersion.AutoDetect(conn), options => {
                        options.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                    }).EnableSensitiveDataLogging().AddInterceptors(new CoreCommandInterceptor());
                }
                else
                {
                    builder.UseSqlServer(conn,  options => {
                        options.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                    }).EnableSensitiveDataLogging().AddInterceptors(new CoreCommandInterceptor());
                }
            }
        }
public static bool ForceLengths = true;
        protected override void OnModelCreating(ModelBuilder builder)
        {
           // throw new Exception("Data Type: " + DataTypes.Count + "  \r\n " + String.Join("\r\n,", DataTypes.Select(s => s.Name)));
            builder.Entity<DBUser>().HasOne(s => s.Org).WithMany(s => s.Users);
            builder.Entity<Organisation>().HasOne(s => s.AssignedTo).WithMany(s => s.AssignedOrgs);

            builder.Entity<Dictionary>().HasOne(s => s.Parent).WithMany(s => s.SubDictionaries);
            builder.Entity<DictionaryItem>().HasOne(s => s.Group).WithMany(s => s.Members);

            foreach (var type in DataTypes.Where(w => w.BaseType == typeof(BaseEntity)))
            {
                if (type != typeof(Tenant))
                {

                    builder.Entity(type).HasIndex("LastUpdated");
                    builder.Entity(type).HasIndex("Created");
                    if (type != typeof(Tenant))
                    {
                        foreach (var prop in type.GetProperties().Where(w => w.GetCustomAttribute(typeof(Indexable)) != null))
                        {
                            if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                            {
                               // builder.Entity(type).HasIndex(prop.Name + ".Id");
                            }
                            else
                            {
                                builder.Entity(type).HasIndex(prop.Name);

                                builder.Entity(type).HasIndex("Created", prop.Name);
                            }

                            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
                            {
                                if(prop.PropertyType == typeof(TimeSpan))
                                {
                                    builder.Entity(type).Property(prop.Name).HasConversion(new TimeSpanToTicksConverter());
                                }
                            }
                        }
                    }

                    foreach (var prop in type.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation)))
                    {
                        builder.Entity(type).OwnsOne(typeof(GeoLocation), prop.Name, (x) => {
                            x.Property(typeof(double), "Longitude");
                            x.Property(typeof(double), "Latitude");
                            x.HasIndex("Latitude", "Longitude");
                            x.HasIndex("Latitude");
                            x.HasIndex("Longitude");
                        });
                    }
                    foreach (var prop in type.GetProperties().Where(w => w.PropertyType == typeof(BaseEntityMeta)))
                    {
                        builder.Entity(type).OwnsOne(typeof(BaseEntityMeta), prop.Name, (x) => {
                            x.Property(typeof(int), "Version");
                            x.Property(typeof(bool), "Locked");
                            x.Property(typeof(string), "Description");
                            x.Property(typeof(bool?), "Archived");
                            x.HasIndex("Archived");
                        });
                    }

                    if (type != typeof(Tenant))
                    {
                        builder.SetEntityQueryFilter<BaseEntity>(type, TenantQuery(type));
                    }

                }
                var logic = AllTypes.SingleOrDefault(s => s.Name == "BaseEntityLogicExtensions")?.GetMethods().SingleOrDefault(w => w.Name == "GetBaseEntityLogic" && w.GetParameters()[0].ParameterType == typeof(Type)).Invoke(null, new object[] { type });
                if(logic != null)
                {
                    logic.GetType().GetMethod("OnModelCreating").Invoke(logic, new object[] { builder });
                }
            }
            builder.Entity<DBUser>().Navigation(e => e.Org).AutoInclude();
            builder.Entity<Tenant>().Ignore(s => s.Tenant);
            //builder.Entity<Tenant>().Ignore(s => s.Tennants);
           // builder.Entity<DBUser>().HasQueryFilter(w => w.Tenant.Id == TenantId);
            builder.Entity<AuditLog>().HasIndex("Created", "ModelType", "Type");
            builder.Entity<AuditLog>().HasIndex("ModelType", "Type", "Created");
            builder.Entity<QueryDump>().HasNoKey();

            //builder.Entity<Tenant>().HasMany(s => s.Tennants).WithOne(s => s.Tenant).IsRequired(false);
            builder.Entity<DBUser>().HasOne(s => s.Tenant).WithMany(s => s.Users).IsRequired(false);

            foreach (var property in builder.Model.GetEntityTypes().SelectMany(t => t.GetProperties()).Where(p => p.ClrType == typeof(string) && p.GetMaxLength() == null))
            {
                var propName = property.Name;
                var type = property.DeclaringType.ClrType;
               // Console.WriteLine(property.Name + "" + propName);
               if (ForceLengths == true)
               {
                   if (typeof(BaseEntity).IsAssignableFrom(type))
                   {
                       var clrProp = type.GetProperty(propName);
                       if (clrProp != null)
                       {
                           if (clrProp.IsIcon())
                           {
                               property.SetMaxLength(150);
                           }

                           if (clrProp.IsCreditCard())
                           {
                               property.SetMaxLength(259);
                           }

                           if (clrProp.IsMultiSelect())
                           {
                               property.SetMaxLength(7000);
                           }

                           if (clrProp.IsURL())
                           {
                               property.SetMaxLength(7000);
                           }

                           if (clrProp.IsDropDown())
                           {
                               property.SetMaxLength(7000);
                           }

                           if (clrProp.IsTags())
                           {
                               property.SetMaxLength(7000);
                           }

                           if (clrProp.IsColor())
                           {
                               property.SetMaxLength(250);
                           }

                           if (clrProp.IsEmail())
                           {
                               property.SetMaxLength(500);
                           }

                           if (clrProp.IsTextArea())
                           {
                               property.SetMaxLength(8000);
                           }

                           if (clrProp.IsHtml())
                           {
                               property.SetMaxLength(8000);
                           }

                           if (clrProp.IsPassword())
                           {
                               property.SetMaxLength(500);
                           }

                           if (clrProp.IsPhoneNumber())
                           {
                               property.SetMaxLength(500);
                           }

                           if (clrProp.IsPostalCode())
                           {
                               property.SetMaxLength(500);
                           }
                       }
                   }
               }
            }
            base.OnModelCreating(builder);
        }

        private Expression<Func<BaseEntity, bool>> TenantQuery(Type type)
        {
            if(type.Meta().SoftDelete)
            {
                return p => p.AllTenants || ((Settings.Current(false).Platform.MultiTenantMode) ? p.Tenant.Id == TenantId && !p.IsDeleted : p.Ref > -1);
            }
            return p => (p.Meta.Archived ==null || p.Meta.Archived == false) && p.Tenant.Id == TenantId;
        }


        public int CountAuditLogs(Type type, AuditLogTypes logtype, DateTime since, int tenantRef, DateTime? before = null)
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return this.Set<AuditLog>().Where(w => w.Created > since && w.ModelType == type.Name && w.Type == logtype && w.Tenant.Ref == tenantRef).Count();
            }
            else
            {
                var q = "SELECT * FROM `auditlog` USE INDEX (IX_AuditLog_Created_ModelType_Type) WHERE Created > '" + since.ToString("yyyy-MM-dd HH:mm:ss") + "' AND `ModelType` = '" + type.Name + "' AND `Type` = " + (int)logtype + " AND `TenantRef` = " + tenantRef;
                var count = this.Set<AuditLog>().FromSqlRaw(q).Count();
                return count;
            }
        }

        public bool RemoveAllRecordsOfType(Type type)
        {
            try
            {

                var q = @"DELETE FROM [" + type.Name + "] DBCC CHECKIDENT ([" + type.Name + "], RESEED, 0);";
                //var q = @"TRUNCATE TABLE [" + type.Name + "];";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());

                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public decimal GetDBSize()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                var q = @"SELECT 
                            t.NAME AS TableName,
                            s.Name AS SchemaName,
                            p.rows,
                        SUM(a.total_pages) * 8 AS TotalSpaceKB, 
                        CAST(ROUND(((SUM(a.total_pages) * 8) / 1024.00), 2) AS NUMERIC(36, 2)) AS TotalSpaceMB,
                        SUM(a.used_pages) * 8 AS UsedSpaceKB, 
                        CAST(ROUND(((SUM(a.used_pages) * 8) / 1024.00), 2) AS NUMERIC(36, 2)) AS UsedSpaceMB, 
                        (SUM(a.total_pages) - SUM(a.used_pages)) * 8 AS UnusedSpaceKB,
                        CAST(ROUND(((SUM(a.total_pages) - SUM(a.used_pages)) * 8) / 1024.00, 2) AS NUMERIC(36, 2)) AS UnusedSpaceMB
                        FROM 
                            sys.tables t
                        INNER JOIN      
                            sys.indexes i ON t.OBJECT_ID = i.object_id
                        INNER JOIN 
                            sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
                        INNER JOIN 
                            sys.allocation_units a ON p.partition_id = a.container_id
                        LEFT OUTER JOIN 
                            sys.schemas s ON t.schema_id = s.schema_id
                        WHERE 
                            t.NAME NOT LIKE 'dt%' 
                            AND t.is_ms_shipped = 0
                            AND i.OBJECT_ID > 255 
                        GROUP BY 
                            t.Name, s.Name, p.Rows
                        ORDER BY 
                            TotalSpaceMB DESC, t.Name";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return results.Sum(s => (decimal)s["TotalSpaceMB"]);
            }
            else
            {
                var q = "SELECT table_schema \"Name\", ROUND(SUM(data_length + index_length) / 1024 / 1024, 1) \"Value\" FROM information_schema.tables GROUP BY table_schema; ";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return (decimal)results[0]["Value"];
            }
        }


        public Int64 GetRecordCount()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                var q = @"SELECT 
                            t.NAME AS TableName,
                            s.Name AS SchemaName,
                            p.rows,
                            SUM(a.total_pages) * 8 AS TotalSpaceKB, 
                            CAST(ROUND(((SUM(a.total_pages) * 8) / 1024.00), 2) AS NUMERIC(36, 2)) AS TotalSpaceMB,
                            SUM(a.used_pages) * 8 AS UsedSpaceKB, 
                            CAST(ROUND(((SUM(a.used_pages) * 8) / 1024.00), 2) AS NUMERIC(36, 2)) AS UsedSpaceMB, 
                            (SUM(a.total_pages) - SUM(a.used_pages)) * 8 AS UnusedSpaceKB,
                            CAST(ROUND(((SUM(a.total_pages) - SUM(a.used_pages)) * 8) / 1024.00, 2) AS NUMERIC(36, 2)) AS UnusedSpaceMB
                        FROM 
                            sys.tables t
                        INNER JOIN      
                            sys.indexes i ON t.OBJECT_ID = i.object_id
                        INNER JOIN 
                            sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
                        INNER JOIN 
                            sys.allocation_units a ON p.partition_id = a.container_id
                        LEFT OUTER JOIN 
                            sys.schemas s ON t.schema_id = s.schema_id
                        WHERE 
                            t.NAME NOT LIKE 'dt%' 
                            AND t.is_ms_shipped = 0
                            AND i.OBJECT_ID > 255 
                        GROUP BY 
                            t.Name, s.Name, p.Rows
                        ORDER BY 
                            TotalSpaceMB DESC, t.Name";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return results.Sum(s => (Int64)s["rows"]);
            }
            else
            {
                return -1;
            }
        }

        public decimal GetTableSize(Type table)
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                var q = @"SELECT 
                            t.NAME AS TableName,
                            s.Name AS SchemaName,
                            p.rows,
                            SUM(a.total_pages) * 8 AS TotalSpaceKB, 
                            CAST(ROUND(((SUM(a.total_pages) * 8) / 1024.00), 2) AS NUMERIC(36, 2)) AS TotalSpaceMB,
                            SUM(a.used_pages) * 8 AS UsedSpaceKB, 
                            CAST(ROUND(((SUM(a.used_pages) * 8) / 1024.00), 2) AS NUMERIC(36, 2)) AS UsedSpaceMB, 
                            (SUM(a.total_pages) - SUM(a.used_pages)) * 8 AS UnusedSpaceKB,
                            CAST(ROUND(((SUM(a.total_pages) - SUM(a.used_pages)) * 8) / 1024.00, 2) AS NUMERIC(36, 2)) AS UnusedSpaceMB
                        FROM 
                            sys.tables t
                        INNER JOIN      
                            sys.indexes i ON t.OBJECT_ID = i.object_id
                        INNER JOIN 
                            sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
                        INNER JOIN 
                            sys.allocation_units a ON p.partition_id = a.container_id
                        LEFT OUTER JOIN 
                            sys.schemas s ON t.schema_id = s.schema_id
                        WHERE 
                            t.NAME NOT LIKE 'dt%' 
                            AND t.is_ms_shipped = 0
                            AND i.OBJECT_ID > 255 AND t.NAME = '" + table.Name + @"'
                        GROUP BY 
                            t.Name, s.Name, p.Rows
                        ORDER BY 
                            TotalSpaceMB DESC, t.Name";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return (decimal)results[0]["TotalSpaceMB"];
            }
            else
            {
                var q = "SELECT   \"" + Settings.Current().Platform.DatabaseName + "\" AS `Name`,  round(((data_length + index_length) / 1024 / 1024), 2) `Value`  FROM information_schema.TABLES WHERE table_schema = \"" + Settings.Current().Platform.DatabaseName + "\"  AND table_name = \"" + table.Name.ToLower() + "\"";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return (decimal)results[0]["Value"];
            }
        }
        public class IndexRecord
        {
            public string Name { get; set; }
            public List<string> Fields { get; set; }
            public string Description { get; set; }
        }
        public List<IndexRecord> GetIndexes(Type type)
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                var ret = new List<IndexRecord>();
                var q = "EXEC sp_helpindex '" + type.Name + "'";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                foreach (var result in results)
                {
                    ret.Add(new IndexRecord() { Name = (string)result["index_name"], Description = (string)result["index_description"], Fields = ((string)result["index_keys"]).Split(',').Select(s => s.Trim()).ToList() });
                }
                return ret;
            }
            else
            {
                return new List<IndexRecord>();
            }
        }


        public class TableColumnDefinition
        {
            public string Name { get; set; }
            public int Index { get; set; }
            public string Type { get; set; }
            public int? MaxLength { get; set; }
        }
        public List<TableColumnDefinition> GetColumns(Type type)
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                var ret = new List<TableColumnDefinition>();
                var q = "SELECT  COLUMN_NAME, ORDINAL_POSITION, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH FROM  INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_NAME = '"+type.Name+"' ORDER BY 2";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                foreach (var result in results)
                {
                    var r = new TableColumnDefinition() { Name = (string)result["COLUMN_NAME"], Type = (string)result["DATA_TYPE"], Index = ((int)result["ORDINAL_POSITION"]) };
                    ret.Add(r);
                    if (result["CHARACTER_MAXIMUM_LENGTH"] is int)
                    {
                        r.MaxLength = ((int)result["CHARACTER_MAXIMUM_LENGTH"]);
                    }
                }
                return ret;
            }
            else
            {
                return new List<TableColumnDefinition>();
            }
        }

        public int GetMaxConnections()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return 32767;
            }
            else
            {
                var q = "SHOW VARIABLES LIKE \"max_connections\";";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return int.Parse((string)results[0]["Value"]);
            }
        }

        public string GetSQLVersion()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                var q = "SELECT @@VERSION AS 'Value'";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return (string)results[0]["Value"];
            }
            else
            {
                var q = "SHOW VARIABLES LIKE \"version\";";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return (string)results[0]["Value"];
            }
            
        }

        public string GetMySqlVersionName()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return "-";
            }
            else
            {
                var q = "SHOW VARIABLES LIKE \"version_comment\";";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return (string)results[0]["Value"];
            }

        }

        public string GetMySqlOS()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return "-";
            }
            else
            {
                var q = "SHOW VARIABLES LIKE \"version_compile_os\";";
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return (string)results[0]["Value"];
            }
        }


        public bool ExecuteQuery(string q)
        {
            try
            {
                var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool DisableFK()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return ExecuteQuery("EXEC sp_msforeachtable \"ALTER TABLE ? NOCHECK CONSTRAINT all\"");
            }
            else
            {
                return ExecuteQuery("EXEC sp_msforeachtable \"ALTER TABLE ? NOCHECK CONSTRAINT all\"");
            }
        }

        public bool EnableFK()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return ExecuteQuery("sp_msforeachtable \"ALTER TABLE ? WITH CHECK CHECK CONSTRAINT all\"");
            }
            else
            {
                return ExecuteQuery("sp_msforeachtable \"ALTER TABLE ? WITH CHECK CHECK CONSTRAINT all\"");
            }
        }

        public int MySQLWarnings()
        {
            if (Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {
                return -1;
            }
            else
            {
            var q = "SHOW VARIABLES LIKE \"warning_count\";";
                        var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
                        return int.Parse((string)results[0]["Value"]);
            }
            
        }

        public string GetMySqlDir()
        {
            if(Settings.Current().Platform.DatabaseType == Constants.Enums.DatabaseType.MSSQL)
            {

            }
            else
            {

            }
            var q = "SHOW VARIABLES LIKE \"basedir\";";
            var results = QueryFactory.GetResult(q, Settings.Current().ConnectionString());
            return (string)results[0]["Value"];
        }

        public DbSet<QueryDump> QueryDumps { get; set; }
        public class QueryDump
        {
            public string Variable_name { get; set; }
            public string Value { get; set; }
            public int ValueInt { get; set; }
        }

        public void SaveChanges()
        {
            throw new Exception("Cannot save changes without session service?!?!?");
        }

        public void PushChanges()
        {
            base.SaveChanges();
        }

        public async Task PushChangesAsync()
        {
           await  base.SaveChangesAsync();
        }

        public void AddModel(BaseEntity model)
        {
            Add(model);
        }

      

        public IQueryable<BaseEntity> GetCreatedModels(string type, DBUser user)
        {
            //var set = CaseInsensitivePropertyFromName(type).GetValue(this) as IQueryable<BaseEntity>;

            var entityType = DataTypes.FirstOrDefault(f => f.Name.ToLower() == type.ToLower());
            var setMethod = this.GetType().GetMethods().Where(w => w.Name == "Set").First(f => f.GetParameters().Length == 0);
            var set = setMethod.GetGenericMethodDefinition().MakeGenericMethod(entityType).Invoke(this, null) as IQueryable<BaseEntity>;

            return set.Where(w => w.Creator.Id == user.Id);
        }

        public bool ProperrtyIsPartOfModel(Type type, PropertyInfo prop)
        {
            var navigations = Model.FindEntityType(type)
                .GetDerivedTypesInclusive()
                .SelectMany(type => type.GetNavigations())
                .Distinct();
            return navigations.Where(w => w.Name == prop.Name).Any();
        }

        public IQueryable<BaseEntity> Eager(IQueryable<BaseEntity> query, Type type)
        {
            var navigations = Model.FindEntityType(type)
                .GetDerivedTypesInclusive()
                .SelectMany(type => type.GetNavigations())
                .Distinct();

            foreach (var property in navigations)
                query = query.Include(property.Name);

            return query;
        }

        public IQueryable<DBUser> Eager(IQueryable<DBUser> query)
        {
            var navigations = Model.FindEntityType(typeof(DBUser))
                .GetDerivedTypesInclusive()
                .SelectMany(type => type.GetNavigations())
                .Distinct();

            foreach (var property in navigations)
                query = query.Include(property.Name);

            return query;
        }

        public IQueryable<BaseEntity> Set(Type entityType)
        {
            var setMethod = this.GetType().GetMethods().Where(w => w.Name == "Set").First(f => f.GetParameters().Length == 0);
            var set = setMethod.GetGenericMethodDefinition().MakeGenericMethod(entityType).Invoke(this, null) as IQueryable<BaseEntity>;
            return set;
        }

        public IQueryable<BaseEntity> GetTypedModels(string type, bool includeParents = false)
        {
            //var setName = CaseInsensitivePropertyFromName(type);
            //var set = setName.GetValue(this);

            var entityType = DataTypes.FirstOrDefault(f => f.Name.ToLower() == type.ToLower());
            var setMethod = this.GetType().GetMethods().Where(w => w.Name == "Set").First(f => f.GetParameters().Length == 0);
            var set = setMethod.GetGenericMethodDefinition().MakeGenericMethod(entityType).Invoke(this, null) as IQueryable<BaseEntity>;


            var ret = set as IQueryable<BaseEntity>;

            ret = ret.Include(s => s.AssignedTo).Include(s => s.Creator);

            if (includeParents)
            {
                ret = Eager(ret, GetDBTypeFromName(type));
            }

            if (type == typeof(DataStoreEntity).Name.ToLower())
            {
                return ret.Cast<DataStoreEntity>().Include(i => i.Values).Include(i => i.Parent);
            }
            if (type == typeof(DataStoreValue).Name.ToLower())
            {
                return ret.Cast<DataStoreValue>().Include(i => i.Values).ThenInclude(i => i.Values).Include(i => i.Parent);
            }
            ret = ret.CastReflected(set.GetType().GenericTypeArguments[0]);
            return ret;
        }

        public BaseEntity GetTypedModel(IQueryable<BaseEntity> models, string type, string id, bool includeParents = false)
        {
            return GetTypedModel(models, type, new Guid(id), includeParents);
        }

        public BaseEntity GetTypedModel(string type, string id, bool includeParents = false)
        {
            var parsedId = default(Guid);
            if(Guid.TryParse(id, out parsedId))
            {
                var models = GetTypedModels(type, includeParents);
                return GetTypedModel(models, type, parsedId, includeParents);
            }
            else
            {
                var models = GetTypedModels(type, includeParents);
                return GetTypedModelFromKey(models, type, id, includeParents);
            }
        }
        public BaseEntity GetTypedModel(IQueryable<BaseEntity> models, string type, Guid id, bool includeParents = false)
        {
            BaseEntity ret = null;
            try
            {
                try
                {
                    if (includeParents)
                    {
                        var rt = GetDBTypeFromName(type);
                        var parentTypes = rt.GetProperties().Where(w => w.PropertyType.IsSubclassOf(typeof(BaseEntity))).ToList();
                        if (parentTypes.Any())
                        {
                            foreach (var parent in parentTypes)
                            {
                                if (rt.Name == "Tenant")
                                {
                                    if (parent.Name != "Tenant")
                                    {
                                        models = models.Include(parent.Name);
                                    }
                                }
                                else
                                {
                                    models = models.Include(parent.Name);
                                }
                            }
                        }
                    }

                    if (type.ToLower() == "dynamicentity")
                    {
                        models = models = models.Include("Properties");
                    }
                }
                catch { }

                ret = models.FirstOrDefault(s => s.Id == id);
                return ret;
            }
            catch (Exception e)
            {
                var x = "";
            }
            return ret;
        }
        public BaseEntity GetTypedModelFromKey(IQueryable<BaseEntity> models, string type, string id, bool includeParents = false)
        {
            BaseEntity ret = null;
            try
            {
                try
                {
                    if (includeParents)
                    {
                        var rt = GetDBTypeFromName(type);
                        var parentTypes = rt.GetProperties().Where(w => w.PropertyType.IsSubclassOf(typeof(BaseEntity))).ToList();
                        if (parentTypes.Any())
                        {
                            foreach (var parent in parentTypes)
                            {
                                if (rt.Name == "Tenant")
                                {
                                    if (parent.Name != "Tenant")
                                    {
                                        models = models.Include(parent.Name);
                                    }
                                }
                                else
                                {
                                    models = models.Include(parent.Name);
                                }
                            }
                        }
                    }

                    if (type.ToLower() == "dynamicentity")
                    {
                        models = models = models.Include("Properties");
                    }
                }
                catch { }

                ret = models.FirstOrDefault(s => s.Key == id);
                return ret;
            }
            catch (Exception e)
            {
                var x = "";
            }
            return ret;
        }
        //probably delete this
        public BaseEntity GetTypedModel(string type, int id)
        {
            try
            {
                //var set = CaseInsensitivePropertyFromName(type).GetValue(this);

                var entityType = DataTypes.FirstOrDefault(f => f.Name.ToLower() == type.ToLower());
                var setMethod = this.GetType().GetMethods().Where(w => w.Name == "Set").First(f => f.GetParameters().Length == 0);
                var set = setMethod.GetGenericMethodDefinition().MakeGenericMethod(entityType).Invoke(this, null) as IQueryable<BaseEntity>;


                var found = set.GetType().GetMethod("Find").Invoke(set, new object[] { new object[] { id } });
                return found as BaseEntity;

            }
            catch (Exception e)
            {
                var x = "";
            }
            return null;
        }

        public BaseEntity CreateModel(string type)
        {
            var t = GetDBTypeFromName(type);
            return Activator.CreateInstance(t) as BaseEntity;
        }

        public static Type GetDBTypeFromName(string type)
        {
            try
            {
                if (type.StartsWith("d_")) { return typeof(DynamicEntity); }
                var ret =  DataTypes.FirstOrDefault(f => f.Name.ToLower() == type.ToLower());
                return ret;
            }
            catch { return null; }
        }

        public static List<Assembly> LoaddedAssemblies()
        {
            List<Assembly> listOfAssemblies = new List<Assembly>();
            var mainAsm = Assembly.GetEntryAssembly();
            listOfAssemblies.Add(mainAsm);
            listOfAssemblies.Add(InitialAssembly);

            foreach (var refAsmName in mainAsm.GetReferencedAssemblies())
            {
                var ass = Assembly.Load(refAsmName);
                listOfAssemblies.Add(ass);
            }
            foreach (var refAsmName in InitialAssembly.GetReferencedAssemblies())
            {
                var ass = Assembly.Load(refAsmName);
                listOfAssemblies.Add(ass);
            }

            return listOfAssemblies.Distinct().ToList();
        }

        static List<Type> _DataTypes;
        public static List<Type> DataTypes
        {
            get
            {
                if (_DataTypes != null) { return _DataTypes.Where(w => w != typeof(BaseEntity) && w != typeof(DBUser)).Distinct().ToList(); }
                List<Assembly> listOfAssemblies = LoaddedAssemblies();

                var entities = listOfAssemblies.SelectMany(s => s.DefinedTypes).Where(w => typeof(BaseEntity).IsAssignableFrom(w.AsType())).Select(s => s.AsType());
                _DataTypes = entities.Where(w => w != typeof(BaseEntity) && w != typeof(DBUser)).ToList();
                return _DataTypes;
            }
        }

        public static List<Type> AllTypes
        {
            get
            {
                List<Assembly> listOfAssemblies = LoaddedAssemblies();
                return listOfAssemblies.SelectMany(s => s.DefinedTypes).Select(s => s.AsType()).ToList();
            }
        }

        public static Assembly InitialAssembly { get; set; }

        //public void Remove(BaseEntity model)
        //{
        //    //Get list of child types
        //    var type = model.GetType();
        //    var props = model.GetType().GetProperties();
        //    var childLists = props.Where(w => w.PropertyType.GenericTypeArguments.Any()).Where(w => w.PropertyType.GenericTypeArguments[0].IsSubclassOf(typeof(BaseEntity)) || w.PropertyType.GenericTypeArguments[0].BaseType.IsSubclassOf(typeof(BaseEntity))).ToList();

        //    foreach (var childCollectionPropert in childLists)
        //    {
        //        this.Entry(model).Collection(childCollectionPropert.Name).Load();
        //        var collection = childCollectionPropert.GetValue(model) as IEnumerable<BaseEntity>;
        //        if(collection != null)
        //        {
        //            foreach(var child in collection)
        //            {
        //                Remove(child);
        //            }
        //        }
        //    }

        //    base.Remove(model);
        //}

        // UPDATE FUNCTION REMOVE, FIX BUG in CASE TENANT: 25-4-2025
        public void Remove(BaseEntity model)
        {
            var type = model.GetType();
            var props = type.GetProperties();

            Trace.WriteLine($"[REMOVE] Removing entity of type: {type.Name} (Id: {model.Id})");

            // Optional: log semua properti
            Trace.WriteLine("[REMOVE] All Properties:");
            foreach (var prop in props)
            {
                var isCollection = typeof(IEnumerable<BaseEntity>).IsAssignableFrom(prop.PropertyType) && prop.PropertyType != typeof(string);
                Trace.WriteLine($"  - Prop: {prop.Name}, Type: {prop.PropertyType.Name}, IsCollection: {isCollection}");
            }

            // Hapus child navigations dengan pendekatan EF yang lebih aman
            var navigations = this.Entry(model).Navigations
                .Where(n => n.Metadata.IsCollection && n.Metadata.ClrType != typeof(string))
                .ToList();

            Trace.WriteLine($"[REMOVE] Navigations Count: {navigations.Count}");
            foreach (var navigation in navigations)
            {
                try
                {
                    Trace.WriteLine($"[REMOVE] Navigating: {navigation.Metadata.Name}");

                    if (!navigation.IsLoaded)
                        navigation.Load();

                    if (navigation.CurrentValue is IEnumerable<BaseEntity> collection)
                    {
                        foreach (var child in collection)
                        {
                            Trace.WriteLine($"[REMOVE] Removing child entity: {child.GetType().Name} (Id: {child.Id})");
                            Remove(child); // rekursif hapus child entity
                        }
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"[REMOVE][WARN] Failed to process navigation '{navigation.Metadata.Name}': {ex.Message}");
                }
            }

            // Akhirnya hapus model utama
            base.Remove(model);
        }


        public void DeleteAll(IEnumerable<BaseEntity> entities)
        {
            if (!entities.Any()) { return; }
            var type = entities.First().GetType();
            var props = type.GetProperties();
            var childTypes = props.Where(w => w.PropertyType.GenericTypeArguments.Any()).Where(w => w.PropertyType.GenericTypeArguments[0].IsSubclassOf(typeof(BaseEntity)) || w.PropertyType.GenericTypeArguments[0].BaseType.IsSubclassOf(typeof(BaseEntity))).Select(s => s.PropertyType.GenericTypeArguments[0]).ToList();
            var ids = entities.Select(s => s.Id).ToList();

            foreach(var childType in childTypes)
            {
                var entity = this.Model.FindEntityType(childType);
                var scheema = entity.GetSchema();
                var childTable = entity.GetTableName();
                var parentProperty = childType.GetProperties().FirstOrDefault(w => w.PropertyType == type);
                var eprop = entity.FindProperty(parentProperty.Name + "Id");
                var columnName = eprop.GetColumnName();

                var childqiery = "DELETE FROM " + childTable + " WHERE " + columnName + " IN (" + String.Join(",", ids) + ")";
                this.Database.ExecuteSqlRaw(childqiery);
            }

            var table = this.Model.FindEntityType(type).GetTableName();
            var query = "DELETE FROM " + table + " WHERE Id in (" + String.Join(",", ids) + ")";
            this.Database.ExecuteSqlRaw(query);
        }

        /*
        public PropertyInfo CaseInsensitivePropertyFromName(string name)
        {
            var props = this.GetType().GetProperties().Where(w => w.Name.ToLower() == name.ToLower()).ToList();
            if(props.Any())
            {
                return props.First();
            }
            throw new Exception("Invalid DbSet name lookup (" + name + ")");
        }*/
        public class RelatedEntitiesAudit
        {
            public Dictionary<Type, List<BaseEntity>> Entities { get; set; } = new Dictionary<Type, List<BaseEntity>>();
        }
        public static RelatedEntitiesAudit AuditRelatedEntities(BaseDB data, BaseEntity model)
        {
            var ret = new RelatedEntitiesAudit();

            var type = model.GetType();
            var entry = data.Entry(model);
            var linksFromThisEntity = type.GetProperties().Where(w => typeof(BaseEntity).IsAssignableFrom(w.PropertyType)).ToList();
            var linksFromOtherEntities = DataTypes.SelectMany(s => s.GetProperties().Where(w => type.IsAssignableFrom(w.PropertyType))).GroupBy(g => g.DeclaringType).ToList();
            foreach (var link in linksFromThisEntity)
            {
                entry.Navigation(link.Name).Load();
            }
            foreach (var typeGroup in linksFromOtherEntities)
            {
                var groupType = typeGroup.Key;
                if(groupType != type)
                {
                    foreach (var prop in typeGroup)
                    {
                        var query = prop.Name + " != null AND " + prop.Name + ".Id == \"" + model.Id + "\"";
                        var results = data.GetTypedModels(prop.DeclaringType.Name, true).CastReflected(prop.DeclaringType).Where(query).ToList();
                        ret.Entities.Add(groupType, results);
                    }
                }
            }
            return ret;
        }
    }
}
