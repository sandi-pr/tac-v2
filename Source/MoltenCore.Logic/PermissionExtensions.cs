using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Logic;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MoltenCore.Data.SQL.Entities.System;
using static MoltenCore.Logic.CoreLogic.TypeActions;

namespace MoltenCore.Logic
{
    public static class PermissionExtensions
    {
        static bool IsInRole(string role, ISessionService service)
        {
            if (service.CurrentUser == null) { return false; }
            return RoleLogic.IsInRole(service.CurrentUser, role);
        }

        public static bool HasViewPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ReadPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasEditPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.WritePermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasDashboardPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.DashboardPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasInstanceActionPermission(this Type obType, ISessionService session, EntityInstanceAction action)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var generalActionsPermissions = session.DataPermissions.InstanceActionPermission(obType.Name);
                var granularActionsPermissions = session.DataPermissions.InstanceActionPermission(obType.Name, action);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                var met = obType.Meta();
                var isadmin = IsInRole(adminPerm.Role, session);
                var isGeneralTypeActionsAllowed = IsInRole(generalActionsPermissions.Role, session);
                var isSpecificAllowed = IsInRole(granularActionsPermissions.Role, session);
                return isadmin || (met.GranularPermissions && isGeneralTypeActionsAllowed && isSpecificAllowed) || ((!met.GranularPermissions && isGeneralTypeActionsAllowed));
            }
            return false;
        }

        public static bool HasTypeActionPermission(this Type obType, ISessionService session, EntityInstanceAction action)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var generalActionsPermissions = session.DataPermissions.TypeActionPermission(obType.Name);
                var granularActionsPermissions = session.DataPermissions.TypeActionPermission(obType.Name, action);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                var met = obType.Meta();
                var isadmin = IsInRole(adminPerm.Role, session);
                var isGeneralTypeActionsAllowed = IsInRole(generalActionsPermissions.Role, session);
                var isSpecificAllowed = IsInRole(granularActionsPermissions.Role, session);
                return isadmin || (met.GranularPermissions && isGeneralTypeActionsAllowed && isSpecificAllowed) || ((!met.GranularPermissions && isGeneralTypeActionsAllowed));
            }
            return false;
        }

        public static bool HasProcessStagePermissionsPermissions(this Type obType, EntityProcess.Stage stage,  ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ProcessStagePermission(obType.Name, stage);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }
        
        public static bool HasProcessStageDataFilterPermissionsPermissions(this Type obType, EntityProcess.Stage stage,  ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ProcessStageDataFilterPermission(obType.Name, stage);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasAdminPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var met = obType.Meta();

                var permKey = session.DataPermissions.AdminPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasListPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ListPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasAuditPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.AuditLogPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasCommsViewPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.HasCommsViewPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasCommsSendPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.HasCommsSendPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasCommentsPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var met = obType.Meta();

                var permKey = session.DataPermissions.CommentPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasNotesPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.NotesPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasTasksPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.TasksPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasAutomationPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.AutomationPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasAttachmentsPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.AttachmentsPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasPhotosPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.PhotosPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasUserTagPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.UserTagPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasListMinePermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ListMinePermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }
        
        public static bool HasListAssignedToPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ListAssignedToPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }
        
        public static bool HasListTaggedPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ListTaggedPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasListOrgPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ListMyOrganisationPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasListDepartmentPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ListMyDepartmentPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasListTeamPermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ListMyTeamPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasCreatePermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.CreatePermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasDeletePermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.DeletePermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasArchivePermission(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.ArchivePermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasAccountingsyncPermission(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.AccountingSyncPermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasDeleteMinePermissions(this Type obType, ISessionService session)
        {
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var permKey = session.DataPermissions.DeleteMinePermission(obType.Name);
                var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            return false;
        }

        public static bool HasViewPermissions(this PropertyInfo prop, ISessionService session)
        {
            var obType = prop.ReflectedType;
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var met = obType.Meta();

                if (met.GranularPermissions)
                {
                    var permKey = session.DataPermissions.ReadPropertyPermission(obType.Name, prop.Name);
                    var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                    return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
                }
                else
                {
                    var permKey = session.DataPermissions.ReadPermission(obType.Name);
                    var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                    return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
                }
            }
            return true;
        }

        public static bool HasWritePermission(this PropertyInfo prop, ISessionService session)
        {
            var obType = prop.ReflectedType;
            if (obType.IsSubclassOf(typeof(BaseEntity)))
            {
                var met = obType.Meta();
                if (met.GranularPermissions)
                {
                    var permKey = session.DataPermissions.WritePropertyPermission(obType.Name, prop.Name);
                    var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                    return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
                }
                else
                {
                    var permKey = session.DataPermissions.WritePermission(obType.Name);
                    var adminPerm = session.DataPermissions.AdminPermission(obType.Name);
                    return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
                }
            }
            return true;
        }

        ///Dynamics
        ///
        public static bool HasViewPermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.ReadPermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasEditPermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.WritePermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasDashboardPermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.DashboardPermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasAdminPermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.AdminPermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasListPermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.ListPermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasAuditPermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.AuditLogPermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasCommentsPermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.CommentPermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasListMinePermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.ListMinePermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasCreatePermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.CreatePermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasDeletePermissions(this DynamicDefinition obType, ISessionService session)
        {

            var permKey = session.DataPermissions.DeletePermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasDeleteMinePermissions(this DynamicDefinition obType, ISessionService session)
        {
            var permKey = session.DataPermissions.DeleteMinePermission(obType);
            var adminPerm = session.DataPermissions.AdminPermission(obType);
            return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
        }

        public static bool HasViewPermissions(this DynamicPropertyDefinition prop, ISessionService session)
        {
            var obType = prop.Parent.Definition;
            if (prop.Parent.Definition.GranularPermissions)
            {
                var permKey = session.DataPermissions.ReadPropertyPermissionDynamic(obType, prop);
                var adminPerm = session.DataPermissions.AdminPermission(obType);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            else
            {
                var permKey = session.DataPermissions.ReadPermission(obType);
                var adminPerm = session.DataPermissions.AdminPermission(obType);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
        }

        public static bool HasWritePermission(this DynamicPropertyDefinition prop, ISessionService session)
        {
            var obType = prop.Parent.Definition;
            if (prop.Parent.Definition.GranularPermissions)
            {
                var permKey = session.DataPermissions.WritePropertyPermission(obType, prop);
                var adminPerm = session.DataPermissions.AdminPermission(obType);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
            else
            {
                var permKey = session.DataPermissions.WritePermission(obType);
                var adminPerm = session.DataPermissions.AdminPermission(obType);
                return IsInRole(adminPerm.Role, session) || IsInRole(permKey.Role, session);
            }
        }

        public static bool HasAddPermission(this MoltenCore.Data.SQL.Entities.System.Dictionary dic, ISessionService session)
        {
            var dickey = session.DataPermissions.AdminPermission(typeof(Dictionary).Name);
            var dicitemkey = session.DataPermissions.AdminPermission(typeof(DictionaryItem).Name);
            var permKey = session.DataPermissions.DictionaryAddPermission(dic);
            var adminPerm = session.DataPermissions.DictionaryAdminPermission(dic);
            var modPerm = session.DataPermissions.DictionaryModPermission(dic);
            return IsInRole(adminPerm.Role, session) || IsInRole(modPerm.Role, session) || IsInRole(permKey.Role, session)|| IsInRole(dickey.Role, session)|| IsInRole(dicitemkey.Role, session);
        }
        ///

        public static bool IsEditable(this PropertyInfo prop, ISessionService session)
        {
            var obType = prop.ReflectedType;
            if (obType.BaseType == typeof(BaseEntity))
            {
                
            }
            if (prop.GetSetMethod() == null)
            {
                return false;
            }
            if (prop.GetCustomAttribute(typeof(ReadOnly)) != null) { return false; }
            if (prop.GetCustomAttribute(typeof(System.ComponentModel.ReadOnlyAttribute)) != null) { return false; }
            return true;
        }

        public static bool IsReadOnly(this PropertyInfo prop)
        {
            if (!prop.CanWrite) { return false; }
            if (prop.GetCustomAttribute(typeof(ReadOnly)) != null) { return true; }
            return false;
        }

        public static bool HasReadOnlyConditions(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(ConditionalReadOnly)) != null) { return true; }
            return false;
        }

        public static bool MeetsConditionalReadOnlyConditions(this PropertyInfo prop, ISessionService session, object model)
        {
            var roc = prop.GetCustomAttribute(typeof(ConditionalReadOnly)) as ConditionalReadOnly;
            if (roc == null) { return false; }
            var i = Activator.CreateInstance(roc.Type) as IConditionalReadOnly;
            return i.IsReadOnly(session, model);
        }

        public static bool IsHidden(this PropertyInfo prop, ISessionService session, object model)
        {
            var hidden = false;
            var roc = prop.GetCustomAttribute(typeof(ConditionalHide)) as ConditionalHide;
            if (roc != null)
            {
                var i = Activator.CreateInstance(roc.Type) as IConditionalHide;
                hidden =  i.IsHidden(session, model);
            }
            if(!hidden && typeof(BaseEntity).IsAssignableFrom(model.GetType()))
            {
                var slogic = model.GetType().GetBaseEntityLogic();
                hidden = slogic.PropertyIsHiden(session, model as BaseEntity, prop.Name);
            }

            return hidden;
        }
    }
}
