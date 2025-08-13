using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Data;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static MoltenCore.Data.DTO.SearchResult;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Utility.Communication;
using MoltenCore.Data.DTO;
using Newtonsoft.Json;
using MoltenCore.Web.UI;
using System.Threading;
using System.Dynamic;
using MoltenCore.Data.SQL.Entities.Tasks;
using System.Diagnostics;

namespace MoltenCore.Logic
{
    public class EntityLogic
    {
        BaseEntity Entity;
        ISessionService Session;
        BaseDB Data
        {
            get
            {
                return Session?.Data;
            }
        }
        DBUser CurrentUser
        {
            get
            {
                return Session?.CurrentUser;
            }
        }

        public EntityLogic(BaseEntity entity, ISessionService session)
        {
            Entity = entity;
            Session = session;
        }



        public string Url
        {
            get
            {
                return Entity.GetBaseEntityLogic().Url(Session, Entity);
            }
        }

        public string QRCodeUrl()
        {
            return Entity.GetBaseEntityLogic().QRCodeUrl(Session, Entity);
        }

        public string SearchResultTitle
        {
            get
            {
                return Entity.GetBaseEntityLogic().Name(Entity);
            }
        }

        public Type EntityType
        {
            get { return Entity?.GetType(); }
        }

        public TypeMeta Meta
        {
            get { return EntityType?.Meta(); }
        }

        public List<ResultDataEntry> SearchResultDescription
        {
            get
            {
                return Entity.GetBaseEntityLogic().SearchResultDescription(Session, Entity);
            }
        }

        public string CreateFormFields
        {
            get
            {
                return Entity.GetBaseEntityLogic().CreateFormFields(Session, Entity);
            }
        }

        public string ListingFormFields
        {
            get
            {
                return Entity.GetBaseEntityLogic().ListFormFields(Session, Entity);
            }
        }

        public string InfoFormFields
        {
            get
            {
                return Entity.GetBaseEntityLogic().InfoFormFields(Session, Entity);
            }
        }

        public string EditFormFields
        {
            get
            {
                return Entity.GetBaseEntityLogic().EditFormFields(Session, Entity);
            }
        }

        public IQueryable<AuditLog> Logs()
        {
            return Data.Set<AuditLog>().Where(w => w.ModelId == Entity.Id);
        }

        public IQueryable<Like> Likes()
        {
            if (Entity is Comment)
            {
                return Data.Set<Like>().Where(w => w.Comment.Id == Entity.Id);
            }
            return Data.Set<Like>().Where(w => w.ModelId == Entity.Id);
        }
        public void UpdateModel(ExpandoObject data)
        {
            UpdateModel(data, false);
        }

        public void UpdateModel(ExpandoObject data, bool throwOnMismatch = false)
        {
            var t = Entity.GetType();
            foreach(var key in data)
            {
                var prop = t.GetProperty(key.Key);
                if (prop != null)
                {
                    if (prop.HasWritePermission(Session) && prop.CanWrite)//  && prop.GetCustomAttribute<ReadOnly>() == null&& !Entity.GetBaseEntityLogic().IsReadOnly(Session,Entity))
                    {
                        var valueToSet = key.Value?.ToString();
                        if (key.Value is ExpandoObject && (key.Value as ExpandoObject).Any(a => a.Key == "Id"))
                        {
                            valueToSet = (key.Value as ExpandoObject).First(a => a.Key == "Id").Value?.ToString();
                            if (valueToSet != null)
                            {
                                var find = Session.GetModel(prop.PropertyType.Name, new Guid(valueToSet));
                                prop.SetValue(Entity,find);
                            }
                        }
                        else
                        {
                            Entity.SetPropertyValueFromString(prop.Name, key.Value?.ToString());
                        }
                    }
                    else
                    {
                        if (prop.CanWrite)
                        {
                            if (throwOnMismatch)
                            {
                                throw new Exception("Permission denied for property: " + prop.Name);
                            }
                        }
                    }
                }
                else
                {
                    if (throwOnMismatch)
                    {
                        throw new Exception("Invalid property: " + key.Key);
                    }
                }
            }
        }
        
        public void UpdateModel2(ExpandoObject data, bool throwOnMismatch = false)
        {
            var t = Entity.GetType();
            foreach(var key in data)
            {
                var prop = t.GetProperty(key.Key);
                if (prop != null)
                {
                    if (prop.CanWrite)
                    {
                        var valueToSet = key.Value?.ToString();
                        if (key.Value is ExpandoObject && (key.Value as ExpandoObject).Any(a => a.Key == "Id"))
                        {
                            valueToSet = (key.Value as ExpandoObject).First(a => a.Key == "Id").Value?.ToString();
                        }
                        
                        Entity.SetPropertyValueFromString(prop.Name, key.Value?.ToString());
                    }
                    else
                    {
                        if (prop.CanWrite)
                        {
                            if (throwOnMismatch)
                            {
                                throw new Exception("Permission denied for property: " + prop.Name);
                            }
                        }
                    }
                }
                else
                {
                    if (throwOnMismatch)
                    {
                        throw new Exception("Invalid property: " + key.Key);
                    }
                }
            }
        }

        public IQueryable<Comment> Comments()
        {
            return Data.Set<Comment>().Where(w => w.ModelId == Entity.Id);
        }




        public List<TaggedUser> TaggedUsers()
        {
            using(var ctx = Session.NewContext())
            {
                return ctx.Set<TaggedUser>().AsNoTracking().Where(w => w.ModelId == Entity.Id).ToList();
            }

        }

        public int TaggedUsersCount()
        {
            using (var db = Session.NewContext())
            {
                return db.Set<TaggedUser>().Count(w => w.ModelId == Entity.Id);
            }
        }

        public int TasksCount()
        {
            using (var db = Session.NewContext())
            {
                return db.Set<TaskListItem>().Count(w => w.ModelId == Entity.Id && !w.Complete && !w.Deleted);
            }
        }

        public IQueryable<Note> Notes()
        {
            return Data.Set<Note>().Where(w => w.ModelId == Entity.Id);
        }

        public int NotesCount()
        {
            using (var db = Session.NewContext())
            {
                return db.Set<Note>().Count(w => w.ModelId == Entity.Id);
            }
        }

        public int CommentsCount()
        {
            using (var db = Session.NewContext())
            {
                return db.Set<Comment>().Count(w => w.ModelId == Entity.Id);
            }
        }

        public List<ImageAttachment> Images()
        {
            using(var db = Session.NewContext())
            {
                return Entity.GetBaseEntityLogic().GetImages(db, Entity).ToList();
            }
        }

        public int ImagesCount()
        {
            using (var db = Session.NewContext())
            {
                return Entity.GetBaseEntityLogic().GetImagesCount(db, Entity);
            }
        }

        public IEnumerable<PropertyInfo> GetNavigationLists()
        {
            var props = Entity.GetType().GetProperties();
            var childProps = props.Where(w => w.PropertyType.GenericTypeArguments.Any()).Where(w => w.PropertyType.GenericTypeArguments[0].IsSubclassOf(typeof(BaseEntity)) || w.PropertyType.GenericTypeArguments[0].BaseType.IsSubclassOf(typeof(BaseEntity))).ToList();
            // var types = childProps.Select(s => s.PropertyType.GenericTypeArguments[0]).ToList();
            return childProps;
        }

