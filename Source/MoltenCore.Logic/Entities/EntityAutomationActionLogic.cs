using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class EntityAutomationActionLogic : BaseEntityLogic<EntityAutomationAction>
    {
        public EntityAutomationActionLogic(Type type) : base(type) { }

        public override List<ListItem> GetDropdownDataSource(ISessionService session, BaseEntity entity, string property)
        {
            var action = entity as EntityAutomationAction;
            if (property == nameof(EntityAutomationAction.EntityFunction))
            {
                var t = BaseDB.DataTypes.First(f => f.Name == action.Automation.ParentType);
                return t.GetBaseEntityLogic().AvailableFunctions().Select(s => new ListItem(s.Name, s.MethodName, s.Icon)).ToList();
            }
            return base.GetDropdownDataSource(session, entity, property);
        }

        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            var action = entity as EntityAutomationAction;
            var group = typeof(EntityAutomationAction).GetProperty(propertyName).Meta().Group;

            if (action.Type == EntityAutomationAction.Types.SendEmail && group != "Send Email") { return true; }
            if (action.Type == EntityAutomationAction.Types.SendSMS && group != "Send SMS") { return true; }
            if (action.Type == EntityAutomationAction.Types.SendNotification && group != "Send Notification") { return true; }
            if (action.Type == EntityAutomationAction.Types.WebHook && group != "Web Hook") { return true; }
            if (action.Type == EntityAutomationAction.Types.GenerateTask && group != "Generate Task") { return true; }
            if (action.Type == EntityAutomationAction.Types.Function && group != "Function") { return true; }

            if (action.Type == EntityAutomationAction.Types.WebHook)
            {
                if (propertyName == nameof(action.WebHookRequestBody) && action.WebHookBodyType != EntityAutomationAction.WebhookBodyTypes.Custom) { return true; }
                if (propertyName == nameof(action.ContentType) && action.WebHookBodyType != EntityAutomationAction.WebhookBodyTypes.Custom) { return true; }
                if (propertyName == nameof(action.WebHookBodyType) && action.WebHookRequestType == EntityAutomationAction.WebhookRequestTypes.GET) { return true; }
                if (propertyName == nameof(action.WebHookBodyType) && action.WebHookRequestType == EntityAutomationAction.WebhookRequestTypes.DELETE) { return true; }
            }
            if (action.Type == EntityAutomationAction.Types.SendNotification)
            {
                if (propertyName == nameof(action.NotificationOrganisation) && action.NotificationTarget != EntityAutomationAction.WebhookNotificationType.Organisation) { return true; }
                if (propertyName == nameof(action.NotificationUserGroup) && action.NotificationTarget != EntityAutomationAction.WebhookNotificationType.Group) { return true; }
                if (propertyName == nameof(action.NotificationUser) && action.NotificationTarget != EntityAutomationAction.WebhookNotificationType.User) { return true; }
            }
            if (action.Type == EntityAutomationAction.Types.Function)
            {
                
            }

            return base.PropertyIsHiden(session, entity, propertyName);
        }
    }
}
