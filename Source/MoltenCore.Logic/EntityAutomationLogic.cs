using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.Tasks;
using MoltenCore.Utility;
using Newtonsoft.Json;
using System;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class EntityAutomationLogic
    {
        public Type Type { get; }
        public ISessionService Session { get; }
        public EntityAutomationLogic(Type type, ISessionService session)
        {
            Type = type;
            Session = session;
        }

        public EntityAutomationLogic(string type, ISessionService session)
        {
            Session = session;
            Type = BaseDB.DataTypes.First(f => f.Name == type);
        }

        public EntityAutomationLogic(BaseEntity entity, ISessionService session)
        {
            Session = session;
            Type = entity.GetType();
        }

        private async Task ProcessTrigger(BaseEntity entity, EntityAutomationTrigger.Types type)
        {
            var automations = Automations(type);
            foreach (var automation in automations)
            {
                if (CanTrigger(automation, entity))
                {
                    var logCo = DateTime.Now.AddSeconds(-15);
                    var logs = Session.Data.Set<EntityAutomationLog>().Where(w => w.Automation.Id == automation.Id && w.ModelId == entity.Id && w.Created > logCo).ToList();
                    if(!logs.Any())
                    {
                        var trigger = automation.Triggers.First(f => f.Type == type);
                        var started = DateTime.Now;
                        var log = new EntityAutomationLog() { Started = started, Trigger = trigger, Created = DateTime.Now, Creator = Session.CurrentUser, Tenant = Session.CurrentTenant, Automation = automation, ModelId = entity.Id };
                        Session.Data.Add(log);
                        Session.Data.PushChanges();
                        foreach (var action in automation.Actions)
                        {
                            await TriggerAction(action, entity);
                        }
                        var ended = DateTime.Now;
                        log.Success = true;
                        log.Duration = ended - started;
                        Session.Data.PushChanges();
                    }
                }
            }
        }

        private async Task TriggerAction(EntityAutomationAction action, BaseEntity entity)
        {
            switch (action.Type)
            {
                case EntityAutomationAction.Types.SendSMS:
                    await SendSMSAction(action, entity);
                    break;
                case EntityAutomationAction.Types.SendNotification:
                    await SendNotificationAction(action, entity);
                    break;
                case EntityAutomationAction.Types.SendEmail:
                    await SendEmailAction(action, entity);
                    break;
                case EntityAutomationAction.Types.WebHook:
                    await WebHookAction(action, entity);
                    break;
                case EntityAutomationAction.Types.GenerateTask:
                    await GenerateTaskAction(action, entity);
                    break;
                case EntityAutomationAction.Types.Function:
                    await FunctionAction(action, entity);
                    break;
            }
        }

        private async Task FunctionAction(EntityAutomationAction action, BaseEntity entity)
        {
            var t = entity.GetBaseEntityLogic();
            var method = t.GetType().GetMethod(action.EntityFunction);
            if(method != null)
            {
                try
                {
                    method.Invoke(t, new object[] { Session, entity });
                }
                catch { }
            }
        }

        private async Task SendSMSAction(EntityAutomationAction action, BaseEntity entity)
        {
            var logic = entity.Logic(Session);
            var sendees = action.EmailTo.Split(new String[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var text = action.EmailMessage;
            text = entity.MergeTags(text);
            foreach (var sendee in sendees)
            {
                //await logic.SendSMS(action.EmailTo, Session.CurrentUser, CommunicationLog.Types.Automation, text, subject);
            }
        }

        private async Task SendNotificationAction(EntityAutomationAction action, BaseEntity entity)
        {
            var toUsers = new List<DBUser>();
            switch (action.NotificationTarget)
            {
                case EntityAutomationAction.WebhookNotificationType.User:
                    if(action.NotificationUser != null)
                    {
                        toUsers.Add(action.NotificationUser);
                    }
                    break;
                case EntityAutomationAction.WebhookNotificationType.Group:
                    if(action.NotificationUserGroup != null)
                    {
                        toUsers.AddRange(RoleLogic.UsersInGroup(Session, action.NotificationUserGroup));
                    }
                    break;
                case EntityAutomationAction.WebhookNotificationType.Organisation:
                    if(action.NotificationOrganisation != null)
                    {
                        toUsers.AddRange(Session.Data.SafeUsers.Where(w => w.Org.Id == action.NotificationOrganisation.Id));
                    }
                    break;
                case EntityAutomationAction.WebhookNotificationType.Everyone:
                    toUsers.AddRange(Session.Data.SafeUsers.ToList());
                    break;
            }

            if(toUsers.Any())
            {
                foreach(var user in toUsers)
                {
                    await CoreLogic.Notifications.EntityDetails.Send(Session, entity, Session.CurrentUser, user, entity.MergeTags(action.NotificationTitle), entity.MergeTags(action.NotificationMessage));
                }

            }
        }
        private async Task WebHookAction(EntityAutomationAction action, BaseEntity entity)
        {
            
            var url = action.WebHookUrl;
            url = entity.MergeTags(url);

            var client = new HttpClient();
            var method = HttpMethod.Get;
            switch (action.WebHookRequestType)
            {
                case EntityAutomationAction.WebhookRequestTypes.GET:
                    method = HttpMethod.Get;
                    break;
                case EntityAutomationAction.WebhookRequestTypes.POST:
                    method = HttpMethod.Post;
                    break;
                case EntityAutomationAction.WebhookRequestTypes.PUT:
                    method = HttpMethod.Put;
                    break;
                case EntityAutomationAction.WebhookRequestTypes.DELETE:
                    method = HttpMethod.Delete;
                    break;
            }
            var message = new HttpRequestMessage(method, url);
            if (action.WebHookBodyType == EntityAutomationAction.WebhookBodyTypes.JsonEntity)
            {
                var json = JsonConvert.SerializeObject(entity.Logic(Session).JsonModel(true));
                message.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            }
            if (action.WebHookBodyType == EntityAutomationAction.WebhookBodyTypes.Custom)
            {
                var body = entity.MergeTags(action.WebHookRequestBody);
                message.Content = new StringContent(body, System.Text.Encoding.UTF8, action.ContentType);
            }
            var result = await client.SendAsync(message);

        }
        private async Task GenerateTaskAction(EntityAutomationAction action, BaseEntity entity)
        {
            var task = new TaskListItem() { Priority = action.TaskPriority, RequiesCompletionNote = action.TaskCompletionNote, Tenant = entity.Tenant, Creator = Session.CurrentUser, Created = DateTime.Now, LastUpdated = DateTime.Now, ModelType = entity.GetType().Name, ModelId = entity.Id, RemindType = TaskListItem.ReminderType.Process, Source = TaskListItem.TaskSource.Process };
            Session.Data.Add(task);
            task.TaskName = entity.MergeTags(action.TaskTitle);
            task.Description = entity.MergeTags(action.TaskDescription);
            if(action.TaskDueDays != null)
            {
                task.DueDate = DateTime.Now.AddDays(action.TaskDueDays.Value);
            }
            Session.Data.PushChanges();
        }

        private async Task SendEmailAction(EntityAutomationAction action, BaseEntity entity)
        {
            var logic = entity.Logic(Session);
            var sendees = action.EmailTo.Split(new String[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var text = action.EmailMessage;
            var subject = action.EmailSubject;
            text = entity.MergeTags(text);
            subject = entity.MergeTags(subject);
            foreach (var sendee in sendees)
            {
                await logic.SendEmail(sendee.Replace("[currentuser]", Session?.CurrentUser?.Email ?? ""), Session.CurrentUser, CommunicationLog.Types.Automation, text, subject);
            }
        }


        private bool CanTrigger(EntityAutomation auto, BaseEntity entity)
        {
            if (!auto.Conditions.Any()) { return true; }
            if(auto.TriggerType == EntityAutomation.TriggerTypes.All)
            {
                var canTrigger = true;
                foreach (var condition in auto.Conditions)
                {
                    var isMet = ConditionIsMet(condition, entity);
                    if (!isMet) { canTrigger = false; }
                }
                return canTrigger;
            }
            else
            {
                foreach (var condition in auto.Conditions)
                {
                    var isMet = ConditionIsMet(condition, entity);
                    if (isMet) { return true; }
                }
                return false;
            }
        }

        private bool ConditionIsMet(EntityAutomationCondition auto, BaseEntity entity)
        {
            switch (auto.Type)
            {
                case EntityAutomationCondition.Types.PropertyValue:
                    return PropertyValueConditionMet(auto, entity);
            }
            return true;
        }

        private bool PropertyValueConditionMet(EntityAutomationCondition auto, BaseEntity entity)
        {
            var property = entity.GetType().GetProperty(auto.Property ?? "ERP");
            if(property != null)
            {
                var val = property.GetValue(entity);
                switch (auto.PropertyConditionType)
                {
                    case PropertyConditionTypes.Equal:
                        return PropertyValueEqualsConditionMet(auto, val);
                    case PropertyConditionTypes.GreaterThan:
                        return PropertyValueMoreThanConditionMet(auto, val);
                    case PropertyConditionTypes.LessThan:
                        return PropertyValueLessThanConditionMet(auto, val);
                }

            }
            return false;
        }
        public bool PropertyValueMoreThanConditionMet(EntityAutomationCondition auto, object val)
        {
            if (val == null) { return auto.PropertComparisonValue == "" || auto.PropertComparisonValue == null; }
            if (val is int || val is decimal || val is float || val is long)
            {
                if (decimal.TryParse(val.ToString(), out var numVal))
                {
                    if (decimal.TryParse(auto.PropertComparisonValue.ToString(), out var autoVal))
                    {
                        return numVal > autoVal;
                    }
                }
            }
            if (val is Enum)
            {
                var numVal = ((int)val);
                if (int.TryParse(auto.PropertComparisonValue, out var autoVal))
                {
                    return numVal > autoVal;
                }
            }
            if (val is DateTime)
            {
                if (DateTime.TryParseExact(val.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var propVal))
                {
                    if (DateTime.TryParseExact(auto.PropertComparisonValue, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var autoVal))
                    {
                        return propVal > autoVal;
                    }
                }
            }
            return false;
        }
        public bool PropertyValueLessThanConditionMet(EntityAutomationCondition auto, object val)
        {
            if (val == null) { return auto.PropertComparisonValue == "" || auto.PropertComparisonValue == null; }
            if (val is int || val is decimal || val is float || val is long)
            {
                if (decimal.TryParse(val.ToString(), out var numVal))
                {
                    if (decimal.TryParse(auto.PropertComparisonValue.ToString(), out var autoVal))
                    {
                        return numVal < autoVal;
                    }
                }
            }
            if (val is Enum)
            {
                var numVal = ((int)val);
                if (int.TryParse(auto.PropertComparisonValue, out var autoVal))
                {
                    return numVal < autoVal;
                }
            }
            if (val is DateTime)
            {
                if (DateTime.TryParseExact(val.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var propVal))
                {
                    if (DateTime.TryParseExact(auto.PropertComparisonValue, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var autoVal))
                    {
                        return propVal < autoVal;
                    }
                }
            }
            return false;
        }
        public bool PropertyValueEqualsConditionMet(EntityAutomationCondition auto, object val)
        {
            if (val == null) { return auto.PropertComparisonValue == "" || auto.PropertComparisonValue == null; }
            if (val is int || val is decimal || val is float || val is long || val is string || val is Guid)
            {
                return val.ToString() == auto.PropertComparisonValue;
            }
            if (val is Enum)
            {
                var matchingVals = new string[] { val.ToString(), val.ToString().AddSpaces(), val.ToString().ToLower(), val.ToString().AddSpaces().ToLower(), ((int)val).ToString() };
                return matchingVals.Contains(val.ToString());
            }
            if (val is bool)
            {
                return val.ToString().ToLower() == auto.PropertComparisonValue?.ToLower();
            }
            if (val is DateTime)
            {
                if(DateTime.TryParseExact(val.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                {
                    if (DateTime.TryParseExact(auto.PropertComparisonValue, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                    {
                        return dt == dt2;
                    }   
                }
            }
            return false;
        }

        public bool HasAutomations()
        {
            return Session.Data.Set<EntityAutomation>().Count(w => w.ParentType == Type.Name) > 0;
        }
        public List<EntityAutomation> Automations(EntityAutomationTrigger.Types triggerType)
        {
            return Session.Data.Set<EntityAutomation>().Include(s => s.Triggers).Include(s => s.Actions).ThenInclude(s => s.NotificationUser).Include(s => s.Actions).ThenInclude(s => s.NotificationUserGroup).Include(s => s.Actions).ThenInclude(s => s.NotificationOrganisation).Include(s => s.Conditions).Where(w => w.ParentType == Type.Name && w.Status && w.Triggers.Any(a => a.Type == triggerType)).ToList();
        }
        public List<EntityAutomation> Automations()
        {
            return Session.Data.Set<EntityAutomation>().Include(s => s.Triggers).Include(s => s.Actions).ThenInclude(s => s.NotificationUser).Include(s => s.Actions).ThenInclude(s => s.NotificationUserGroup).Include(s => s.Actions).ThenInclude(s => s.NotificationOrganisation).Include(s => s.Conditions).Where(w => w.ParentType == Type.Name).ToList();
        }

        public EntityAutomation AddAutomation(string name = null)
        {
            var n = new EntityAutomation() { Name = name ?? "Untitled " + DateTime.Now.ToString("yyyy-MM-dd @ HH:mm:ss"), ParentType = Type.Name, Tenant = Session.CurrentTenant, Creator = Session.CurrentUser, Created = DateTime.Now };
            Session.Data.Add(n);
            Session.Data.PushChanges();
            return n;
        }

        public void DeleteAutomation(EntityAutomation auto)
        {
            Session.Data.Remove(auto);
            Session.Data.PushChanges();
        }

        public EntityAutomationTrigger AddTrigger(EntityAutomation auto, EntityAutomationTrigger.Types type)
        {
            var n = new EntityAutomationTrigger() { Automation = auto, Type = type, Tenant = Session.CurrentTenant, Creator = Session.CurrentUser, Created = DateTime.Now };
            Session.Data.Add(n);
            Session.Data.PushChanges();
            return n;
        }

        public EntityAutomationCondition AddCondition(EntityAutomation auto, EntityAutomationCondition.Types type)
        {
            var n = new EntityAutomationCondition() { Automation = auto, Tenant = Session.CurrentTenant, Type = type, Creator = Session.CurrentUser, Created = DateTime.Now };
            Session.Data.Add(n);
            Session.Data.PushChanges();
            return n;
        }

        public EntityAutomationAction AddAction(EntityAutomation auto, EntityAutomationAction.Types type)
        {
            var n = new EntityAutomationAction() { Automation = auto, Tenant = Session.CurrentTenant, Type = type, Creator = Session.CurrentUser, Created = DateTime.Now };
            Session.Data.Add(n);
            Session.Data.PushChanges();
            return n;
        }

        public void DeleteTrigger(EntityAutomationTrigger auto)
        {
            Session.Data.Remove(auto);
            Session.Data.PushChanges();
        }

        public void DeleteCondition(EntityAutomationCondition auto)
        {
            Session.Data.Remove(auto);
            Session.Data.PushChanges();
        }

        public void DeleteAction(EntityAutomationAction auto)
        {
            Session.Data.Remove(auto);
            Session.Data.PushChanges();
        }

        public async Task EntityCreatedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.EntityCreated);
        }

        public async Task EntityChildCreatedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.ChildAdded);
        }

        public async Task EntityChildDeletedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.ChildDeleted);
        }

        public async Task EntityChildUpdatedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.ChildUpdated);
        }

        public async Task EntityCommentedAddedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.CommentAdded);
        }

        public async Task EntityDeletedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.EntityDeleted);
        }

        public async Task EntityLikedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.Liked);
        }

        public async Task EntityUnsubscribedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.Unsubscribed);
        }

        public async Task EntitySubscribedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.Subscribed);
        }

        public async Task EntityUpdatedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.EntityUpdated);
        }

        public async Task EntityQRCodeAddedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.QRCodeAdded);
        }

        public async Task EntityProcessStageChangedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.EntityProcessStageChanged);
        }

        public async Task EntityPhotoAddedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.PhotoAdded);
        }

        public async Task EntityUnlikedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.Unliked);
        }


        public async Task EntityNoteAddedTrigger(BaseEntity entity)
        {
            await ProcessTrigger(entity, EntityAutomationTrigger.Types.NoteAdded);
        }

        public string LastRun(EntityAutomation auto)
        {
            var log = Session.Data.Set<EntityAutomationLog>().Where(w => w.Automation.Id == auto.Id).OrderByDescending(o => o.Created).FirstOrDefault();
            if (log == null) { return "Never"; }
            return log.Created.ToString("MM/dd @ HH:mm");
        }

        public string AverageDuration(EntityAutomation auto)
        {
            var set = Session.Data.Set<EntityAutomationLog>().Where(w => w.Automation.Id == auto.Id).OrderByDescending(o => o.Created).Take(100).Select(s => s.Duration).ToList();
            var total = set.Sum(s => s.TotalSeconds);
            var div = total / set.Count;
            if (div < 1) { return "> 1s"; }
            return Math.Round(div, 2) + "s";
        }

        public int TotalRuns(EntityAutomation auto)
        {
            return Session.Data.Set<EntityAutomationLog>().Count(w => w.Automation.Id == auto.Id);
        }

        public int FailedRuns(EntityAutomation auto)
        {
            return Session.Data.Set<EntityAutomationLog>().Count(w => w.Automation.Id == auto.Id && !w.Success);
        }
    }
}