        public IEnumerable<PropertyInfo> GetNavigationModels()
        {
            //UPDATE: 30-4-2025
            // Fix Bug Property not found ex: Tenant.Tenant
            var entityType = Session.Data.Model.FindEntityType(Entity.GetType());
            if (entityType == null) return Enumerable.Empty<PropertyInfo>();

            var navNames = entityType.GetNavigations().Select(n => n.Name).ToHashSet();
            var props = Entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            return props.Where(p => navNames.Contains(p.Name));

            //var props = Entity.GetType().GetProperties();
            //var childProps = props.Where(w => typeof(BaseEntity).IsAssignableFrom(w.PropertyType)).ToList();
            //// var types = childProps.Select(s => s.PropertyType.GenericTypeArguments[0]).ToList();
            //return childProps;
        }

        public IQueryable<Attachment> Attachments()
        {
            return Data.Set<Attachment>().Where(w => w.ModelId == Entity.Id);
        }

        public int AttachmentsCount()
        {
            using(var db = Session.NewContext())
            {
                return db.Set<Attachment>().Count(w => w.ModelId == Entity.Id);
            }
        }

        public IQueryable<AdditionalReference> AdditionalReferences()
        {
            return Data.Set<AdditionalReference>().Where(w => w.ModelId == Entity.Id);
        }

        public object ReferenceReport()
        {
            var report = BaseDB.AuditRelatedEntities(Session.Data, Entity);
            var ret = new ExpandoObject() as IDictionary<string, Object>;
            foreach(var item in report.Entities.OrderBy(o => o.Key.Name))
            {
                ret[item.Key.Name] = item.Value.Count();
            }
            return ret;
        }

        public object JsonModel(bool ignorePerrmisions = false, bool hideNulls = false, string properties = "*", bool hideMetaData = false, bool onlyProperties = false)
        {
            var fields = properties.Split(',').Select(s => s.ToLower()).ToList();
            var ret = new ExpandoObject() as IDictionary<string, Object>;
            var props = Entity.GetType().GetProperties();

            foreach (var prop in props.Where(w => !w.PropertyType.Name.Contains(".List")).OrderBy(o => o.Name))
            {
                if (properties == "*" || fields.Contains(prop.Name.ToLower()))
                {
                    if (ignorePerrmisions || prop.HasViewPermissions(Session))
                    {
                        if (prop.DeclaringType != typeof(BaseEntity))
                        {
                            var val = prop.GetValue(Entity);
                            if (val != null)
                            {
                                if (val is BaseEntity)
                                {
                                    var e = new ExpandoObject() as IDictionary<string, Object>;
                                    ret[prop.Name] = e;
                                    e["Id"] = (val as BaseEntity).Id;
                                    e["Type"] = val.GetType().Name;
                                    e["Description"] = (val as BaseEntity).ToString();
                                }
                                else if (val is DBUser)
                                {
                                    var e = new ExpandoObject() as IDictionary<string, Object>;
                                    ret[prop.Name] = e;
                                    e["Id"] = new Guid((val as DBUser).Id);
                                    e["Name"] = (val as DBUser).DisplayName;
                                }
                                else if (val is DateTime)
                                {
                                    ret[prop.Name] = ((DateTime)val).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else if (val is UploadedImage)
                                {
                                    var iVal = ((UploadedImage)val).FilePath;
                                    if (iVal != null) { iVal = Session.ConvertToWebPath(iVal); }
                                    ret[prop.Name] = iVal;
                                    iVal = ((UploadedImage)val).ThumbnailFilePath;
                                    if (iVal != null) { iVal = Session.ConvertToWebPath(iVal); }
                                    ret[prop.Name + "Thumbnail"] = iVal;
                                }
                                else if (val is UploadedFile)
                                {
                                    var iVal = ((UploadedFile)val).FilePath;
                                    if (iVal != null) { iVal = Session.ConvertToWebPath(iVal); }
                                    ret[prop.Name] = iVal;
                                }
                                else if (val is int || val is int? || val is decimal || val is decimal? || val is double || val is double? || val is float || val is float? || val is bool || val is bool? || val is long || val is long?)
                                {
                                    ret[prop.Name] = val;
                                }
                                else
                                {
                                    ret[prop.Name] = val.ToString();
                                }
                            }
                            else
                            {
                                if (!hideNulls)
                                {
                                    ret[prop.Name] = null;
                                }
                            }
                        }
                    }
                }
            }

            if (!onlyProperties)
            {
                ret["Id"] = Entity.Id;

                if(!hideMetaData)
                {
                    var meta = new ExpandoObject() as IDictionary<string, Object>;
                    ret["Meta"] = meta;

                    meta["Key"] = Entity.Key;
                    meta["Ref"] = Entity.Ref;
                    meta["Version"] = Entity.Meta?.Version;
                    meta["EntityType"] = Entity.GetType().Name;
                    meta["Created"] = Entity.Created.ToString("yyyy-MM-dd HH:mm");
                    meta["LastUpdated"] = Entity.LastUpdated?.ToString("yyyy-MM-dd HH:mm");

                    if (Entity.Tenant != null)
                    {
                        var tenant = new ExpandoObject() as IDictionary<string, Object>;
                        meta["Tenant"] = tenant;
                        tenant["Id"] = Entity.Tenant?.Id;
                        tenant["Description"] = Entity.Tenant?.Name;
                    }
                    else
                    {
                        meta["Tenant"] = null;
                    }

                    if (Entity.Creator != null)
                    {
                        var creator = new ExpandoObject() as IDictionary<string, Object>;
                        meta["Creator"] = creator;
                        creator["Id"] = new Guid(Entity.Creator.Id);
                        creator["Name"] = Entity.Creator.DisplayName;
                    }
                    else
                    {
                        meta["Creator"] = null;
                    }

                    if (Entity.AssignedTo != null)
                    {
                        var assigned = new ExpandoObject() as IDictionary<string, Object>;
                        meta["AssignedTo"] = assigned;
                        assigned["Id"] = new Guid(Entity.AssignedTo.Id);
                        assigned["Name"] = Entity.AssignedTo.DisplayName;
                    }
                }

            }

            
            return ret as dynamic;
        }

        public int AdditionalReferencesCount()
        {
            return Data.Set<AdditionalReference>().Count(w => w.ModelId == Entity.Id);
        }

        public IQueryable<Bookmark> Bookmarks()
        {
            return Data.Set<Bookmark>().Where(w => w.ModelType == Entity.GetType().Name && w.ModelId == Entity.Id);
        }

        public IQueryable<Rating> Ratings()
        {
            return Data.Set<Rating>().Where(w => w.ModelType == Entity.GetType().Name && w.ModelId == Entity.Id);
        }

