using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class DBPermission 
    {
        public string Role { get; set; }
        public Type Object { get; set; }
        public PermissionType Type { get; set; }
        public string Group { get; set; }
        public string Name { get; set; }
        public PropertyInfo Property { get; set; }
        public bool DynamicEntity => Object == typeof(DynamicEntity);
        public Guid DynamicEntityId { get; set; }
        public Guid DynamicPropertyId { get; set; }
        public string DynamicEntityName { get; set; }
        public string DynamicPropertyName { get; set; }
        public string Description { get; set; } = "Description needed!!";

        public string GroupedDisplayName()
        {
            if (Group.ToLower().Contains("edit"))
            {
                return Name.Replace("Edit ", "");
            }
            if (Group.ToLower().Contains("viewing"))
            {
                return Name.Replace("View ", "");
            }
            return Name;
        }

        public override string ToString()
        {
            return Role ?? "ERROR";
        }

        public string ShortName
        {
            get
            {
                return Role.Replace(Object.Name.ToUpper() + "_", "").Replace("_", " ");
            }
        }

        public Guid DictionaryId { get; set; }
        public string DictionaryName { get; set; }

        public enum PermissionType
        {
            View,
            Edit,
            List,
            Admin,
            Delete,
            UserTagging,
            Audit,
            Create,
            Comment,
            Dictionary,
            Comms,
            Action,
            Process,
            Note,
            Photos,
            Sync,
            Archive
        }
    }
    public class DBPermissionLogic
    {
        BaseDB db;
        ISessionService session;
        public DBPermissionLogic(ISessionService session)
        {
            this.db = session.Data;
            this.session = session;
        }
        public List<DBPermission> AvailablePermissions()
        {
            var types = BaseDB.DataTypes;
            var ret = new List<DBPermission>();

            foreach (var type in types.Where(w => w.BaseType == typeof(BaseEntity)))
            {
                ret.AddRange(AvailableEntityPermissions(type.Name));
            }

            foreach (var de in db.Set<DynamicDefinition>().Include(s => s.Sections).ThenInclude(s => s.Fields))
            {
                ret.AddRange(AvailableDynamicEntityPermissions(de));
            }
            ret.AddRange(DictionaryPermissions(db));
            return ret.OrderBy(o => o.Role).ToList();
        }

        public List<DBPermission> DictionaryPermissions(BaseDB db)
        {
            var perms = new List<DBPermission>();
            foreach (var dic in db.Set <Data.SQL.Entities.System.Dictionary>().ToList())
            {
                perms.Add(DictionaryAddPermission(dic));
                perms.Add(DictionaryEditPermission(dic));
                perms.Add(DictionaryDeletePermission(dic));
                perms.Add(DictionaryAdminPermission(dic));
                perms.Add(DictionaryModPermission(dic));
            }
            return perms;
        }

        public List<DBPermission> AvailableEntityPermissions(string type)
        {
            var perms = new List<DBPermission>() {
                ReadPermission(type),
                WritePermission(type),
                CreatePermission(type),
                 DashboardPermission(type),
                DeleteMinePermission(type),
                DeletePermission(type),
                ListMinePermission(type),
                ListAssignedToPermission(type),
                ListTaggedPermission(type),
                ListPermission(type),
                AdminPermission(type),
                ExportPermission(type),
                ImportPermission(type),
                AuditLogPermission(type),
                AutomationPermission(type),
                 AttachmentsPermission(type),
                 TasksPermission(type),
                ListMyOrganisationPermission(type),
                ListMyTeamPermission(type),
                ApiPermission(type),
                PhotosPermission(type),
                  UserTagPermission(type),
                TypeActionPermission(type),
                InstanceActionPermission(type),
                DocumentsPermission(type),
                ListMyDepartmentPermission(type),

                CommentPermission(type)
            };
            var actualType = BaseDB.GetDBTypeFromName(type);
            if (actualType.GetInterface("IAccountingEntity") != null) { perms.Add(AccountingSyncPermission(type)); }
            var meta = actualType.Meta();

            if (meta.GranularPermissions)
            {
                var props = actualType.GetProperties().Where(w => w.DeclaringType == actualType || w.DeclaringType == typeof(BaseEntity)).Where(w => w.CanWrite);
                foreach (var prop in props.Where(w => w.Name != "Id" || w.Name != "Meta" || w.Name != "Tennant" || w.Name != "Key"))
                {
                    perms.Add(ReadPropertyPermission(type, prop.Name));
                    perms.Add(WritePropertyPermission(type, prop.Name));
                }
                var instanceActions = CoreLogic.TypeActions.InstanceLevelActions(actualType);
                var typeActions = CoreLogic.TypeActions.TypeLevelActions(actualType);
                foreach (var action in instanceActions)
                {
                    perms.Add(InstanceActionPermission(type, action.Action));
                }
                foreach (var action in typeActions)
                {
                    perms.Add(TypeActionPermission(type, action.Action));
                }
            }

            var process = actualType.GetBaseEntityLogic().ProcessDefinition();
            if(process != null)
            {
                foreach(var step in process.Stages)
                {
                    perms.Add(ProcessStagePermission(type, step));
                    perms.Add(ProcessStageDataFilterPermission(type, step));
                }
            }


            return perms;
        }

        public List<DBPermission> AvailableDynamicEntityPermissions(DynamicDefinition type)
        {
            var perms = new List<DBPermission>() {
                ReadPermission(type),
                WritePermission(type),
                CreatePermission(type),
                 DashboardPermission(type),
                DeleteMinePermission(type),
                DeletePermission(type),
                ListMinePermission(type),
                ListPermission(type),
                AdminPermission(type),
                ExportPermission(type),
                ImportPermission(type),
                AuditLogPermission(type),

                 AttachmentsPermission(type),

                ListMyDepartmentPermission(type),
                 ListMyOrganisationPermission(type),
                ListMyTeamPermission(type),
                ApiPermission(type),
                PhotosPermission(type),
                DocumentsPermission(type),

                CommentPermission(type)
            };

            if (type.GranularPermissions)
            {
                var props = type.Sections.SelectMany(s => s.Fields).Where(w => !w.IsReadOnly);
                foreach (var prop in props)
                {
                    perms.Add(ReadPropertyPermissionDynamic(type, prop));
                    perms.Add(WritePropertyPermission(type, prop));
                }
            }

            return perms;
        }

        public DBPermission InstanceActionPermission(string type, CoreLogic.TypeActions.EntityInstanceAction action)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = (actualType.Name.ToUpper() + "_instance_action_" + action._name).ToUpper(),
                Object = actualType,
                Group = "Instance Actions",
                Description = action.Description,
                Name = action._name,
                Type = DBPermission.PermissionType.Action
            };
        }

        public DBPermission TypeActionPermission(string type, CoreLogic.TypeActions.EntityInstanceAction action)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = (actualType.Name.ToUpper() + "_type_action_" + action._name).ToUpper(),
                Object = actualType,
                Group = "Type Actions",
                Description = action.Description,
                Name = action._name,
                Type = DBPermission.PermissionType.Action
            };
        }

        public DBPermission DictionaryAddPermission(Data.SQL.Entities.System.Dictionary dic)
        {
            return new DBPermission()
            {
                Role = "DICTIONARY_" + dic.Id.ToString().ToUpper() + "_add".ToUpper(),
                Object = typeof(Data.SQL.Entities.System.Dictionary),
                DictionaryId = dic.Id,
                DictionaryName = dic.Name,
                Description = "Allows the user to add new entries to the " + dic.Name + " dictionary.",
                Group = "Dictionary Permissions",
                Name = "Add Entry",
                Type = DBPermission.PermissionType.Dictionary
            };
        }

        public DBPermission DictionaryEditPermission(Data.SQL.Entities.System.Dictionary dic)
        {
            return new DBPermission()
            {
                Role = "DICTIONARY_" + dic.Id.ToString().ToUpper() + "_edit".ToUpper(),
                Object = typeof(Data.SQL.Entities.System.Dictionary),
                DictionaryId = dic.Id,
                DictionaryName = dic.Name,
                Description = "Allows the user to edit existing entries in the " + dic.Name + " dictionary.",
                Group = "Dictionary Permissions",
                Name = "Edit Entry",
                Type = DBPermission.PermissionType.Dictionary
            };
        }

        public DBPermission DictionaryDeletePermission(Data.SQL.Entities.System.Dictionary dic)
        {
            return new DBPermission()
            {
                Role = "DICTIONARY_" + dic.Id.ToString().ToUpper() + "_delete".ToUpper(),
                Object = typeof(Data.SQL.Entities.System.Dictionary),
                DictionaryId = dic.Id,
                DictionaryName = dic.Name,
                Description = "Allows the user to delete existing entries in the " + dic.Name + " dictionary.",
                Group = "Dictionary Permissions",
                Name = "Delete Entry",
                Type = DBPermission.PermissionType.Dictionary
            };
        }

        public DBPermission DictionaryAdminPermission(Data.SQL.Entities.System.Dictionary dic)
        {
            return new DBPermission()
            {
                Role = "DICTIONARY_" + dic.Id.ToString().ToUpper() + "_admin".ToUpper(),
                Object = typeof(Data.SQL.Entities.System.Dictionary),
                DictionaryId = dic.Id,
                DictionaryName = dic.Name,
                Description = "Allows full access to entry management and advanced settings for the " + dic.Name + " dictionary.",
                Group = "Dictionary Permissions",
                Name = "Admin",
                Type = DBPermission.PermissionType.Dictionary
            };
        }

        public DBPermission DictionaryModPermission(Data.SQL.Entities.System.Dictionary dic)
        {
            return new DBPermission()
            {
                Role = "DICTIONARY_" + dic.Id.ToString().ToUpper() + "_moderator".ToUpper(),
                Object = typeof(Data.SQL.Entities.System.Dictionary),
                DictionaryId = dic.Id,
                DictionaryName = dic.Name,
                Description = "Allows full access to all entry management features for the " + dic.Name + " dictionary.",
                Group = "Dictionary Permissions",
                Name = "Moderator",
                Type = DBPermission.PermissionType.Dictionary
            };
        }


        public DBPermission ReadPropertyPermission(string type, string prop)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            //var property = actualType.GetProperty(prop);
            Console.WriteLine($"Mengecek property duplikat di type: {actualType.FullName}");

            var properties = BaseDB.GetDBTypeFromName(type).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy);

            var grouped = properties
                .GroupBy(p => p.Name)
                .Where(g => g.Count() > 1)
                .ToList();

            if (!grouped.Any())
            {
                Console.WriteLine("Tidak ditemukan property duplikat.");
            }
            else
            {
                Console.WriteLine($"Ditemukan {grouped.Count} property duplikat:");
                foreach (var group in grouped)
                {
                    Console.WriteLine($"- Property Name: {group.Key}");
                    foreach (var p in group)
                    {
                        Console.WriteLine($"  * Didefinisikan di: {p.DeclaringType.FullName}");
                    }
                }
            }
            var property = actualType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                         .FirstOrDefault(p => p.Name == prop);

            if (property == null)
                throw new Exception($"Property '{prop}' not found on type '{type}'.");

            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_" + prop.ToUpper() + "_read".ToUpper(),
                Object = actualType,
                Property = property,
                Description = "Allows the user to view the " + property.Meta().DisplayName + " property on tables, forms and detail screens.",
                Group = "Viewing Properties",
                Name = "View " + property.Name.AddSpaces(),
                Type = DBPermission.PermissionType.View
            };
        }

        public DBPermission ReadPropertyPermissionDynamic(DynamicDefinition type, DynamicPropertyDefinition prop)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_" + prop.Id.ToString().ToUpper() + "_read".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicPropertyName = prop.Name,
                DynamicPropertyId = prop.Id,
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Viewing Properties",
                Description = "Allows the user to view the " + prop.DisplayName + " property on tables, forms and detail screens.",
                Name = "View " + prop.DisplayName.AddSpaces(),
                Type = DBPermission.PermissionType.View
            };
        }

 

        public DBPermission WritePropertyPermission(string type, string prop)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            var property = actualType.GetProperty(prop);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_" + prop.ToUpper() + "_write".ToUpper(),
                Object = actualType,
                Property = property,
                Group = "Editing Properties",
                Description = "Allows the user to make changes to the " + property.Meta().DisplayName + " property using forms and editors.",
                Name = "Edit " + property.Name.AddSpaces(),
                Type = DBPermission.PermissionType.Edit
            };
        }

        public DBPermission WritePropertyPermission(DynamicDefinition type, DynamicPropertyDefinition prop)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_" + prop.Id.ToString().ToUpper() + "_write".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicPropertyName = prop.Name,
                DynamicPropertyId = prop.Id,
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Editing Properties",
                Description = "Allows the user to make changes to the " + prop.DisplayName + " property using forms and editors.",
                Name = "Edit " + prop.DisplayName.AddSpaces(),
                Type = DBPermission.PermissionType.Edit
            };
        }

        public DBPermission AdminPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_admin".ToUpper(),
                Object = actualType,
                Group = "Administration",
                Name = "Admin",
                Description = "Allows the user to use all features of the  " + actualType.Meta().Name + " entity including changing settings and preferences.",
                Type = DBPermission.PermissionType.Admin
            };
        }

        public DBPermission TasksPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_tasks".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Tasks",
                Description = "Allows the user to view and manage tasks on " + actualType.Meta().Plural + ".",
                Type = DBPermission.PermissionType.Admin
            };
        }

        public DBPermission AutomationPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_automation".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Automation",
                Description = "Allows the user to view and manage automations on " + actualType.Meta().Plural + ".",
                Type = DBPermission.PermissionType.Admin
            };
        }

        public DBPermission AdminPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_admin".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Administration",
                Description = "Allows the user to use all features of the  " + type.Name + " entity including changing settings and preferences.",
                Name = "Admin",
                Type = DBPermission.PermissionType.Admin
            };
        }

        public DBPermission AttachmentsPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_attachments".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Attachments",
                Description = "Allows the user to use the attachments features for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }

        public DBPermission AttachmentsPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_attachments".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "Attachments",
                Description = "Allows the user to use the attachments features for " + type.Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }

        public DBPermission UserTagPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_user_tag".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "User Tagging",
                Description = "Allows the user to use the user tagging features for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }
        public DBPermission PhotosPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_photos".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Photos",
                Description = "Allows the user to use the photos features for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.Photos
            };
        }

        public DBPermission InstanceActionPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_instance_actions".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Instance Actions",
                Description = "Allows the user to use the instance actions for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.Action
            };
        }
        public DBPermission TypeActionPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_type_actions".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Type Actions",
                Description = "Allows the user to use the type actions for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.Action
            };
        }

        public DBPermission PhotosPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_photos".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "Photos",
                Description = "Allows the user to use the photos features for " + type.Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }


        public DBPermission DocumentsPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_documents".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Documents",
                Description = "Allows the user to use the documents features for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }

        public DBPermission DocumentsPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_documents".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "Documents",
                Description = "Allows the user to use the documents features for " + type.Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }

        public DBPermission ApiPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_api_access".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "API Access",
                Description = "Allows the user to make use of mobile apps connected via the api for " + actualType.Meta().Plural + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }

        public DBPermission ApiPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_documents".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "API Access",
                Description = "Allows the user to make use of mobile apps connected via the api for " + type.Plural + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }




        public DBPermission ExportPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_export".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Exporting",
                Description = "Allows the user to use the export features for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }

        public DBPermission ExportPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_export".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "Exporting",
                Description = "Allows the user to use the export features for " + type.Name + ".",
                Type = DBPermission.PermissionType.UserTagging
            };
        }

        public DBPermission ImportPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_import".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Importing",
                Description = "Allows the user to use the import features for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.Audit
            };
        }

        public DBPermission ImportPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_import".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "Importing",
                Description = "Allows the user to use the import features for " + type.Name + ".",
                Type = DBPermission.PermissionType.Audit
            };
        }

        public DBPermission AuditLogPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_audit".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Audit Log",
                Description = "Allows the user to use audit logs for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.Audit
            };
        }

        public DBPermission HasCommsViewPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_comms".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Communication Log",
                Description = "Allows the user to view communication logs for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.Comms
            };
        }

        public DBPermission HasCommsSendPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_send_comms".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Communicate",
                Description = "Allows the user to send communications for " + actualType.Meta().Name + ".",
                Type = DBPermission.PermissionType.Comms
            };
        }

        public DBPermission AuditLogPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_view_audit".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "Audit Log",
                Description = "Allows the user to use audit logs for " + type.Name + ".",
                Type = DBPermission.PermissionType.Audit
            };
        }

        public DBPermission CommentPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_comments".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Comments",
                Description = "Allows the user to comment and view comments on " + actualType.Meta().Plural + ".",
                Type = DBPermission.PermissionType.Comment
            };
        }

        public DBPermission ArchivePermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_archive".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Archive",
                Description = "Allows the user to archive " + actualType.Meta().Plural + ".",
                Type = DBPermission.PermissionType.Archive
            };
        }

        public DBPermission NotesPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_notes".ToUpper(),
                Object = actualType,
                Group = "Core Features",
                Name = "Notes",
                Description = "Allows the user to add notes on " + actualType.Meta().Plural + ".",
                Type = DBPermission.PermissionType.Note
            };
        }

        public DBPermission CommentPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_comments".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Core Features",
                Name = "Comments",
                Description = "Allows the user to comment and view comments on " + type.Plural + ".",
                Type = DBPermission.PermissionType.Comment
            };
        }

        public DBPermission ReadPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view".ToUpper(),
                Object = actualType,
                Group = "Data Access",
                Name = "View Details",
                Description = "Allows general access to viewing " + actualType.Meta().Plural + ", individual properties will require extra permissions if granular permissions is enabled.",
                Type = DBPermission.PermissionType.View
            };
        }

        public DBPermission ReadPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_view".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Access",
                Name = "View Details",
                Description = "Allows general access to viewing " + type.Plural + ", individual properties will require extra permissions if granular permissions is enabled.",
                Type = DBPermission.PermissionType.View
            };
        }

        public DBPermission WritePermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_edit".ToUpper(),
                Object = actualType,
                Group = "Data Access",
                Name = "Edit Details",
                Description = "Allows general access for editing " + actualType.Meta().Plural + ", individual properties will require extra permissions if granular permissions is enabled.",
                Type = DBPermission.PermissionType.Edit
            };
        }

        public DBPermission WritePermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_edit".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Access",
                Name = "Edit Details",
                Description = "Allows general access for editing " + type.Plural + ", individual properties will require extra permissions if granular permissions is enabled.",
                Type = DBPermission.PermissionType.Edit
            };
        }

        public DBPermission AccountingSyncPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_accounting_sync".ToUpper(),
                Object = actualType,
                Group = "Administration",
                Name = "Accounting Sync",
                Description = "Allows the user to sync any " + actualType.Meta().Name + " with the active accounting system.",
                Type = DBPermission.PermissionType.Sync
            };
        }

        public DBPermission DeletePermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_delete".ToUpper(),
                Object = actualType,
                Group = "Administration",
                Name = "Delete All",
                Description = "Allows the user to delete any " + actualType.Meta().Name + " from the database.",
                Type = DBPermission.PermissionType.Delete
            };
        }

        public DBPermission DeletePermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_delete".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Administration",
                Name = "Delete All",
                Description = "Allows the user to delete any " + type.Name + " from the database.",
                Type = DBPermission.PermissionType.Delete
            };
        }

        public DBPermission CreatePermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_create".ToUpper(),
                Object = actualType,
                Group = "Data Access",
                Name = "Create",
                Description = "Allows the user to add " + actualType.Meta().Plural + " to the database.",
                Type = DBPermission.PermissionType.Create
            };
        }

        public DBPermission CreatePermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_create".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Access",
                Name = "Create",
                Description = "Allows the user to add " + type.Plural + " to the database.",
                Type = DBPermission.PermissionType.Create
            };
        }

        public DBPermission DashboardPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_dashboard".ToUpper(),
                Object = actualType,
                Group = "Data Access",
                Name = "Dashboard",
                Description = "Allows the to view the " + actualType.Meta().Name + " dashboard screen.",
                Type = DBPermission.PermissionType.Create
            };
        }

        public DBPermission DashboardPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_dashboard".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Access",
                Name = "Dashboard",
                Description = "Allows the to view the " + type.Name + " dashboard screen.",
                Type = DBPermission.PermissionType.Create
            };
        }


        public DBPermission DeleteMinePermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_delete_mine".ToUpper(),
                Object = actualType,
                Group = "Administration",
                Name = "Delete Created",
                Description = "Allows the user to delete " + actualType.Meta().Plural + " that they created from the database.",
                Type = DBPermission.PermissionType.Delete
            };
        }

        public DBPermission DeleteMinePermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_delete_mine".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Administration",
                Name = "Delete Created",
                Description = "Allows the user to delete " + type.Plural + " that they created from the database.",
                Type = DBPermission.PermissionType.Delete
            };
        }

        public DBPermission ListMinePermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_mine".ToUpper(),
                Object = actualType,
                Group = "Data Restrictions",
                Name = "My Created",
                Description = "Limits user access to only " + actualType.Meta().Plural + " created by them in the database.",
                Type = DBPermission.PermissionType.List
            };
        }
        
        public DBPermission ListTaggedPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_tagged".ToUpper(),
                Object = actualType,
                Group = "Data Restrictions",
                Name = "My Tagged",
                Description = "Limits user access to only " + actualType.Meta().Plural + " which the user has been tagged on via the people tab.",
                Type = DBPermission.PermissionType.List
            };
        }
        
        public DBPermission ListAssignedToPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_assigned".ToUpper(),
                Object = actualType,
                Group = "Data Restrictions",
                Name = "My Assigned",
                Description = "Limits user access to only " + actualType.Meta().Plural + " assigned to them in the database.",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListMinePermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_view_mine".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Restrictions",
                Name = "My Created",
                Description = "Limits user access to only " + type.Plural + " created by them in the database.",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListMyOrganisationPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_my_org".ToUpper(),
                Object = actualType,
                Group = "Data Restrictions",
                Name = "My Organisation",
                Description = "Limits user access to only " + actualType.Meta().Plural + " created by users in the same organisation.",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListMyOrganisationPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_view_my_org".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Restrictions",
                Name = "My Organisation",
                Description = "Limits user access to only " + type.Plural + " created by users in the same organisation.",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ProcessStagePermission(string type, EntityProcess.Stage stage)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = (actualType.Name.ToUpper() + "_process_" + stage.Process.Name.Replace(" ","_") + "_" + stage.Key.ToString().Replace(" ", "_")).ToUpper(),
                Object = actualType,
                Group = stage.Process.Name,
                Name = stage.Name,
                Description = "Allows the user to progress to the " + stage.Name + " process stage.",
                Type = DBPermission.PermissionType.Process
            };
        }
        
        public DBPermission ProcessStageDataFilterPermission(string type, EntityProcess.Stage stage)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = (actualType.Name.ToUpper() + "_process_filter_" + stage.Process.Name.Replace(" ","_") + "_" + stage.Key.ToString().Replace(" ", "_")).ToUpper(),
                Object = actualType,
                Group = stage.Process.Name + " Filters",
                Name = stage.Name,
                Description = "Allows the user to view " + actualType.Meta().Plural + " in the"  + stage.Name + " process stage.",
                Type = DBPermission.PermissionType.Process
            };
        }

        public DBPermission ListMyDepartmentPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_my_department".ToUpper(),
                Object = actualType,
                Group = "Data Restrictions",
                Name = "My Department",
                Description = "Limits user access to only " + actualType.Meta().Plural + " created by users in the same department of their organisation.",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListMyDepartmentPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_view_my_department".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Restrictions",
                Name = "My Department",
                Description = "Limits user access to only " + type.Plural + " created by users in the same department of their organisation.",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListMyTeamPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_view_my_team".ToUpper(),
                Object = actualType,
                Group = "Data Restrictions",
                Name = "My Team",
                Description = "Limits user access to only " + actualType.Meta().Plural + " created by users in the same team (Peers and direct subordinates).",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListMyTeamPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_view_my_team".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Restrictions",
                Name = "My Team",
                Description = "Limits user access to only " + type.Plural + " created by users in the same team (Peers and direct subordinates).",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListPermission(string type)
        {
            var actualType = BaseDB.GetDBTypeFromName(type);
            return new DBPermission()
            {
                Role = actualType.Name.ToUpper() + "_list_all".ToUpper(),
                Object = actualType,
                Group = "Data Access",
                Name = "List All",
                Description = "Allows access to " + actualType.Meta().Plural + " created by anyone in the database.",
                Type = DBPermission.PermissionType.List
            };
        }

        public DBPermission ListPermission(DynamicDefinition type)
        {
            return new DBPermission()
            {
                Role = "d_" + type.Id.ToString().ToUpper() + "_list_all".ToUpper(),
                Object = typeof(DynamicEntity),
                DynamicEntityId = type.Id,
                DynamicEntityName = type.Name,
                Group = "Data Access",
                Name = "List All",
                Description = "Allows access to " + type.Plural + " created by anyone in the database.",
                Type = DBPermission.PermissionType.List
            };
        }
    }
}
