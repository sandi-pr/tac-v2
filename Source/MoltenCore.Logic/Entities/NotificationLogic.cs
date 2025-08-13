using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public static class NotificationHelper
    {
        public static CoreLogic.Notifications.NotificationDelegate GetHandler(this Notification notification)
        {
            return CoreLogic.Notifications.GetHandler(notification.Handler);
        }

        public static CoreLogic.Notifications.NotificationDelegate GetHandler(this NotificationModel notification)
        {
            return CoreLogic.Notifications.GetHandler(notification.Handler);
        }
    }

    public class NotificationLogic : BaseEntityLogic<Notification>
    {
        public NotificationLogic(Type type) : base(type) { }

        public override void Setup()
        {
            CoreLogic.Notifications.EntityDetails = CoreLogic.Notifications.RegisterHandler("EntityDetails", (model) => {
                var entity = model.Context as BaseEntity;
                var meta = entity.GetType().Meta();

                var ret = new MoltenCore.Data.SQL.Entities.System.Notification()
                {
                    Handler = CoreLogic.Notifications.EntityDetails.Identifier,
                    Creator = model.Sender,
                    AssignedTo = model.Receiver,
                    Message = model.Message,
                    Title = model.Title,
                    Icon = model.Icon?.CssClass,
                    Tenant = entity.Tenant,
                    Created = DateTime.Now,
                    LastUpdated = DateTime.Now,

                };
                ret.SetEntityData(entity);
                model.Data.Add(ret);
                model.Data.PushChanges();
                return ret;
            }, (session, notification) =>
            {
                var meta = BaseDB.DataTypes.First(f => f.Name == notification.ModelType).Meta();
                return new NotificationModel()
                {
                    AvatarUrl = notification.Creator.Avatar,
                    Handler = notification.Handler,
                    AvatarColor = notification.Creator.UserColor,
                    AvatarInitials = notification.Creator.Initials,
                    Created = notification.Creator.Created,
                    Seen = notification.Seen,
                    Text = notification.Message,
                    Title = notification.Title,
                    IconClass = notification.Icon
                };
            }, async (ui, notification) =>
            {
                var entity = ui.Session.GetModel(notification.ModelType, notification.ModelId.Value, true);
                if (entity != null)
                {
                    await ui.EntityDetails(entity);
                }
                else
                {
                    var meta = BaseDB.DataTypes.First(f => f.Name == notification.ModelType).Meta();
                    await ui.Error("Error", "This " + meta.Name + ", is no longer available to your, or has been deleted.");
                }
                return new CoreLogic.Notifications.NotificationHandlerResponse();
            });



            CoreLogic.Notifications.ProcessApproval = CoreLogic.Notifications.RegisterHandler("EntityApproval", (model) => {
                var context = model.Context as EntityApprovalNotificationContext;

                var realType = BaseDB.GetDBTypeFromName(context.EntityType);
                var logic = realType.GetBaseEntityLogic();                
                var entity = logic.GetModel(model.Data, model.Session, context.EntityId, true);
                var meta = entity.GetType().Meta();

                var ret = new MoltenCore.Data.SQL.Entities.System.Notification()
                {
                    Handler = CoreLogic.Notifications.ProcessApproval.Identifier,
                    Creator = model.Sender,
                    AssignedTo = model.Receiver,
                    Message = model.Message,
                    Title = model.Title,
                    Icon = model.Icon?.CssClass,
                    Tenant = entity.Tenant,
                    Created = DateTime.Now,
                    LastUpdated = DateTime.Now,
                    ModelPayload = JsonConvert.SerializeObject(context)
                };
                ret.SetEntityData(entity);
                model.Data.Add(ret);
                model.Data.PushChanges();
                return ret;
            }, (session, notification) =>
            {
                var meta = BaseDB.DataTypes.First(f => f.Name == notification.ModelType).Meta();
                return new NotificationModel()
                {
                    AvatarUrl = notification.Creator.Avatar,
                    Handler = notification.Handler,
                    AvatarColor = notification.Creator.UserColor,
                    AvatarInitials = notification.Creator.Initials,
                    Created = notification.Creator.Created,
                    Seen = notification.Seen,
                    Text = notification.Message,
                    Title = notification.Title,
                    IconClass = notification.Icon
                };
            }, async (ui, notification) =>
            {
                var entity = ui.Session.GetModel(notification.ModelType, notification.ModelId.Value, true);
                if (entity != null)
                {
                    var context = JsonConvert.DeserializeObject<EntityApprovalNotificationContext>(notification.ModelPayload);
                    var process = entity.GetBaseEntityLogic().ProcessDefinition();
                    var stage = process.Stages.FirstOrDefault(f => f.Key.ToString() == context.Stage);
                    if(stage == null)
                    {
                        await ui.Error("Error", "This " + entity.GetType().Meta().Name + " process stage, is no longer available.");
                    }
                    await stage.Action(ui, entity,false, ui.Session.Data.Users.FirstOrDefault(f => f.Id == context.Sender));
                }
                else
                {
                    var meta = BaseDB.DataTypes.First(f => f.Name == notification.ModelType).Meta();
                    await ui.Error("Error", "This " + meta.Name + ", is no longer available to your, or has been deleted.");
                }
                return new CoreLogic.Notifications.NotificationHandlerResponse();
            });


            CoreLogic.Notifications.EntityComment = CoreLogic.Notifications.RegisterHandler("EntityComment", (model) => {
                var entity = model.Context as BaseEntity;
                var meta = entity.GetType().Meta();

                var ret = new MoltenCore.Data.SQL.Entities.System.Notification()
                {
                    Handler = CoreLogic.Notifications.EntityComment.Identifier,
                    Creator = model.Sender,
                    AssignedTo = model.Receiver,
                    Message = model.Message,
                    Title = model.Title,
                    Icon = model.Icon?.CssClass,
                    Tenant = entity.Tenant,
                    Created = DateTime.Now,
                    LastUpdated = DateTime.Now,

                };
                ret.SetEntityData(entity);
                model.Data.Add(ret);
                model.Data.PushChanges();
                return ret;
            }, (session, notification) =>
            {
                var meta = BaseDB.DataTypes.First(f => f.Name == notification.ModelType).Meta();
                return new NotificationModel()
                {
                    AvatarUrl = notification.Creator.Avatar,
                    Handler = notification.Handler,
                    AvatarColor = notification.Creator.UserColor,
                    AvatarInitials = notification.Creator.Initials,
                    Created = notification.Creator.Created,
                    Seen = notification.Seen,
                    Text = notification.Message,
                    Title = notification.Title,
                    IconClass = notification.Icon
                };
            }, async (ui, notification) =>
            {
                var entity = ui.Session.GetModel(notification.ModelType, notification.ModelId.Value, true);
                if (entity != null)
                {
                    await ui.EntityComments(entity.Id.ToString(),entity.GetType().Name);
                }
                else
                {
                    var meta = BaseDB.DataTypes.First(f => f.Name == notification.ModelType).Meta();
                    await ui.Error("Error", "This " + meta.Name + ", is no longer available to your, or has been deleted.");
                }
                return new CoreLogic.Notifications.NotificationHandlerResponse();
            });
            base.Setup();
        }
    }
}