        public async Task<bool> Like(bool save = true)
        {
            var liked = Likes().FirstOrDefault(f => f.Creator.Id == CurrentUser.Id);
            if (liked != null)
            {
                Data.Remove(liked);
                if (save) { await Session.SaveChangesAsync(); }
                var automationLogic = new EntityAutomationLogic(Entity, Session);
                if (automationLogic.HasAutomations())
                {
                    var finished = false;
                    Task.Run(async delegate {
                        try
                        {
                            await automationLogic.EntityUnlikedTrigger(Entity);
                        }
                        catch (Exception e)
                        {

                        }
                        finished = true;
                    });
                    while (!finished)
                    {
                        System.Threading.Thread.Sleep(1);
                    }
                }
                return false;
            }
            else
            {
                liked = new Like() { ModelId = Entity.Id, ModelType = Entity.GetType().Name };
                if (Entity is Comment)
                {
                    liked.Comment = Entity as Comment;
                    await Notify("Like", CurrentUser.DisplayName + " has liked your comment", WebIcon.Duotone.thumbsup, Entity.Creator);
                }
                Data.Add(liked);
                if (save) { await Session.SaveChangesAsync(); }
                var automationLogic = new EntityAutomationLogic(Entity, Session);
                if (automationLogic.HasAutomations())
                {
                    var finished = false;
                    Task.Run(async delegate {
                        try
                        {
                            await automationLogic.EntityLikedTrigger(Entity);
                        }
                        catch (Exception e)
                        {

                        }
                        finished = true;
                    });
                    while (!finished)
                    {
                        System.Threading.Thread.Sleep(1);
                    }
                }
                return true;
            }
        }

        public bool IsSubscribedToNotifications()
        {
            return NotififiableUsers(Session.NewContext()).Where(w => w.Creator.Id == CurrentUser.Id).Any();
        }

        public IQueryable<NotificationPreference> NotififiableUsers(BaseDB data = null)
        {
            if (data == null) { data = Data; }
            return data.Set<NotificationPreference>().Where(w => w.ModelType == Entity.GetType().Name && w.ModelId == Entity.Id);
        }

        public async Task<bool> ToggleNotifications(bool save = true)
        {
            var pref = NotififiableUsers().FirstOrDefault(f => f.Creator.Id == CurrentUser.Id);
            if (pref != null)
            {
                Data.Set<NotificationPreference>().Remove(pref);
                if (save) { await Session.SaveChangesAsync(); }
                var automationLogic = new EntityAutomationLogic(Entity, Session);
                if (automationLogic.HasAutomations())
                {
                    var finished = false;
                    Task.Run(async delegate {
                        try
                        {
                            await automationLogic.EntityUnsubscribedTrigger(Entity);
                        }
                        catch (Exception e)
                        {

                        }
                        finished = true;
                    });
                    while (!finished)
                    {
                        System.Threading.Thread.Sleep(1);
                    }
                }
                return false;
            }
            else
            {
                pref = new NotificationPreference() { ModelId = Entity.Id, ModelType = Entity.GetType().Name };
                Data.Set<NotificationPreference>().Add(pref);
                if (save) { await Session.SaveChangesAsync(); }
                var automationLogic = new EntityAutomationLogic(Entity, Session);
                if (automationLogic.HasAutomations())
                {
                    var finished = false;
                    Task.Run(async delegate {
                        try
                        {
                            await automationLogic.EntitySubscribedTrigger(Entity);
                        }
                        catch (Exception e)
                        {

                        }
                        finished = true;
                    });
                    while (!finished)
                    {
                        System.Threading.Thread.Sleep(1);
                    }
                }
                return true;
            }
        }



        public bool Bookmark(bool save = true)
        {
            var bookmark = Bookmarks().FirstOrDefault(f => f.Creator.Id == CurrentUser.Id);
            if (bookmark != null)
            {
                Data.Remove(bookmark);
                if (save) { Session.SaveChanges(); }
                return false;
            }
            else
            {
                bookmark = new Bookmark() { ModelId = Entity.Id, ModelType = Entity.GetType().Name };
                Data.Add(bookmark);
                if (save) { Session.SaveChanges(); }
                return true;
            }
        }

        public bool Rate(int value, bool save = true)
        {
            var rating = Ratings().FirstOrDefault(f => f.Creator.Id == CurrentUser.Id);
            if (rating != null)
            {
                rating.Value = value;
                if (save) { Session.SaveChanges(); }
                return false;
            }
            else
            {
                rating = new Rating() { ModelId = Entity.Id, ModelType = Entity.GetType().Name, Value = value };
                Data.Set<Rating>().Add(rating);
                if (save) { Session.SaveChanges(); }
                return true;
            }
        }

        public async Task<bool> AddQRCode(string code)
        {
            ComplexQRModel complex = null;
            try
            {
                complex = JsonConvert.DeserializeObject<ComplexQRModel>(code);
                if (complex.Id != default(Guid) && complex.Id != null && complex.Generic == true)
                {
                    code = complex.Id.Value.ToString();
                }
            }
            catch { }

            var matches = Session.Data.Set<AdditionalReference>().Where(f => f.Reference == code).ToList();
            if (matches.Any())
            {
                return false;
            }

            var codeEnt = new AdditionalReference()
            {
                ModelType = Entity.GetType().Name,
                ModelId = Entity.Id,
                Reference = code
            };
            Session.Data.Set<AdditionalReference>().Add(codeEnt);
            Session.SaveChanges();
            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityQRCodeAddedTrigger(Entity);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
            return true;
        }

        public async Task<ImageAttachment> AddPhoto(byte[] data, string filename)
        {
            var photo = new ImageAttachment() { ModelId = Entity.Id, ModelType = Entity.GetType().Name, Image = new Data.SQL.Entities.Owned.UploadedImage() };
            var tmp = System.IO.Path.GetTempFileName();
            System.IO.File.WriteAllBytes(tmp, data);
            photo.Image.WriteFile(tmp, filename, Session.WebUploadPath, null);
            System.IO.File.Delete(tmp);
            Session.Data.Add(photo);
            Session.SaveChanges();
            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityPhotoAddedTrigger(Entity);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
            OnUpdateOrCreate();
            OnSave();
            return photo;
        }

        public async Task<ProcessLog> GetCurrentProcessStage()
        {
            var log = Session.Data.Set<ProcessLog>().Where(w => w.ModelId == Entity.Id).OrderBy(o => o.Created).ToList().LastOrDefault();
            return log;
        }

        public async Task SetNewProcessStage(EntityProcess.Stage stage)
        {
            try { Entity.GetType().GetProperty(stage.Process.ProcessFlagProperty).SetValue(Entity, stage.Key); } catch { }
            var existing = await GetCurrentProcessStage();
            if (existing != null)
            {
                existing.Finished = DateTime.Now;
                //existing.Duration = existing.Finished - existing.Started;
                existing.StageDuration = existing.Finished - existing.Started;
                existing.IsCompleted = true;
            }
            else
            {
                existing = new ProcessLog() { ModelId = Entity.Id, ModelName = Entity.GetType().Name, Started = Entity.Created, StepName = stage.Process.Stages.First().Name, Created = Entity.Created };
                existing.Finished = DateTime.Now;
                //existing.Duration = existing.Finished - existing.Started;
                existing.StageDuration = existing.Finished - existing.Started;
                existing.IsCompleted = true;
                Session.Data.Add(existing);
            }

            var log = new ProcessLog() { ModelId = Entity.Id, ModelName = Entity.GetType().Name, Started = DateTime.Now, StepName = stage.Name };
            Session.Data.Add(log);
            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityProcessStageChangedTrigger(Entity);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
        }

        public async Task<Comment> Comment(string message)
        {
            return await Comment(message, null);
        }

        public async Task<TaggedUser> TagUser(DBUser user)
        {
            using(var ctx = Session.NewContext())
            {
                var tid = user.Tenant.Id;
                var taggedUser = new TaggedUser() { Tenant = ctx.Set<Tenant>().IgnoreQueryFilters().FirstOrDefault(f => f.Id == tid), ModelId = Entity.Id, ModelType = EntityType.Name, UserId = user.Id };
                ctx.Add(taggedUser);
                ctx.PushChanges();
                return taggedUser;
            }
        }

        public async Task UnTagUser(DBUser user)
        {
            using (var ctx = Session.NewContext())
            {
                var taggedUser = ctx.Set<TaggedUser>().FirstOrDefault(f => f.UserId == user.Id && f.ModelId == Entity.Id);
                if (taggedUser != null)
                {
                    ctx.Remove(taggedUser);
                    ctx.PushChanges();
                }
            }
        }

        public async Task UnTagUser(TaggedUser tagged)
        {
            using (var ctx = Session.NewContext())
            {
                var taggedUser = ctx.Set<TaggedUser>().FirstOrDefault(f => f.Id == tagged.Id);
                if (taggedUser != null)
                {
                    ctx.Remove(taggedUser);
                    ctx.PushChanges();
                }
            }
        }

        public void NoteAdded(Note note)
        {
            Entity.GetBaseEntityLogic().OnNoteAdded(Session, note, Entity);
            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityNoteAddedTrigger(Entity);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
            OnUpdateOrCreate();
        }

        public List<string> GetUserMentions(string text)
        {
            try
            {
                var ids = Utility.Html.GetAttributeValues("data-user-id", text);
                return ids;
            }
            catch { return new List<string>(); }
        }

        public async Task<Comment> Comment(string message, DBUser author, string externalAuthor = null, string externalAuthorTitle = null, string externalId = null)
        {
            Session.Data.Entry(Entity).Reload();
            var type = Entity.GetType();
            var meta = type.Meta();
            var realParent = Entity;
            if (author == null) { author = Session.CurrentUser; }
            var comment = new Comment() { ModelId = Entity.Id, Tenant = Entity.Tenant, ModelType = Entity.GetType().Name, Message = message, Creator = author, ExternalAuthor = externalAuthor, ExternalAuthorTitle = externalAuthorTitle, Key = externalId };
            if (Entity is Comment)
            {
                comment.Parent = Entity as Comment;
            }
            Data.Add(comment);
            if (CurrentUser != null)
            {
                if (Entity is Comment)
                {
                    (Entity as Comment).LastReply = DateTime.Now;
                    var parent = Session.GetModel((Entity as Comment).ModelType, (Entity as Comment).ModelId.ToString());
                    realParent = parent;
                    var parentLogic = parent.Logic(Session);
                    var who = "a";
                    CommentNotify(parent, comment);
                   // await parentLogic.Notify("Comment Reply", CurrentUser.DisplayName + " has replied to " + who + " comment on " + meta.Name + " " + Entity.ToString(), WebIcon.Duotone.comments);
                }
                else
                {
                    // await Notify("New Comment", CurrentUser.DisplayName + " has commented on " + meta.Name + " <b>" + Entity.ToString() + "</b>", WebIcon.Duotone.comments);
                    CommentNotify(Entity, comment);
                }
            }

            await Session.SaveChangesAsync();

            realParent.GetBaseEntityLogic().OnCommentAdded(Session, realParent, comment);
            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityCommentedAddedTrigger(realParent);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
            return comment;
        }

        public void CommentNotify(BaseEntity masterEntity, Comment comment)
        {
            Trace.WriteLine("CommentNotify : pre 1");
            Task.Run(async delegate
            {
                Trace.WriteLine("CommentNotify : pre 2");
                using (var db = Session.NewContext())
                {
                    Trace.WriteLine("CommentNotify");
                    var users = new List<string>();

                    // Creator
                    users.Add(masterEntity.Creator.Id);
                    Trace.WriteLine($"[DEBUG] Creator Added: {masterEntity.Creator.Id}");

                    // Other commenters
                    var otherusers = db.Set<Comment>()
                        .Where(w => (w.ModelType == masterEntity.GetType().Name && w.ModelId == masterEntity.Id) ||
                                    (w.Parent.ModelType == masterEntity.GetType().Name && w.Parent.ModelId == masterEntity.Id))
                        .Select(s => s.Creator.Id);

                    users.AddRange(otherusers.Distinct());
                    Trace.WriteLine($"[DEBUG] Other Commenters Added: {string.Join(", ", otherusers.Distinct())}");

                    // Any assigned users
                    var people = masterEntity.Logic(Session).TaggedUsers().Select(s => s.UserId).ToList();
                    users.AddRange(people.Distinct());
                    Trace.WriteLine($"[DEBUG] Tagged Users Added: {string.Join(", ", people.Distinct())}");

                    // Any subscribers
                    var subs = masterEntity.Logic(Session).NotififiableUsers(db).Select(s => s.Creator.Id).ToList();
                    users.AddRange(subs.Distinct());
                    Trace.WriteLine($"[DEBUG] Notifiable Users Added: {string.Join(", ", subs.Distinct())}");

                    // Ignore poster
                    users = users.Where(w => w != comment.Creator.Id).ToList();
                    Trace.WriteLine($"[DEBUG] Users After Removing Poster ({comment.Creator.Id}): {string.Join(", ", users)}");

                    // Mentions
                    var mentions = GetUserMentions(comment.Message);
                    users.AddRange(mentions.Distinct());
                    Trace.WriteLine($"[DEBUG] Mentions Added: {string.Join(", ", mentions.Distinct())}");

                    // Remove duplicates
                    users = users.Distinct().ToList();
                    Trace.WriteLine($"[DEBUG] Final Users List (After Deduplication): {string.Join(", ", users)}");

                    // Fetch entity with Creator and Tenant included
                    var e = db.Set(masterEntity.GetType())
                        .Include(s => s.Creator)
                        .Include(s => s.Tenant)
                        .FirstOrDefault(f => f.Id == masterEntity.Id);

                    var userList = db.Users.Where(w => users.Contains(w.Id)).ToList();
                    Trace.WriteLine($"[DEBUG] Final User List From DB: {string.Join(", ", userList.Select(u => u.Id))}");

                    var sender = db.Users.FirstOrDefault(f => f.Id == comment.Creator.Id);
                    Trace.WriteLine($"[DEBUG] Sender: {sender?.Id ?? "NULL"} - {sender?.DisplayName ?? "Unknown"}");

                    foreach (var user in userList)
                    {
                        var msg = $"{sender.DisplayName} has commented on {e}";
                        if (mentions.Contains(user.Id))
                        {
                            msg = $"{sender.DisplayName} mentioned you in a comment on {e}";
                        }

                        Trace.WriteLine($"[DEBUG] Sending Notification To: {user.Id} - {msg}");

                        await CoreLogic.Notifications.EntityComment.Send(
                            Session, e, sender, user, "New Comment", msg, WebIcon.Duotone.comment,
                            new Guid[] { masterEntity.Id, comment.Id }, db
                        );

                        Trace.WriteLine($"[DEBUG] Notification Sent To: {user.Id}");
                    }
                }
            });
        }

        public async Task<bool> Delete(bool save = true)
        {
            try
            {
                if (Entity is Comment)
                {
                    var c = Entity as Comment;
                    BaseEntity parent = null;
                    if (c.Parent != null)
                    {
                        parent = Session.GetModel(c.Parent.ModelType, c.Parent.ModelId);
                    }
                    else
                    {
                        parent = Session.GetModel(c.ModelType, c.ModelId);
                    }
                    parent.GetBaseEntityLogic().OnCommentDeleted(Session, parent, c);
                }

            }
            catch { }
            try
            {
                var debug = Entity;
                var debug1 = Entity.GetType().Name;
                var debug2 = Entity.Id;
                var debug3 = Entity.GetType().Meta().SoftDelete;

                System.Diagnostics.Trace.WriteLine($"DEBUGING[0]: {debug}");
                System.Diagnostics.Trace.WriteLine($"DEBUGING[1]: {debug1}");
                System.Diagnostics.Trace.WriteLine($"DEBUGING[2]: {debug2}");
                System.Diagnostics.Trace.WriteLine($"DEBUGING[3]: {debug3}");

                if (Entity.GetType().Meta().SoftDelete)
                {
                    System.Diagnostics.Trace.WriteLine("DEBUGING[4]: is SoftDelete");
                    Entity.IsDeleted = true;
                    if (save)
                    {

                        Session.Data.PushChanges();
                    }
                }
                else
                {
                    System.Diagnostics.Trace.WriteLine("DEBUGING[4]: is not SoftDelete");
                    Data.Remove(Entity);
                    if (save)
                    {
                        Session.SaveChanges();
                    }
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.WriteLine("Crashed during delete " + Entity.GetType().Name + " - " + Entity.Id + " --- " + e.Message+" --- "+ (e.InnerException?.Message ??"") + "-" + (e.InnerException?.StackTrace ?? "") + " --- " + e.StackTrace);
                return false;
            }
            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityDeletedTrigger(Entity);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
            return true;
        }



        public void BeforeCreate()
        {
            Entity.GetBaseEntityLogic().BeforeCreate(Session, Entity);
            //InvokeMethod(nameof(BeforeCreate), new object[] { Session });
        }

        //UPDATE: 9-8-2025, new function to prevent null reference exceptions and add async support by Nur Cholis
        public async Task OnAfterChildCreatedAsync(BaseEntity entity)
        {
            if (entity == null)
            {
                Console.WriteLine("Parameter 'entity' null saat OnAfterChildCreated.");
                return;
            }

            if (Entity == null)
            {
                Console.WriteLine("'Entity' null saat OnAfterChildCreated.");
                return;
            }

            if (Session == null)
            {
                Console.WriteLine("'Session' null saat OnAfterChildCreated.");
                return;
            }

            var logic = Entity.GetBaseEntityLogic();
            if (logic == null)
            {
                Console.WriteLine("Entity.GetBaseEntityLogic() menghasilkan null.");
                return;
            }

            logic.OnAfterChildCreated(Session, Entity, entity);
            OnAfterChildUpdatedOrCreated(entity);

            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                try
                {
                    await automationLogic.EntityChildCreatedTrigger(Entity);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error di EntityChildCreatedTrigger: {e}");
                }
            }
        }

        public async Task OnAfterChildUpdatedAsync(BaseEntity entity)
        {
            if (entity == null)
            {
                Console.WriteLine("Parameter 'entity' null saat OnAfterChildUpdated.");
                return;
            }

            if (Entity == null)
            {
                Console.WriteLine("'Entity' null saat OnAfterChildUpdated.");
                return;
            }

            if (Session == null)
            {
                Console.WriteLine("'Session' null saat OnAfterChildUpdated.");
                return;
            }

            var logic = Entity.GetBaseEntityLogic();
            if (logic == null)
            {
                Console.WriteLine("Entity.GetBaseEntityLogic() menghasilkan null.");
                return;
            }

            logic.OnAfterChildUpdated(Session, Entity, entity);
            OnAfterChildUpdatedOrCreated(entity);

            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                try
                {
                    await automationLogic.EntityChildUpdatedTrigger(Entity);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error di EntityChildUpdatedTrigger: {e}");
                }
            }
        }

        public async Task OnAfterChildDeletedAsync(BaseEntity entity)
        {
            if (entity == null)
            {
                Console.WriteLine("Parameter 'entity' null saat OnAfterChildDeleted.");
                return;
            }

            if (Entity == null)
            {
                Console.WriteLine("'Entity' null saat OnAfterChildDeleted.");
                return;
            }

            if (Session == null)
            {
                Console.WriteLine("'Session' null saat OnAfterChildDeleted.");
                return;
            }

            var logic = Entity.GetBaseEntityLogic();
            if (logic == null)
            {
                Console.WriteLine("Entity.GetBaseEntityLogic() menghasilkan null.");
                return;
            }

            logic.OnAfterChildDeleted(Session, Entity, entity);

            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                try
                {
                    await automationLogic.EntityChildDeletedTrigger(Entity);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error di EntityChildDeletedTrigger: {e}");
                }
            }
        }


        //UPDATE: 9-8-2025, add logic check to prevent null reference exceptions by Nur Cholis
        public void OnAfterChildCreated(BaseEntity entity)
        {
            if (entity == null)
            {
                Console.WriteLine("Parameter 'entity' null saat OnAfterChildCreated.");
                return;
            }

            if (Entity == null)
            {
                Console.WriteLine("'Entity' null saat OnAfterChildCreated.");
                return;
            }

            if (Session == null)
            {
                Console.WriteLine("'Session' null saat OnAfterChildCreated.");
                return;
            }

            var logic = Entity.GetBaseEntityLogic();
            if (logic == null)
            {
                Console.WriteLine("Entity.GetBaseEntityLogic() menghasilkan null.");
                return;
            }

            logic.OnAfterChildCreated(Session, Entity, entity);
            OnAfterChildUpdatedOrCreated(entity);

            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate
                {
                    try
                    {
                        await automationLogic.EntityChildCreatedTrigger(Entity);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Error di EntityChildCreatedTrigger: {e}");
                    }
                    finished = true;
                });

                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
        }

        //UPDATE: 9-8-2025, add logic check to prevent null reference exceptions by Nur Cholis
        public void OnAfterChildUpdated(BaseEntity entity)
        {
            if (entity == null)
            {
                Console.WriteLine("Parameter 'entity' null saat OnAfterChildUpdated dijalankan.");
                return;
            }

            if (Entity == null)
            {
                Console.WriteLine("'Entity' property null di OnAfterChildUpdated.");
                return;
            }

            if (Session == null)
            {
                Console.WriteLine("'Session' null di OnAfterChildUpdated.");
                return;
            }

            var logic = Entity.GetBaseEntityLogic();
            if (logic == null)
            {
                Console.WriteLine("GetBaseEntityLogic() mengembalikan null.");
                return;
            }

            logic.OnAfterChildUpdated(Session, Entity, entity);
            OnAfterChildUpdatedOrCreated(entity);

            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityChildUpdatedTrigger(Entity);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Error saat menjalankan EntityChildUpdatedTrigger");
                    }
                    finished = true;
                });

                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
        }

        public void CopyImage(ImageAttachment photo, BaseEntity parent, bool save)
        {
            var newImage = new ImageAttachment()
            {
                ModelId = parent.Id,
                ModelType = parent.GetType().Name,
                Image = new UploadedImage() { }
            };
            Session.Data.Set<ImageAttachment>().Add(newImage);

            newImage.Image.WriteFile(photo.Image.FilePath, photo.Image.OriginalFileName, Session.WebUploadPath, typeof(ImageAttachment).GetProperty("Image"));

            if (save)
            {
                Session.SaveChanges();
            }
        }

        public void OnAfterChildUpdatedOrCreated(BaseEntity entity)
        {
            Entity.GetBaseEntityLogic().OnAfterChildUpdatedOrCreated(Session, Entity, entity);
            //InvokeMethod(nameof(OnAfterChildUpdatedOrCreated), new object[] { Session, entity });
        }

        public void OnAfterChildDeleted(BaseEntity entity)
        {
            if (entity == null)
            {
                Console.WriteLine("Parameter 'entity' null saat OnAfterChildDeleted.");
                return;
            }

            if (Entity == null)
            {
                Console.WriteLine("'Entity' null saat OnAfterChildDeleted.");
                return;
            }

            if (Session == null)
            {
                Console.WriteLine("'Session' null saat OnAfterChildDeleted.");
                return;
            }

            var logic = Entity.GetBaseEntityLogic();
            if (logic == null)
            {
                Console.WriteLine("Entity.GetBaseEntityLogic() menghasilkan null.");
                return;
            }

            logic.OnAfterChildDeleted(Session, Entity, entity);

            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityChildDeletedTrigger(Entity);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Error di EntityChildDeletedTrigger: {e}");
                    }
                    finished = true;
                });

                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
        }

        public void AfterCreate()
        {
            Entity.GetBaseEntityLogic().AfterCreate(Session, Entity);
            OnUpdateOrCreate();
            //InvokeMethod(nameof(AfterCreate), new object[] { Session });

            if (Entity is UserGroup)
            {
                var finished = false;
                Task.Run(async delegate
                {
                    if (!(Session.RoleExists((Entity as UserGroup).RoleKey)))
                    {
                        var ret = await Session.RoleManager.CreateAsync(new Microsoft.AspNetCore.Identity.IdentityRole((Entity as UserGroup).RoleKey));
                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate
                {
                    try
                    {
                        await automationLogic.EntityCreatedTrigger(Entity);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
            CoreLogic.Events.Entity.Handlers.TriggerEntityCreated(new CoreLogic.Events.Entity.Handlers.EntityCreatedEvent(Entity));
        }

        public void OnSave()
        {
            Entity.GetBaseEntityLogic().OnSave(Session, Entity);
            OnUpdateOrCreate();
            if (Entity is DynamicDefinition)
            {
                var t = Entity as DynamicDefinition;
                if (t != null)
                {
                    t.TypeName = t.Name?.RemoveSpecialCharacters();
                }
            }
            var type = Entity.GetType();
            var meta = type.Meta();
            var sent = false;
            Task.Run(async delegate {
                try
                {
                    await Notify("Changes Made", meta.Name + " " + Entity.ToString() + " has been updated by " + (CurrentUser?.DisplayName ?? "System"), WebIcon.Duotone.pencil);
                }
                catch { }
                sent = true;
            });
            while (!sent)
            {
                Thread.Sleep(100);
            }

            // InvokeMethod(nameof(OnSave), new object[] { Session });
            CoreLogic.Events.Entity.Handlers.TriggerEntityUpdated(new CoreLogic.Events.Entity.Handlers.EntityUpdatedEvent(Entity));

            var automationLogic = new EntityAutomationLogic(Entity, Session);
            if (automationLogic.HasAutomations())
            {
                var finished = false;
                Task.Run(async delegate {
                    try
                    {
                        await automationLogic.EntityUpdatedTrigger(Entity);
                    }
                    catch (Exception e)
                    {

                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
        }

        public void OnUpdateOrCreate()
        {
            Entity.GetBaseEntityLogic().OnUpdateOrCreate(Session, Entity);
            OnUpdateOrCreateAysnc(Session, Entity).GetAwaiter().GetResult();
            var type = Entity.GetType();
            var meta = type.Meta();
            // InvokeMethod(nameof(OnUpdateOrCreate), new object[] { Session });
        }
        public virtual async Task OnUpdateOrCreateAysnc(ISessionService session, BaseEntity entity)
        {
            Trace.WriteLine("Call func OnUpdateOrCreate Async......");
            if (session.Data == null || session.CurrentUser == null || session.CurrentTenant == null)
            {
                Trace.WriteLine("Session data or user or tenant is null.");
                return;
            }

            var db = session.Data;
            var dictMyCentre = db.Set<DictionaryItem>()
                .Where(w => w.Dictionary.Key == Constants.SystemDictionayKeys.MyCentre)
                .Select(s => new ListItem(s.Name, s.Key, s.Icon))
                .ToList();

            if (!dictMyCentre.Any())
            {
                Trace.WriteLine("Please Insert Your Dict My Centre: with Values My Action and My Request");
                return;
            }

            var entityName = entity.GetType().Name;
            Trace.WriteLine(
                $"Checking entity type: {entityName} against MyCentre items: {string.Join(", ", dictMyCentre.Select(d => d.Title))}");

            if (entityName == "HolidayManager")
            {
                var isLimitOrError = await LimitHoliday(entity, session);
                if (isLimitOrError)
                {
                    Trace.WriteLine("Limit holiday exceeded or error occurred.");
                    return;
                }
            }

            if (dictMyCentre.Any(d => d.Title == entityName))
            {
                await CreateMyRequest(entity, session);
                await CreateMyAction(entity, session, dictMyCentre);
            }
        }
        public async Task<bool> LimitHoliday(BaseEntity entity, ISessionService session)
        {
            var holiday = entity;
            var db = session.Data;
            int myLimit;

            var AbsenceType = holiday.GetType().GetProperty("AbsenceType").GetValue(holiday);

            var myAvailableHoliday = await db.Set<HolidaySettingsComponent>()
                .FirstOrDefaultAsync(s => s.Name == AbsenceType);

            if (myAvailableHoliday == null)
            {
                Trace.WriteLine("[TRACE] HolidaySettingsComponent not found");
                await Notify("Holiday Settings Not Found", "Your limit holiday is not available", WebIcon.Duotone.exclamation, holiday.Creator);
                return true;
            }

            Trace.WriteLine($"[TRACE] Default Limit: {myAvailableHoliday.Amount}");

            var roleIds = session.Data.UserRoles
                .Where(ur => ur.UserId == session.CurrentUser.Id)
                .Select(ur => ur.RoleId)
                .ToList();

            //Trace.WriteLine($"[TRACE] RoleIds: {string.Join(", ", roleIds)}");

            var groups = session.Data.Roles
                .Where(r => roleIds.Contains(r.Id))
                .Select(g => g.Name)
                .Distinct()
                .ToList();

            //Trace.WriteLine($"[TRACE] Group Names: {string.Join(", ", groups)}");

            var myAvailableHolidayCustom = await db.Set<HolidayMemberComponent>()
                .Where(s => s.HolidaySettingsComponent.Ref == myAvailableHoliday.Ref &&
                    (
                        (s.UserType == HolidayMemberComponent.UserOrGroupType.Individual && s.User.Id == holiday.Creator.Id) ||
                        (s.UserType == HolidayMemberComponent.UserOrGroupType.Group && groups.Contains(s.Group.RoleKey))
                    )
                )
                .ToListAsync();

            //Trace.WriteLine($"[TRACE] Custom Holiday Settings Count: {myAvailableHolidayCustom.Count}");

            if (myAvailableHolidayCustom.Count > 0)
            {
                myLimit = myAvailableHolidayCustom.FirstOrDefault().Amount;
                Trace.WriteLine($"[TRACE] Custom Limit Found: {myLimit}");
            }
            else
            {
                myLimit = myAvailableHoliday.Amount;
                Trace.WriteLine($"[TRACE] Using Default Limit: {myLimit}");
            }

            var alreadyHoliday = await db.Set(holiday.GetType())
                .Where(s => s.GetType().GetProperty("AbsenceType").GetValue(s) == AbsenceType &&
                    Equals(s.GetType().GetProperty("Status"), "Rejected"))
                .ToListAsync();

            var limitUsed = alreadyHoliday.Sum(h =>
            {
                var start = ((DateTime)h.GetType().GetProperty("StartDate").GetValue(h)).Date;
                var end = ((DateTime)h.GetType().GetProperty("EndDate").GetValue(h)).Date;
                return (end - start).Days + 1;
            });

            if (limitUsed >= myLimit)
            {
                Trace.WriteLine("[TRACE] Limit exceeded");
                await Notify("Limit Exceeded", "Your limit holiday is not available", WebIcon.Duotone.exclamation, holiday.Creator);
                return true;

            }

            Trace.WriteLine("[TRACE] Passed all holiday checks");
            return false;
        }

        public async Task CreateMyRequest(BaseEntity entity, ISessionService session)
        {
            var db = session.Data;
            var user = session.CurrentUser;

            bool alreadyExists = db.Set<MyRequestCenter>().Any(a =>
                a.Creator.Id == user.Id &&
                a.ModelId == entity.Id);

            if (alreadyExists) return;

            var model = db.Set(entity.GetType()).FirstOrDefault(f => f.Id == entity.Id);
            var detailValues = DataStoreValueBuilder.FromObject(model);
            var detailStr = DataStoreValueBuilder.FlattenDataStoreValues(detailValues);
            var myRequest = new MyRequestCenter()
            {
                AssignedTo = user,
                Creator = user,
                ModelId = entity.Id,
                ModelType = entity.GetType().Name,
                Tenant = session.CurrentTenant,
                Detail = detailStr,
                Details = detailValues,
            };

            await db.AddAsync(myRequest);
            Trace.WriteLine("Created MyRequestCenter.");
        }

        public async Task CreateMyAction(BaseEntity entity, ISessionService session, List<ListItem> dictMycentre)
        {
            var db = session.Data;
            var user = session.CurrentUser;

            var dictionaryItemRef = db.Set<DictionaryItem>()
                .Where(x => x.Name == entity.GetType().Name)
                .Select(x => x.Ref)
                .FirstOrDefault();

            if (dictionaryItemRef == 0)
            {
                throw new InvalidOperationException($"DictionaryItem dengan nama '{entity.GetType().Name}' tidak ditemukan.");
            }

            var applicationProcessFlow = db.Set<ApplicationProcessFlow>()
                .Include(apf => apf.Workflow)
                .ThenInclude(w => w.BuilderSteps)
                .ThenInclude(bs => bs.Member)
                .ThenInclude(m => m.User)
                .FirstOrDefault(apf => apf.Name.Ref == dictionaryItemRef);

            if (applicationProcessFlow == null)
            {
                Trace.WriteLine("TIDAK ADA APPLICATION PROCESS FLOW");
                return;
            }

            var steps = applicationProcessFlow.Workflow.BuilderSteps;
            var actionList = new List<MyActionCenter>();
            foreach (var step in steps)
            {
                foreach (var member in step.Member)
                {
                    var approver = member.User;
                    if (approver == null)
                    {
                        Trace.WriteLine("User null, skip step.");
                        continue;
                    }

                    bool alreadyExists = db.Set<MyActionCenter>().Any(a =>
                        a.AssignedTo.Id == approver.Id &&
                        a.ModelId == entity.Id &&
                        a.ModelType == entity.GetType().Name &&
                        a.ApplicationProcessFlow.Id == applicationProcessFlow.Id);

                    if (alreadyExists)
                    {
                        Trace.WriteLine($"Action already exists for user: {approver.UserName}, skipping...");
                        continue;
                    }

                    var model = db.Set(entity.GetType()).FirstOrDefault(f => f.Id == entity.Id);
                    var detailValues = DataStoreValueBuilder.FromObject(model);
                    var detailStr = DataStoreValueBuilder.FlattenDataStoreValues(detailValues);
                    var action = new MyActionCenter()
                    {
                        AssignedTo = approver,
                        Creator = approver,
                        ModelId = entity.Id,
                        ModelType = entity.GetType().Name,
                        ApplicationProcessFlow = applicationProcessFlow,
                        Tenant = approver.Tenant,
                        Details = detailValues,
                        Detail = detailStr,
                    };

                    actionList.Add(action);
                }
            }

            if (actionList.Any())
            {
                Trace.WriteLine($"Inserting {actionList.Count} new MyActionCenter items...");
                await db.AddRangeAsync(actionList);
                Trace.WriteLine($"Inserted {actionList.Count} new MyActionCenter items.");
            }
            else
            {
                Trace.WriteLine("No new MyActionCenter items to add.");
            }
        }


        public List<CommunicationLog> CommunicationLogs()
        {
            var logs = Session.Data.Set<CommunicationLog>().Where(w => w.ConnectedModelIds.Contains(Entity.Id.ToString())).ToList();
            return logs;
        }
        public virtual async Task<bool> SendEmail(string to, DBUser user, CommunicationLog.Types type, string message, string subject, bool wrapInTemplate = true, string title = null)
        {
            return await SendEmail(new Guid[] { Entity.Id }.ToList(), to, user, type, message, subject, wrapInTemplate, title);
        }
        public virtual async Task<bool> SendEmail(IEnumerable<Guid> connectedEntities, string to, DBUser user, CommunicationLog.Types type, string message, string subject, bool wrapInTemplate = true, string title = null)
        {
            if (connectedEntities == null) { connectedEntities = new List<Guid>(); }
            if (!connectedEntities.Contains(Entity.Id))
            {
                var l = connectedEntities.ToList();
                l.Add(Entity.Id);
                connectedEntities = l;
            }
            var msg = message;
            if (wrapInTemplate)
            {
                var customLogo = user?.Tenant?.Logo?.FilePath;
                if (customLogo != null) { customLogo = Session.ConvertToWebPath(customLogo); }

                msg = EmailLogic.DefaultTemplate(Session, user.Tenant).Replace("[message]", message);
            }
            msg = msg.Replace("[title]", title ?? subject);
            var log = new CommunicationLog()
            {
                Message = msg,
                Type = type,
                Subject = subject,
                Creator = user,
                To = to,
                Method = CommunicationMethods.Email
            };
            log.SetModelIds(connectedEntities);
            Session.Data.Set<CommunicationLog>().Add(log);
            Session.SaveChanges();
            try
            {
                var provider = EmailLogic.MailSender(Session, user?.Tenant);
                var response = await provider.SendMail(to, subject, msg);
                if (response.Success) { log.Success = true; Session.SaveChanges(); }
                return response.Success;
            }
            catch (Exception e)
            {
                log.Error = e.Message;
                Session.SaveChanges();
                return false;
            }
        }

        public virtual async Task<bool> SendEmailWithFiles(string to, DBUser user, CommunicationLog.Types type, string message, string subject, List<MailAttachment> files, bool wrapInTemplate = true, string title = null)
        {
            return await SendEmailWithFiles(new Guid[] { Entity.Id }.ToList(), to, user, type, message, subject, files, wrapInTemplate, title);
        }
        public virtual async Task<bool> SendEmailWithFiles(IEnumerable<Guid> connectedEntities, string to, DBUser user, CommunicationLog.Types type, string message, string subject, List<MailAttachment> files, bool wrapInTemplate = true, string title = null)
        {
            if (connectedEntities == null) { connectedEntities = new List<Guid>(); }
            if (!connectedEntities.Contains(Entity.Id))
            {
                var l = connectedEntities.ToList();
                l.Add(Entity.Id);
                connectedEntities = l;
            }
            var msg = message;
            if (wrapInTemplate)
            {
                msg = EmailLogic.DefaultTemplate(Session, user.Tenant).Replace("[message]", message);
            }
            msg = msg.Replace("[title]", title ?? subject);
            var log = new CommunicationLog()
            {
                Message = msg,
                Type = type,
                Subject = subject,
                Creator = user,
                To = to,
                Method = CommunicationMethods.Email
            };
            log.SetModelIds(connectedEntities);
            Session.Data.Set<CommunicationLog>().Add(log);
            Session.SaveChanges();
            try
            {
                var provider = EmailLogic.MailSender(Session, user?.Tenant);
                var response = await provider.SendMailWithAttatchments(to, subject, msg, files);
                if (response.Success) { log.Success = true; Session.SaveChanges(); }
                return response.Success;
            }
            catch (Exception e)
            {
                log.Error = e.Message;
                Session.SaveChanges();
                return false;
            }
        }

        /*
        public void Notify(string message, string icon = "fad fa-bell", string url = null)
        {
            Task.Run(delegate { 
                using(var ctx = Session.NewContext())
                {
                    if(ctx == null)
                    {
                        var xxxx = "";
                    }
                    var users = NotififiableUsers(ctx).Select(s => s.Creator).ToList();
                    var currentUser = ctx.Users.FirstOrDefault(f => f.UserName == Session.CurrentUsername);
                    if (Entity.Creator != null && !users.Select(s => s.Id).Contains(Entity.Creator.Id)) { users.Add(ctx.Users.Single(s => s.Id == Entity.Creator.Id)); }
                    foreach (var user in users)
                    {
                        if (currentUser?.Id != user.Id)
                        {
                            var notification = new Notification()
                            {
                                AssignedTo = user,
                                Creator = currentUser ?? user,
                                Message = message,
                                Url = url ?? Url,
                                Icon = icon
                            };
                            ctx.Add(notification);
                        }
                    }
                    ctx.PushChanges();
                }
            });
        }*/

        public async Task Notify(string title, string message, WebIcon icon, DBUser user)
        {
            await CoreLogic.Notifications.EntityDetails.Send(Session, Entity, CurrentUser, user, title, message, icon);
        }

        public async Task Notify(string title, string message, WebIcon icon)
        {
            var users = NotififiableUsers();
            foreach (var user in users)
            {
                await CoreLogic.Notifications.EntityDetails.Send(Session, Entity, CurrentUser, user.Creator, title, message, icon);
            }
        }

        public void OnDelete()
        {
            Trace.WriteLine("DEBUG NEW : ON DELETE IN ENTITY LOGIC");
            Entity.GetBaseEntityLogic().BeforeDelete(Session, Entity);
            CoreLogic.Events.Entity.Handlers.TriggerEntityDeleted(new CoreLogic.Events.Entity.Handlers.EntityDeletedEvent(Entity));
            var type = Entity.GetType();
            var meta = type.Meta();
            var sent = false;
            Task.Run(async delegate {
                try
                {
                    await Notify("Deleted", meta.Name + " " + Entity.ToString() + " has been deleted by " + (CurrentUser?.DisplayName ?? "System"), WebIcon.Duotone.Trash);
                }
                catch { }
                sent = true;
            });
            while (!sent)
            {
                Trace.WriteLine("DEBUG NEW : Waiting for delete notification to be sent");
                Thread.Sleep(100);
            }
            ClearSubscribers();
            //InvokeMethod(nameof(OnDelete), new object[] { Data, CurrentUser });

            var files = type.GetProperties().Where(w => w.IsFileUpload() || w.IsImageUpload() || w.PropertyType == typeof(UploadedImage) || w.PropertyType == typeof(UploadedFile)).ToList();
            foreach (var item in files)
            {
                if (item.PropertyType == typeof(string))
                {
                    var path = item.GetValue(Entity) as string;
                    if (path != null)
                    {
                        var filePath = Session.ConvertToFilePath(path);
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }
                }
                if (item.PropertyType == typeof(UploadedImage) || item.PropertyType == typeof(UploadedFile))
                {
                    var wrapper = item.GetValue(Entity) as UploadedFile;
                    if (wrapper != null)
                    {
                        wrapper.ClearFile();
                    }
                }
            }

            Task.Run(delegate {
                using (var ctx = Session.NewContext())
                {
                    var imgs = ctx.Set<ImageAttachment>().Where(w => w.ModelId == Entity.Id).ToList();
                    var files = ctx.Set<Attachment>().Where(w => w.ModelId == Entity.Id).ToList();

                    imgs.ForEach(f => f.Image.ClearFile());
                    files.ForEach(f => f.File.ClearFile());

                    ctx.Set<Comment>().RemoveRange(ctx.Set<Comment>().Where(w => w.ModelId == Entity.Id).ToList());
                    ctx.Set<ImageAttachment>().RemoveRange(imgs);
                    ctx.Set<Attachment>().RemoveRange(files);
                    ctx.PushChanges();
                }
            });

            if (Entity is UserGroup)
            {
                var finished = false;
                Task.Run(async delegate {
                    if (Session.RoleExists((Entity as UserGroup).RoleKey))
                    {
                        var role = await Session.RoleManager.FindByNameAsync((Entity as UserGroup).RoleKey);
                        var ret = await Session.RoleManager.DeleteAsync(role);
                    }
                    finished = true;
                });
                while (!finished)
                {
                    System.Threading.Thread.Sleep(1);
                }
            }
        }

        public void TaggedUserAdded(TaggedUser user)
        {
            OnUpdateOrCreate();
        }

        public void TaggedUserRemoved()
        {
            OnUpdateOrCreate();
        }

        public void AttachmentAdded(Attachment att)
        {
            OnUpdateOrCreate();
        }

        public void AttachmentDeleted()
        {
            OnUpdateOrCreate();
        }
        public void PhotoDeleted()
        {
            OnUpdateOrCreate();
        }
        public void ClearSubscribers()
        {
            Task.Run(delegate {
                using (var ctx = Session.NewContext())
                {
                    var subs = NotififiableUsers(ctx).Select(s => s.Id).ToList();
                    ctx.Set<NotificationPreference>().RemoveRange(ctx.Set<NotificationPreference>().Where(w => subs.Contains(w.Id)));
                    ctx.PushChanges();
                }
            });
        }

        private object InvokeMethod(string name, object[] args = null)
        {
            var method = Entity.GetType().GetMethod(name);
            if (method != null)
            {
                return method.Invoke(Entity, args);
            }
            return null;
        }

        private object ReturnProperty(string name)
        {
            var prop = Entity.GetType().GetProperty(name);
            if (prop != null)
            {
                return prop.GetValue(Entity);
            }
            return null;
        }
    }
}
