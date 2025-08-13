using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Data;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Utility;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Constants;
using static MoltenCore.Data.DTO.SearchResult;
using System.Threading;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Data.DTO;
using MoltenCore.Constants.Enums;
using Newtonsoft.Json;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL.Entities.Tasks;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Logic.Accounting;
using System.Collections;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using Org.BouncyCastle.Asn1.X509.Qualified;
using Syncfusion.OfficeChart.Implementation;

namespace MoltenCore.Logic
{
    public static class BaseEntityLogicExtensions
    {
        static Dictionary<Type, IBaseEntityLogic> Cache { get; set; } = new Dictionary<Type, IBaseEntityLogic>();
        public static IBaseEntityLogic GetBaseEntityLogic(this Type type)
        {

            //UPDATE: 30-4-2025
            // This Effisiency function logic
            // Menghindari pemanggilan LINQ yang berulang kali
            // Menggunakan dictionary untuk menyimpan hasil
            // Mengurangi penggunaan ToList() dan First()
            // Struktur kode lebih bersih dan mudah dibaca
            if (Cache.TryGetValue(type, out var cachedLogic))
                return cachedLogic;

            // Group all IBaseEntityLogic types by their generic argument
            var logicTypeMap = BaseDB.AllTypes
                .Where(t => typeof(IBaseEntityLogic).IsAssignableFrom(t)
                            && t != typeof(IBaseEntityLogic)
                            && t.BaseType?.IsGenericType == true
                            && t.BaseType.GetGenericArguments().Length == 1)
                .GroupBy(t => t.BaseType.GetGenericArguments()[0])
                .ToDictionary(g => g.Key, g => g.ToList());

            // Get all entities
            var entityTypes = BaseDB.AllTypes
                .Where(t => typeof(BaseEntity).IsAssignableFrom(t))
                .ToList();

            foreach (var entityType in entityTypes)
            {
                IBaseEntityLogic logicInstance = null;

                if (logicTypeMap.TryGetValue(entityType, out var logicList))
                {
                    var selectedLogicType = logicList.Count > 1
                        ? logicList.OrderBy(l => !l.Assembly.FullName.Contains("MoltenCore.Logic")).First()
                        : logicList[0];

                    logicInstance = Activator.CreateInstance(selectedLogicType, new object[] { entityType }) as IBaseEntityLogic;
                }
                else
                {
                    var defaultLogicType = typeof(BaseEntityLogic<>).MakeGenericType(entityType);
                    logicInstance = Activator.CreateInstance(defaultLogicType, new object[] { entityType }) as IBaseEntityLogic;
                }

                Cache[entityType] = logicInstance;
            }

            return Cache[type];

            //if (Cache.ContainsKey(type)) { return Cache[type]; }
            //var logicTypes = BaseDB.AllTypes.Where(w => typeof(IBaseEntityLogic).IsAssignableFrom(w)).Where(w => w != typeof(IBaseEntityLogic) && w.BaseType.GetGenericArguments().Count() == 1).GroupBy(w => w.BaseType.GetGenericArguments()[0]);
            //var entities = BaseDB.AllTypes.Where(w => typeof(BaseEntity).IsAssignableFrom(w)).ToList();
            //foreach (var ent in entities)
            //{
            //    IBaseEntityLogic ret = null;
            //    var matches = logicTypes.Where(w => w.Key == ent).ToList();
            //    if (matches.Any())
            //    {
            //        if (matches.First().Count() > 1)
            //        {
            //            var bestMatch = matches.First().OrderBy(o => o.Assembly.FullName.Contains("MoltenCore.Logic")).First();
            //            ret = Activator.CreateInstance(bestMatch, new object[] { ent }) as IBaseEntityLogic;
            //        }
            //        else
            //        {
            //            ret = Activator.CreateInstance(matches.First().First(),new object[] { ent }) as IBaseEntityLogic;
            //        }
            //    }
            //    else
            //    {
            //        ret = Activator.CreateInstance(typeof(BaseEntityLogic<>).MakeGenericType(ent), new object[] { ent }) as IBaseEntityLogic;
            //    }
            //    Cache[ent] = ret;
            //}
            //return Cache[type];
        }

        public static IBaseEntityLogic GetBaseEntityLogic(this BaseEntity entity)
        {
            return GetBaseEntityLogic(entity.GetType());
        }

        public static T GetEntityLogic<T>(this BaseEntity entity) where T : IBaseEntityLogic
        {
            return (T)GetBaseEntityLogic(entity.GetType());
        }
    }

    public class ListingReport
    {
        public ListingReport() { }
        public ListingReport(string name, WebIcon icon, string description, Func<ISessionService, IQueryable<BaseEntity>> report, MoltenCore.Constants.Enums.ColorType color = ColorType.Primary)
        {
            Name = name;
            Icon = icon;
            Description = description;
            Report = report;
            Color = color;
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public WebIcon Icon { get; set; }
        public MoltenCore.Constants.Enums.ColorType Color { get; set; } = MoltenCore.Constants.Enums.ColorType.Primary;
        public Func<ISessionService, IQueryable<BaseEntity>> Report { get; set; }
    }

    public interface IBaseEntityLogic
    {
        GantModel GetGanttModels(ISessionService session, IQueryable<BaseEntity> entities);
        BaseEntity GetExampleSavePayload(ISessionService session);
        public List<EntityFunctionDetails> AvailableFunctions();
        List<DashboardItem> DashboardItems(ISessionService session, BaseEntity entity);
        EntityProcess ProcessDefinition();
        List<EntityStage> StageProgress(ISessionService session, BaseEntity entity);
        List<ListingReport> ListingReports(ISessionService session, IQueryable<BaseEntity> currentQuery);
        bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName);
        string AvatarImagePath(ISessionService session, BaseEntity entity, bool thumb);
        EntityDefaultAvatar DefaultAvatar(ISessionService session, BaseEntity entity);
        GridItemMetadata GridMetatdata(ISessionService session, BaseEntity entity, ListingViewDisplayMode displayMode);
        ValidationResponse PropertyIsValid(ISessionService session, BaseEntity entity, string propertyName);

        void OnNoteAdded(ISessionService session, Note note, BaseEntity entity);
        bool PropertyIsReadOnly(ISessionService session, BaseEntity entity, string propertyName);
        IQueryable<BaseEntity> DefaultQuery(BaseDB db, ISessionService session, bool includeParents = false);
        List<KanbanItemModel> KanbanModel(ISessionService session, List<BaseEntity> entities);
        void OnModelCreating(ModelBuilder builder);

        void OnCommentAdded(ISessionService session, BaseEntity entity, Comment comment);
        void OnCommentDeleted(ISessionService session, BaseEntity entity, Comment comment);
        void OnCommentUpdated(ISessionService session, BaseEntity entity, Comment comment);

        void BeforeDelete(ISessionService session, BaseEntity entity);

        void AfterDelete(ISessionService session, BaseEntity entity);

        List<DBUser> TaggablePeople(ISessionService session, BaseEntity entity);
        List<DBUser> TaggablePeople(ISessionService session);

        List<ListItem> GetDropdownDataSource(ISessionService session, BaseEntity entity, string property);

        void BeforeCreate(ISessionService session, BaseEntity entity);
        TableRowStatusIndicator TableStatusIndicator(ISessionService session, BaseEntity entity);
        void OnPersonAdded(ISessionService session, BaseEntity entity, TaggedUser person);
        void OnPersonRemoved(ISessionService session, BaseEntity entity, TaggedUser person);
        void OnAfterChildCreated(ISessionService session, BaseEntity parent, BaseEntity child);
        string OverrideTableForm(ISessionService session, BaseEntity parent, string fields);
        void OnAfterChildUpdated(ISessionService session, BaseEntity parent, BaseEntity child);

        void OnAfterChildUpdatedOrCreated(ISessionService session, BaseEntity parent, BaseEntity child);
        void OnAfterChildDeleted(ISessionService session, BaseEntity parent, BaseEntity child);

        void AfterCreate(ISessionService session, BaseEntity entity);

        void OnSave(ISessionService session, BaseEntity entity);

        void OnUpdateOrCreate(ISessionService session, BaseEntity entity);
        void OnPropertyChanged(ISessionService session, BaseEntity entity, PropertyInfo prop);
        BaseEntity GetModel(BaseDB db, ISessionService session, Guid id, bool includeParents = false);
        BaseEntity GetModel(BaseDB db, ISessionService session, string id, bool includeParents = false);
        IQueryable<BaseEntity> GetModels(BaseDB db, ISessionService session, bool includeParents = false);
        IQueryable<ImageAttachment> GetImages(BaseDB db, BaseEntity entity);
        int GetImagesCount(BaseDB db, BaseEntity entity);

        List<CommunicationOption> CommunicationOptions(ISessionService session, BaseEntity parent);
        bool CanCreateWithParent(ISessionService session, BaseEntity parent);
        bool CanCreateChild(ISessionService session, BaseEntity parent, Type childType);
        bool IsReadOnly(ISessionService session, BaseEntity entity);
        bool CanBeDeleted(ISessionService session, BaseEntity entity);
        bool CanViewDetails(ISessionService session, BaseEntity entity);
        string Name(BaseEntity entity);
        List<ResultDataEntry> SearchResultDescription(ISessionService session, BaseEntity entity);
        string CreateFormFields(ISessionService session, BaseEntity entity);
        string InfoFormFields(ISessionService session, BaseEntity entity);
        string ListFormFields(ISessionService session, BaseEntity entity);
        string EditFormFields(ISessionService session, BaseEntity entity); 
        string Url(ISessionService session, BaseEntity entity);
        string QRCodeUrl(ISessionService session, BaseEntity entity);
        string GenerateKey(BaseEntity entity);
        List<CoreLogic.TypeActions.EntityInstanceAction> Actions(ISessionService session, BaseEntity entity);
        Task<EntityScanResults> Scanned(ISessionService session, string data);
        List<EntityListCounter> RowCounters(ISessionService oldSession,  List<Guid> ids, List<BaseEntity> entities);

        bool AllowListingCreate(ISessionService session, BaseEntity parent);
        Task CreateEntity(IUserInteraction ui, BaseEntity parent);
        Task<bool> DeleteEntity(IUserInteraction ui, BaseEntity entity);
        void BeforeRenderCreateForm(ISessionService session, BaseEntity entity, BaseEntity parent);
        void BeforeRenderEditForm(ISessionService session, BaseEntity entity);
        bool CanDelete(ISessionService session, BaseEntity entity);
        Accounting.Invoice GetAccountingInvoiceModel(ISessionService session, BaseEntity instance, bool isBill);
        Accounting.Contact GetAccountingContactModel(ISessionService session, BaseEntity instance);
        Accounting.ExpenseClaim GetAccountingExpenseClaimModel(ISessionService session, BaseEntity instance, bool v);
        void LoadNavigationProperties(ISessionService session, BaseEntity entity);
    }

    public class BaseEntityLogic<T> : IBaseEntityLogic where T : BaseEntity
    {
        public Type Type { get; set; }
        public TypeMeta Meta => Type.Meta();

        

        public BaseEntityLogic(Type type)
        {
            Type = type;
            StandardInit();
            Setup();
        }

        public virtual string ListFormFields(ISessionService session, BaseEntity entity)
        {
            var properties = entity.GetType().GetProperties().Where(w => !w.Meta().Private).Select(s => new { Property = s, Meta = s.Meta() });
            var edit = properties.Where(w => w.Meta.ShowOnList).ToList();
            if (edit.Any())
            {
                return String.Join(",", edit.Select(s => s.Property.Name));
            }
            var props = properties.Select(s => s.Property).Where(w => !w.Meta().Private);

            return String.Join(",", props.Select(s => s.Name));
        }

        public virtual GridItemMetadata GridMetatdata(ISessionService session, BaseEntity entity, ListingViewDisplayMode displayMode)
        {
            return new GridItemMetadata() { Title = entity.ToString(), SubTitle = entity.GetType().Meta().Name.ToString() };
        }

        public virtual EntityDefaultAvatar DefaultAvatar(ISessionService session, BaseEntity entity)
        {
            return new EntityDefaultAvatar() { Background = (MoltenCore.Constants.Enums.ColorType)entity.ToString().ToNumberUnder(Enum.GetNames(typeof(MoltenCore.Constants.Enums.ColorType)).Length), Icon = WebIcon.FromString(entity.GetType().Meta().Icon) };
        }

        public virtual string AvatarImagePath(ISessionService session, BaseEntity entity, bool thumb)
        {
            var photo = entity.Logic(session).Images().FirstOrDefault();
            if (photo != null)
            {
                if (thumb) { return photo.Image?.ThumbnailFilePath; } else { return photo.Image?.FilePath; }
            }
            return null;
        }

        public virtual List<CoreLogic.TypeActions.EntityInstanceAction> Actions(ISessionService session, BaseEntity entity)
        {
            var ret = new List<CoreLogic.TypeActions.EntityInstanceAction>();
            var logicRegistrations = CoreLogic.TypeActions.GetEntry(Type);
            foreach (var entry in logicRegistrations.InstanceActions.Where(w => !w.IsTypeAction))
            {
                try
                {
                    if (entry.ShouldShow(session, entity))
                    {
                        ret.Add(entry.Action);
                    }
                }
                catch(Exception e)
                {
                    Trace.WriteLine($"Failed to evaluate {entry.Action?.Name} action for should show {e.Message}");
                }
            }
            var process = ProcessDefinition();
            if (process != null)
            {
                var availableActions = process.AvailableStages(entity);
                foreach (var action in availableActions.Where(w => w.ShowsAction))
                {
                    if(Type.HasProcessStagePermissionsPermissions(action, session))
                    {
                        ret.Add(new CoreLogic.TypeActions.EntityInstanceAction(action.ActionName, action.Icon, async (ui, e) => {
                            await action.Action(ui, entity);
                            return new EntityActionResult(true);
                        }, "Process"));
                    }
                }
            }
            return ret;
        }

        private void StandardInit()
        {
           

            CoreLogic.TypeActions.RegisterTypeAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Add Task", WebIcon.Duotone.Stopwatch, async (ui, instance) => {
                var create = await ui.CreateEntity<TaskListItem>(false, true);
                create.ModelType = Type.Name;
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), "Allows the user to schedule a future task related to this entity type.", (session, instance) => {
                if (Meta.Tasks)
                {
                    return true;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Send Message", WebIcon.Duotone.bullhorn, async (ui, instance) => {
                var entity = instance as BaseEntity;
                var logic = entity.GetBaseEntityLogic();
                var options = logic.CommunicationOptions(ui.Session, entity);
                var types = options.GroupBy(s => s.Method).Select(s => s.Key);

                var typeResult  = await ui.SelectionSheet("Communication Methods", types.Where(w => w != CommunicationMethods.SMS).Select(s => new ListItem(s.ToString(), s, CommunicationIcon(s))).ToList());
                if(typeResult.Confirmed)
                {
                    var type = (CommunicationMethods)typeResult.Item.Value;
                    var optionResult = await ui.SelectionSheet("Communication Channels", options.Where(w => w.Method == (CommunicationMethods)typeResult.Item.Value).Select(s => new ListItem(s.Name.ToString(), s)).ToList());
                    if(optionResult.Confirmed)
                    {
                        var option = optionResult.Item.Value as CommunicationOption;
                        if (type == CommunicationMethods.Email)
                        {
                            var form = new InputDialogueModel("Compose Email", "To be sent to " + option.Value.ToString());
                            form.Inputs.Add(new InputDialogueModel.Input("Subject", InputDialogueInputType.Text));
                            form.Inputs.Add(new InputDialogueModel.Input("Message", InputDialogueInputType.MultilineText));
                            var formResult = await ui.InputDialogue(form);
                            if(formResult.Confirmed)
                            {
                                await ui.ShowLoading("Sending mail");
                                var sent = await entity.Logic(ui.Session).SendEmail(new Guid[] { entity.Id, new Guid(option.EntityId) },option.Value, ui.Session.CurrentUser, CommunicationLog.Types.Manual, formResult.Inputs[1].GetValue<string>(), formResult.Inputs[0].GetValue<string>(), true, formResult.Inputs[0].GetValue<string>());
                                await ui.HideLoading();
                                if (sent)
                                {
                                    await ui.Alert("Success!", "Your message has been sent!");
                                }
                                else
                                {
                                    await ui.Alert("Error!", "Your message has not been sent, please try again.");
                                }
                            }
                        }
                        if (type == CommunicationMethods.SMS)
                        {
                            var form = new InputDialogueModel("Compose SMS", "To be sent to " + option.Value.ToString());
                            form.Inputs.Add(new InputDialogueModel.Input("Message", InputDialogueInputType.MultilineText));
                            var formResult = await ui.InputDialogue(form);
                        }
                    }
                }
                return new EntityActionResult();
            }), "Allows the user to send a message within the context of the attached entity.", (session, instance) => {
                if (Meta.Comms)
                {
                    if (Type.HasCommsSendPermissions(session))
                    {
                        var entity = instance as BaseEntity;
                        var logic = entity.GetBaseEntityLogic();
                        var options = logic.CommunicationOptions(session, (BaseEntity)instance);
                        if(options.Any())
                        {
                            return true;
                        }
                    }
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Turn off Notifications", WebIcon.Duotone.bell, async (ui, instance) => {
                var logic = (instance as BaseEntity).Logic(ui.Session);
                var res = await logic.ToggleNotifications(true);
                return new EntityActionResult();
            }), "Turns off notifications for the current user about this " + Meta.Name + ".", (session, instance) => {
                if (Meta.Notifications)
                {
                    var logic = (instance as BaseEntity).Logic(session);
                    if (logic.IsSubscribedToNotifications())
                    {
                        return true;
                    }
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Turn on Notifications", WebIcon.Duotone.bell, async (ui, instance) => {
                var logic = (instance as BaseEntity).Logic(ui.Session);
                var res = await logic.ToggleNotifications(true);
                return new EntityActionResult();
            }), "Turns on notifications for the current user about this " + Meta.Name + ".", (session, instance) => {
                if (Meta.Notifications)
                {
                    var logic = (instance as BaseEntity).Logic(session);
                    if (!logic.IsSubscribedToNotifications())
                    {
                        return true;
                    }
                }
                return false;
            });


            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Send to Accounts", WebIcon.Duotone.Upload, async (ui, instance) => {
                return await SendToAccountsSystem(ui, (BaseEntity)instance);
            }), "Sends this Expense Claims to the accounts system.", (session, instance) => {
                if (instance is IAccountingExpenseClaim && Settings.Current().Features.AccountingSystem && Type.HasAccountingsyncPermission(session) && String.IsNullOrEmpty((instance as IAccountingExpenseClaim)?.AccountingId))
                {
                    var platform = new AccountingLogic(session).CurrentPlatform();
                    return platform != null;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Send to Accounts", WebIcon.Duotone.Upload, async (ui, instance) => {
                return await SendToAccountsSystem(ui, (BaseEntity)instance);
            }), "Sends this Invoice to the accounts system.", (session, instance) => {
                if (instance is IAccountingInvoice && Settings.Current().Features.AccountingSystem && Type.HasAccountingsyncPermission(session) && String.IsNullOrEmpty((instance as IAccountingEntity)?.AccountingId))
                {
                    var platform = new AccountingLogic(session).CurrentPlatform();
                    return platform != null;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Send to Accounts", WebIcon.Duotone.Upload, async (ui, instance) => {
                return await SendToAccountsSystem(ui, (BaseEntity)instance);
            }), "Sends this Contact to the accounts system.", (session, instance) => {
                if (instance is IAccountingContact && Settings.Current().Features.AccountingSystem && Type.HasAccountingsyncPermission(session) && String.IsNullOrEmpty((instance as IAccountingEntity)?.AccountingId))
                {
                    var platform = new AccountingLogic(session).CurrentPlatform();
                    return platform != null;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Send to Accounts", WebIcon.Duotone.Upload, async (ui, instance) => {
                return await SendToAccountsSystem(ui, (BaseEntity)instance);
            }), "Sends this Bill to the accounts system.", (session, instance) => {
                if (instance is IAccountingBill && Settings.Current().Features.AccountingSystem && Type.HasAccountingsyncPermission(session) && String.IsNullOrEmpty((instance as IAccountingEntity)?.AccountingId))
                {
                    var platform = new AccountingLogic(session).CurrentPlatform();
                    return platform != null;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("View on Accounts", WebIcon.Duotone.Browser, (ui, instance) => {
                var platform = new AccountingLogic(ui.Session).CurrentPlatform();
                var ac = (instance as IAccountingInvoice);
                return platform.GetInvoiceUrl(ac.AccountingId);
            },true), "Opens this invoice on the accounting system in a new browser tab.", (session, instance) => {
                if (instance is IAccountingInvoice && Settings.Current().Features.AccountingSystem && !String.IsNullOrEmpty((instance as IAccountingEntity).AccountingId))
                {
                    var platform = new AccountingLogic(session).CurrentPlatform();
                    return platform != null;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("View on Accounts", WebIcon.Duotone.Browser, (ui, instance) => {
                var platform = new AccountingLogic(ui.Session).CurrentPlatform();
                var ac = (instance as IAccountingContact);
                return platform.GetContactUrl(ac.AccountingId);
            }, true), "Opens this contact on the accounting system in a new browser tab.", (session, instance) => {
                if (instance is IAccountingContact && Settings.Current().Features.AccountingSystem && !String.IsNullOrEmpty((instance as IAccountingEntity).AccountingId))
                {
                    var platform = new AccountingLogic(session).CurrentPlatform();
                    return platform != null;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("View on Accounts", WebIcon.Duotone.Browser, (ui, instance) => {
                var platform = new AccountingLogic(ui.Session).CurrentPlatform();
                var ac = (instance as IAccountingBill);
                return platform.GetBillUrl(ac.AccountingId);
            }, true), "Opens this bill on the accounting system in a new browser tab.", (session, instance) => {
                if (instance is IAccountingBill && Settings.Current().Features.AccountingSystem && !String.IsNullOrEmpty((instance as IAccountingEntity).AccountingId))
                {
                    var platform = new AccountingLogic(session).CurrentPlatform();
                    return platform != null;
                }
                return false;
            });



            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Delete", WebIcon.Duotone.Trash, async (ui, instance) => {
                var result = await DeleteEntity(ui, instance as BaseEntity);
                if (result)
                {
                    await ui.OpenUrl("/core/" + Type.Name + "/listing");
                }
                return new EntityActionResult(true);
            }), "Deletes the " + Meta.Name + " from the database.", (session, instance) => {
                if (Type.HasDeletePermissions(session) || Type.HasDeleteMinePermissions(session))
                {
                    if (!Type.HasDeletePermissions(session) && (instance as BaseEntity).Creator.Id != session.CurrentUser.Id)
                    {
                        return false;
                    }
                    else
                    {
                        if (CanBeDeleted(session, (instance as BaseEntity)))
                        {
                            return true;
                        }
                    }
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Archive", WebIcon.Duotone.Archive, async (ui, instance) => {
                (instance as BaseEntity).Meta.Archived = true;
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), "Archives the " + Meta.Name + " so it is excluded from standard views.", (session, instance) => {
                if (instance.GetType().Meta().Archivable)
                {
                    if (Type.HasArchivePermission(session))
                    {
                        if ((instance as BaseEntity).Meta.Archived.GetValueOrDefault () == false) { return true; }
                    }
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Un-Archive", WebIcon.Duotone.CheckCircle, async (ui, instance) => {
                (instance as BaseEntity).Meta.Archived = false;
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), "Un-Archives the " + Meta.Name + " so it is show on standard views.", (session, instance) => {
                if (instance.GetType().Meta().Archivable)
                {
                    if (Type.HasArchivePermission(session) && (instance as BaseEntity).Meta.Archived.GetValueOrDefault() == true)
                    {
                        return true;
                    }
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("Add", WebIcon.Duotone.PlusCircle, async (ui, instance) => {
                var options = new List<ListItem>();
                if (Meta.Photos)
                {
                    if (Type.HasPhotosPermissions(ui.Session))
                    {
                        options.Add(new ListItem("Photo", async () => { await AddPhoto(ui, instance); }, typeof(ImageAttachment).Meta().Icon));
                    }
                }
                if (Meta.Tasks)
                {
                    options.Add(new ListItem("Task", async () => { await AddTask(ui, instance); }, typeof(TaskListItem).Meta().Icon));
                }
                if (Meta.Notes)
                {
                    if (Type.HasNotesPermissions(ui.Session))
                    {
                        options.Add(new ListItem("Note", async () => { await AddNote(ui, instance as BaseEntity); }, typeof(Note).Meta().Icon));
                    }
                }
                if (Meta.Attachments)
                {
                    if (Type.HasAttachmentsPermissions(ui.Session))
                    {
                        options.Add(new ListItem("Attachment", async () => { await AddAttachment(ui, instance as BaseEntity); }, typeof(Attachment).Meta().Icon));
                    }
                }
                if (Meta.Comments)
                {
                    if (Type.HasCommentsPermissions(ui.Session))
                    {
                        options.Add(new ListItem("Comment", async () => { await AddComment(ui, instance as BaseEntity); }, typeof(Comment).Meta().Icon));
                    }
                }
                if (Meta.QRCode)
                {
                    options.Add(new ListItem("QR Code", async () => { await AddQR(ui, instance); }, typeof(AdditionalReference).Meta().Icon));
                }
                if (Meta.UserTagging)
                {
                    if (Type.HasUserTagPermissions(ui.Session))
                    {
                        options.Add(new ListItem("Person", async () => { await AddPerson(ui, instance); }, typeof(TaggedUser).Meta().Icon));
                    }
                }
                var logic = (instance as BaseEntity).Logic(ui.Session);
                foreach (var nav in logic.GetNavigationLists())
                {
                    var meta = nav.Meta();
                    var navType = nav.PropertyType.GenericTypeArguments[0];
                    var slogic = navType.GetBaseEntityLogic();
                    if (meta.CanAddNav && navType.HasCreatePermissions(ui.Session) && slogic.AllowListingCreate(ui.Session, instance as BaseEntity))
                    {
                        options.Add(new ListItem(navType.Meta().Name, async () => { await slogic.CreateEntity(ui, instance as BaseEntity); }, navType.Meta().Icon));
                    }
                }
                options = options.OrderBy(o => o.Title).ToList();
                var item = await ui.SelectionSheet("Add..", options, "Cancel", SizeType.Default, ColorType.Dark, LocationType.Center, SelectionSheetDisplayMode.Grid);
                if (item.Confirmed)
                {
                    var tsk = options[item.SelectedIndex].Value as Func<Task>;
                    var task =  tsk.Invoke();
                    await task;
                }
                return new EntityActionResult(true);
            }), "Add related item/s.", (session, instance) => {
                if (Meta.Photos)
                {
                    if (Type.HasPhotosPermissions(session))
                    {
                        return true;
                    }
                }
                if (Meta.Attachments )
                {
                    if (Type.HasAttachmentsPermissions(session))
                    {
                        return true;
                    }
                }
                if (Meta.Notes)
                {
                    if (Type.HasNotesPermissions(session))
                    {
                        return true;
                    }
                }
                if ( Meta.Comments)
                {
                    if (Type.HasCommentsPermissions(session))
                    {
                        return true;
                    }
                }
                if (Meta.Tasks)
                {
                    if (Type.HasTasksPermissions(session))
                    {
                        return true;
                    }
                }
                var logic = (instance as BaseEntity).Logic(session);
                foreach (var nav in logic.GetNavigationLists())
                {
                    var meta = nav.Meta();
                    var navType = nav.PropertyType.GenericTypeArguments[0];
                    var slogic = navType.GetBaseEntityLogic();
                    if (meta.CanAddNav && navType.HasCreatePermissions(session))
                    {
                        return true;
                    }
                }
                return false;
            });

           
            CoreLogic.TypeActions.RegisterTypeAction(Type, new CoreLogic.TypeActions.EntityInstanceAction("QR Code Sheet", WebIcon.Duotone.qrcode, async (ui, instance) => {
                var amount = await ui.InputDialogue("QR Code sheet", "How many QR codes poages would you like to generate?", "Total Pages", InputDialogueInputType.Text, "Number of codes..", "3", "Download", "Cancel", SizeType.Small);
                await ui.ShowLoading();
                if (amount.Confirmed)
                {
                    var codes = new List<Guid>();
                    var pages = amount.Inputs[0].GetValue<int>();
                    if (pages < 1) { pages = 1; }
                    var count = pages * 6;
                    while (count > 0)
                    {
                        codes.Add(Guid.NewGuid());
                        count--;
                    }

                    var v = AppDomain.CurrentDomain.BaseDirectory + "/Templates/QR/Sheet.html";
                    var template = System.IO.File.ReadAllText(v);
                    var itemtemplate = System.IO.File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + "/Templates/QR/Code.html");
                    var items = "";
                    var pi = 0;
                    foreach (var page in codes.Chunk(6))
                    {
                        if(pi > 0)
                        {
                            items += "<div style='page-break-before:always;margin-bottom:20px;'></div>";
                        }
                        foreach (var code in page)
                        {
                            var complex = new ComplexQRModel() { Generic = true, Id = code, EntityType = Type.Name };
                            var image = QRCodes.GenerateQRCodeBase64DataUrl(JsonConvert.SerializeObject(complex, Formatting.None));
                            var item = itemtemplate.Replace("[image]", image).Replace("[width]", "4");
                            items += item;
                        }
                        pi++;
                    }
                    template = template.Replace("[codes]", items).Replace("[type]", Type.Meta().Name);
                    var doc = PDF.HtmlToPDF(template, 1080, 1920, 0);
                    await ui.DownloadFile("QRCodes.pdf", doc);
                    await ui.HideLoading();
                }
                return new EntityActionResult(true);
            }), "Generates a printable sheet of QR codes.", (session, instance) => {
                if (Meta.QRCode)
                {
                    return true;
                }
                return false;
            });

           
        }

        public async Task AddQR(IUserInteraction ui, object instance)
        {
            var scan = await ui.Scan(new ScanDialogueModel("Add a QR Code", ""));
            if (scan.Confirmed)
            {
                var e = (BaseEntity)instance;
                var logic = e.Logic(ui.Session);
                var added = await logic.AddQRCode(scan.Result);
                if (added)
                {
                    await ui.IconAlert("Success", "The QR code has been successfully tagged to this item.", WebIcon.Duotone.CheckCircle, "Ok", ColorType.Success);
                }
                else
                {
                    await ui.IconAlert("Error", "Unable to tag this QR code as it is currently tagged to another item on the system.", WebIcon.Duotone.ExclamationTriangle, "Ok", ColorType.Danger);
                }
            }
        }

        public async Task AddTask(IUserInteraction ui, object instance)
        {
            var model = instance as BaseEntity;
            var logic = (instance as BaseEntity).Logic(ui.Session);
            var create = await ui.CreateEntity<TaskListItem>(false, true);
            create.ModelId = model.Id;
            create.ModelType = model.GetType().Name;
            ui.Session.SaveChanges();
        }
        public async Task AddNote(IUserInteraction ui, BaseEntity instance)
        {
            var note = (Note)(await ui.CreateEntity(typeof(Note), false, false, null));
            if (note != null)
            {
                note.ModelId = instance.Id;
                note.ModelType = instance.GetType().Name;
                ui.Session.Data.PushChanges();
                instance.Logic(ui.Session).NoteAdded(note);
            }

        }
        public async Task AddAttachment(IUserInteraction ui, BaseEntity instance)
        {
            var added = await ui.CreateEntity<Attachment>(false, false);
            if (added.File == null || !added.File.HasFile) { ui.Session.Data.Remove(added);ui.Session.Data.PushChanges();added = null; }
            if (added != null)
            {
                added.ModelType = instance.GetType().Name;
                added.ModelId = instance.Id;
                ui.Session.SaveChanges();
                instance.Logic(ui.Session).AttachmentAdded(added);
            }
        }
        public async Task AddComment(IUserInteraction ui, BaseEntity instance)
        {
            var message = await ui.InputDialogue("Add Comment", "", "Comment", InputDialogueInputType.MultilineText);
            if(message.Confirmed)
            {
                var logic = instance.Logic(ui.Session);
                await logic.Comment(message.GetValue<string>(0));
            }
        }
        public async Task AddPerson(IUserInteraction ui, object instance)
        {
            var logic = (instance as BaseEntity).Logic(ui.Session);
            var users = TaggablePeople(ui.Session, instance as BaseEntity);
            var user = await ui.UserPicker("Add Person", users);
            if (user.Confirmed)
            {
                var userT = await logic.TagUser(users.First(f => f.Id == user.User.Id));
                logic.TaggedUserAdded(userT);
                (instance as BaseEntity).GetBaseEntityLogic().OnPersonRemoved(ui.Session, (instance as BaseEntity), userT);
            }
        }

        public virtual async Task<EntityActionResult> SendToAccountsSystem(IUserInteraction ui, BaseEntity instance)
        {/*
            await ui.ShowLoading();
            try
            {
                var logic = instance.GetBaseEntityLogic();
                var accounting = new AccountingLogic(ui.Session).CurrentPlatform();
                if(accounting != null)
                {
                    if (instance is IAccountingContact contact)
                    {
                        var contactModel = logic.GetAccountingContactModel(ui.Session, instance);
                        if (contact.AccountingId == null || contact.AccountingId == "")
                        {
                            var ret = await accounting.CreateContact(contactModel);
                            contact.AccountingId = ret.ContactID;
                        }
                        else
                        {

                        }
                    }
                    else if (instance is IAccountingInvoice invoice)
                    {
                        var invoiceModel = logic.GetAccountingInvoiceModel(ui.Session, instance, false);
                        if (invoice.AccountingId == null || invoice.AccountingId == "")
                        {
                            var ret = await accounting.CreateInvoice(invoiceModel);
                            invoice.AccountingId = ret.InvoiceID;
                        }
                        else
                        {

                        }
                    }
                    else if (instance is IAccountingExpenseClaim claim)
                    {
                        var claimModel = logic.GetAccountingExpenseClaimModel(ui.Session, instance, false);
                        if (claim.AccountingId == null || claim.AccountingId == "")
                        {
                            var ret = await accounting.CreateExpenseClaim(claimModel);
                            claim.AccountingId = ret.InvoiceID;
                        }
                        else
                        {

                        }
                    }
                    else if (instance is IAccountingBill bill)
                    {
                        var billModel = logic.GetAccountingInvoiceModel(ui.Session, instance, true);
                        if(bill.AccountingId == null || bill.AccountingId == "")
                        {
                            var ret = await accounting.CreateBill(billModel);
                            bill.AccountingId = ret.InvoiceID;
                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        await ui.HideLoading();
                        await ui.Error("Error", "The system has passed an unknown accounting entity type.");
                    }
                    ui.Session.SaveChanges();
                }
                else
                {
                    await ui.HideLoading();
                    await ui.Error("Error", "The accounts system does not appear to be configured.");
                }
            }
            catch(Exception e) {
                await ui.HideLoading();
                await ui.Error("Error", "Error during sync with accounts system." + e.Message + e.StackTrace);
            }
            await ui.HideLoading();*/
            return new EntityActionResult(true);
        }

        public async Task AddPhoto(IUserInteraction ui, object instance)
        {
            var img = await ui.RequestImage(new RequestImageModel()
            {
                AllowCamera = true,
                AllowCropping = true,
                AllowSavedImage = true,
                AskToSave = false,
                MaxDimension = 1500,
                Title = "Add Photo"
            });
            if (img.Confirmed)
            {
                var entity = instance as BaseEntity;
                var logic = entity.Logic(ui.Session);
                await logic.AddPhoto(img.ImagesAsBytes(), img.Filename);                

                var another = await ui.Dialogue("Success", "Your photo has been added.", "Done", "Add Another");
                if(!another.Confirmed)
                {
                    await AddPhoto(ui, instance);
                }
            }
        }
        public string CommunicationIcon(CommunicationMethods method)
        {
            switch (method)
            {
                case CommunicationMethods.Email:
                    return "fad fa-envelope-open-text";
                case CommunicationMethods.SMS:
                    return "fad fa-sms";
                case CommunicationMethods.Push:
                    return "fad fa-mobile-alt";
            }
            return "fad fa-circle";
        }

        public virtual void Setup()
        {

        }

        public virtual ValidationResponse PropertyIsValid(ISessionService session, BaseEntity entity, string propertyName)
        {
            var prop = entity.GetType().GetProperty(propertyName);
            if(prop.GetCustomAttribute(typeof(RequiredNonDB)) != null)
            {
                var val = prop.GetValue(entity);
                if(val == null)
                {
                    return new ValidationResponse() { Errors = new List<string>() { "The " + prop.Meta().DisplayName + " field is required." } };
                }
                if (val != null && val is string && val.ToString().Trim() == "")
                {
                    return new ValidationResponse() { Errors = new List<string>() { "The " + prop.Meta().DisplayName + " field is required." } };
                }
            }

            return null;
        }

        public virtual bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            return false;
        }

        public virtual bool PropertyIsReadOnly(ISessionService session, BaseEntity entity, string propertyName)
        {
            return false;
        }

        public virtual BaseEntity GetModel(BaseDB db, ISessionService session, Guid id, bool includeParents = false)
        {
            return db.GetTypedModel(DefaultQuery(db, session), typeof(T).Name, id, includeParents);
        }

        public virtual BaseEntity GetModel(BaseDB db, ISessionService session, string id, bool includeParents = false)
        {
            return GetModel(db, session, new Guid(id), includeParents);
        }

        public virtual IQueryable<BaseEntity> GetModels(BaseDB db, ISessionService session, bool includeParents = false)
        {
            return DefaultQuery(db, session, includeParents);
        }

        public virtual IQueryable<BaseEntity> DefaultQuery(BaseDB db, ISessionService session, bool includeParents = false)
        {
            var q = db.GetTypedModels(typeof(T).Name, includeParents);
            return PermissionedQuery(q, db, session, includeParents, Type);
        }

        public static IQueryable<BaseEntity> PermissionedQuery(IQueryable<BaseEntity> q, BaseDB db, ISessionService session, bool includeParents, Type type)
        {
            var originalq = q;
            
            var adminPerm = session.DataPermissions.AdminPermission(type.Name);
            var listAllPErm = session.DataPermissions.ListPermission(type.Name);
            if (!session.IsAdmin && !session.IsInRole(adminPerm.Role) && !session.IsInRole(listAllPErm.Role))
            {

                if (type.HasListAssignedToPermissions(session) && type.HasListMinePermissions(session))
                {
                    var user = session.CurrentUser;
                    q = q.Where(w => w.AssignedTo.Id == user.Id || w.Creator.Id == user.Id);
                }
                else if (type.HasListMinePermissions(session))
                {
                    var user = session.CurrentUser;
                    q = q.Where(w => w.Creator.Id == user.Id);
                }
                else if (type.HasListTaggedPermissions(session))
                {
                    var tags = session.Data.Set<TaggedUser>()
                        .Where(w => w.ModelType == type.Name && w.UserId == session.CurrentUser.Id)
                        .Select(s => s.ModelId).ToList();
                    q = q.Where(w => tags.Contains(w.Id));
                }
                else if (type.HasListAssignedToPermissions(session))
                {
                    var user = session.CurrentUser;
                    q = q.Where(w => w.AssignedTo.Id == user.Id);
                }
                else if (type.HasListOrgPermissions(session))
                {
                    var user = session.CurrentUser;
                    var org = user.Org;
                    if (org == null)
                    {
                        q = q.Where(w => w.Creator.Id == user.Id);
                    }

                    if (type.GetProperties().Where(w => w.PropertyType.IsAssignableFrom(typeof(Organisation))).Any())
                    {
                        var p = type.GetProperties().Where(w => w.PropertyType.IsAssignableFrom(typeof(Organisation)))
                            .First();
                        var sq = String.Format(p.Name + ".Id = @0 OR Creator.Id = @1");
                        q = q.Where(sq, org.Id, user.Id);
                    }
                    else
                    {
                        q = q.Where(w => w.Creator.Id == user.Id || w.Creator.Org.Id == org.Id);
                    }
                }
                else if (type.HasListDepartmentPermissions(session))
                {
                    var dep = session.CurrentUser.Department;
                    q = q.Where(w => w.Creator.Department == dep);
                }
                else if (type.HasListTeamPermissions(session))
                {
                    var user = session.CurrentUser;
                    var manager = session.CurrentUser.Manager;
                    if (manager != null)
                    {
                        q = q.Where(w =>
                            w.Creator.Id == user.Id ||
                            (w.Creator.Manager != null && w.Creator.Manager.Id == manager.Id) ||
                            (w.Creator.Manager != null && w.Creator.Id == manager.Id));
                    }
                    else
                    {
                        q = q.Where(w => w.Creator.Id == user.Id);
                    }
                }
            }
            else
            {
                q = q.Where(w => true);
            }

            var stages = type.GetBaseEntityLogic().ProcessDefinition();
            if (stages != null && stages.Stages.Any())
            {
                var found = new List<EntityProcess.Stage>();
                foreach (var stage in stages.Stages)
                {
                    if (type.HasProcessStageDataFilterPermissionsPermissions(stage, session))
                    {
                        found.Add(stage);
                    }
                }

                if (found.Any())
                {
                    var prop = stages.ProcessFlagProperty;
                    var ts = found.Select(s => s.Key);
                    var qs = new List<string>();
                    foreach (var f in found)
                    {
                        qs.Add($"{prop} = {(int)f.Key}");
                    }

                    var fq = string.Join(" or ", qs);
                    q = q.CastReflected(type).Where(fq);
                }
            }
            if (q != originalq)
            {
                return q;
            }
            return q.Where(f => false);
        }

        public virtual void OnModelCreating(ModelBuilder builder)
        {

        }

        public virtual void OnCommentAdded(ISessionService session, BaseEntity entity, Comment comment)
        {

        }

        public virtual void BeforeDelete(ISessionService session, BaseEntity entity)
        {

        }

        public virtual void AfterDelete(ISessionService session, BaseEntity entity)
        {
            
        }

        public virtual void BeforeCreate(ISessionService session, BaseEntity entity)
        {

        }

        public virtual void AfterCreate(ISessionService session, BaseEntity entity)
        {

        }

        public virtual void OnSave(ISessionService session, BaseEntity entity)
        {
            if (entity is Comment)
            {
                var c = entity as Comment; 
                session.Data.Entry(entity).Navigation(nameof(c.Parent)).Load();
                BaseEntity parent = null;
                if (c.Parent != null)
                {
                    parent = session.GetModel(c.Parent.ModelType, c.Parent.ModelId);
                }
                else
                {
                    parent = session.GetModel(c.ModelType, c.ModelId);
                }
                parent.GetBaseEntityLogic().OnCommentUpdated(session, parent, c);
            }
        }

        public virtual void OnUpdateOrCreate(ISessionService session, BaseEntity entity)
        {

        }

        public virtual void OnAfterChildCreated(ISessionService session, BaseEntity parent, BaseEntity child)
        {

        }

        public virtual void OnAfterChildUpdated(ISessionService session, BaseEntity parent, BaseEntity child)
        {

        }

        public virtual void OnAfterChildUpdatedOrCreated(ISessionService session, BaseEntity parent, BaseEntity child)
        {

        }

        public virtual void OnPropertyChanged(ISessionService session, BaseEntity entity, PropertyInfo prop)
        {

        }

        public virtual void OnAfterChildDeleted(ISessionService session, BaseEntity parent, BaseEntity child)
        {

        }

        public virtual bool CanCreateWithParent(ISessionService session, BaseEntity parent)
        {
            return true;
        }

        public virtual bool CanCreateChild(ISessionService session, BaseEntity parent, Type childType)
        {
            return true;
        }

        public virtual bool IsReadOnly(ISessionService session, BaseEntity entity)
        {
            return false;
        }

        public virtual bool CanBeDeleted(ISessionService session, BaseEntity entity)
        {
            return entity.GetType().Meta().CanBeDeleted;
        }

        public virtual bool CanViewDetails(ISessionService session, BaseEntity entity)
        {
            return true;
        }

        public virtual string Name(BaseEntity entity)
        {
            var props = entity.GetType().GetProperties();
            if (props.Where(w => w.Name == "Name").Any()) { return props.First(w => w.Name == "Name").GetValue(entity)?.ToString() ?? "No Name"; }
            if (props.Where(w => w.Name == "Title").Any()) { return props.First(w => w.Name == "Title").GetValue(entity)?.ToString() ?? "No Title"; }
            if (props.Where(w => w.Name == "Subject").Any()) { return props.First(w => w.Name == "Subject").GetValue(entity)?.ToString() ?? "No Subject"; }
            if (props.Where(w => w.Name == "Description").Any()) { return props.First(w => w.Name == "Description").GetValue(entity)?.ToString() ?? "No Description"; }
            return "#" + entity.Key;
        }

        public virtual string GenerateKey(BaseEntity entity)
        {
            var prefix = "";
            var suffix = "";
            var prf = RandomUtility.Random.Next(1, 26);
            var sfx = RandomUtility.Random.Next(1, 26);
            if (prf == 1) { prefix = "M"; }
            if (prf == 2) { prefix = "N"; }
            if (prf == 3) { prefix = "O"; }
            if (prf == 4) { prefix = "P"; }
            if (prf == 5) { prefix = "Q"; }
            if (prf == 6) { prefix = "R"; }
            if (prf == 7) { prefix = "S"; }
            if (prf == 8) { prefix = "T"; }
            if (prf == 9) { prefix = "U"; }
            if (prf == 10) { prefix = "V"; }
            if (prf == 11) { prefix = "W"; }
            if (prf == 12) { prefix = "X"; }
            if (prf == 13) { prefix = "Y"; }
            if (prf == 14) { prefix = "Z"; }
            if (prf == 15) { prefix = "A"; }
            if (prf == 16) { prefix = "B"; }
            if (prf == 17) { prefix = "C"; }
            if (prf == 18) { prefix = "D"; }
            if (prf == 19) { prefix = "E"; }
            if (prf == 20) { prefix = "F"; }
            if (prf == 21) { prefix = "G"; }
            if (prf == 22) { prefix = "H"; }
            if (prf == 23) { prefix = "I"; }
            if (prf == 24) { prefix = "J"; }
            if (prf == 25) { prefix = "K"; }
            if (prf == 26) { prefix = "L"; }


            if (sfx == 1) { suffix = "P"; }
            if (sfx == 2) { suffix = "U"; }
            if (sfx == 3) { suffix = "S"; }
            if (sfx == 4) { suffix = "A"; }
            if (sfx == 5) { suffix = "T"; }
            if (sfx == 6) { suffix = "L"; }
            if (sfx == 7) { suffix = "M"; }
            if (sfx == 8) { suffix = "X"; }
            if (sfx == 9) { suffix = "Y"; }
            if (sfx == 10) { suffix = "E"; }
            if (sfx == 11) { suffix = "W"; }
            if (sfx == 12) { suffix = "Q"; }
            if (sfx == 13) { suffix = "B"; }
            if (sfx == 14) { suffix = "C"; }
            if (sfx == 15) { suffix = "V"; }
            if (sfx == 16) { suffix = "J"; }
            if (sfx == 17) { suffix = "D"; }
            if (sfx == 18) { suffix = "Z"; }
            if (sfx == 19) { suffix = "H"; }
            if (sfx == 20) { suffix = "O"; }
            if (sfx == 21) { suffix = "I"; }
            if (sfx == 22) { suffix = "N"; }
            if (sfx == 23) { suffix = "R"; }
            if (sfx == 24) { suffix = "G"; }
            if (sfx == 25) { suffix = "F"; }
            if (sfx == 26) { suffix = "K"; }

            Thread.Sleep(1);
            byte[] buffer = Guid.NewGuid().ToByteArray();
            var FormNumber = BitConverter.ToUInt32(buffer, 0) ^ BitConverter.ToUInt32(buffer, 4) ^ BitConverter.ToUInt32(buffer, 8) ^ BitConverter.ToUInt32(buffer, 12);
            return prefix + suffix + "-" + FormNumber.ToString("X");
        }

        public virtual List<ResultDataEntry> SearchResultDescription(ISessionService session, BaseEntity entity)
        {
            var meta = entity.GetType().Meta();
            var ret = new List<ResultDataEntry>();
            var tableForm = meta.TableForm();
            foreach (var t in tableForm.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries))
            {
                var proper = entity.GetType().GetProperty(t);
                var val = proper.GetValue(entity);
                if (val != null)
                {
                    ret.Add(new ResultDataEntry() { Name = proper.Meta().DisplayName, Value = val.ToViewString(), Icon = proper.Meta().Icon });
                }
            }
            return ret;
        }

        public virtual string CreateFormFields(ISessionService session, BaseEntity entity)
        {
            var properties = entity.GetType().GetProperties().Where(w => !w.Meta().Private).Select(s => new { Property = s, Meta = s.Meta() });
            var edit = properties.Where(w => w.Meta.ShowOnCreate).ToList();
            if (edit.Any())
            {
                return String.Join(",", edit.Select(s => s.Property.Name));
            }
            var props = properties.Select(s => s.Property).Where(w => !w.Meta().Private);

            return String.Join(",", props.Select(s => s.Name));
        }

        public virtual string InfoFormFields(ISessionService session, BaseEntity entity)
        {

            var properties = entity.GetType().GetProperties().Where(w => !w.Meta().Private).Select(s => new { Property = s, Meta = s.Meta() });
            var info = properties.Where(w => w.Meta.ShowOnInfo).ToList();
            if (info.Any())
            {
                return String.Join(",", info.Select(s => s.Property.Name));
            }
            var props = properties.Select(s => s.Property).Where(w => !w.Meta().Private);
            return String.Join(",", props.Select(s => s.Name));

        }

        public virtual string EditFormFields(ISessionService session, BaseEntity entity)
        {

            var properties = entity.GetType().GetProperties().Where(w => !w.Meta().Private).Select(s => new { Property = s, Meta = s.Meta() });
            var edit = properties.Where(w => w.Meta.ShowOnEdit).ToList();
            if (edit.Any())
            {
                return String.Join(",", edit.Select(s => s.Property.Name));
            }
            var props = properties.Select(s => s.Property).Where(w => !w.Meta().Private);
            return String.Join(",", props.Select(s => s.Name));

        }

        public virtual string Url(ISessionService session, BaseEntity entity)
        {
            return "/core/" + entity.GetType().Name.ToLower() + "/details/" + entity.Id;
        }

        public virtual string QRCodeUrl(ISessionService session, BaseEntity entity)
        {
            var complex = new ComplexQRModel() { Generic = false, Id = entity.Id, EntityType = Type.Name, Url = Settings.Current().Platform.RootUrl + Url(session, entity) };
            var image = QRCodes.GenerateQRCodeBase64DataUrl(JsonConvert.SerializeObject(complex, Formatting.None));
            return image;
            return QRCodes.GenerateQRCodeUrl(Settings.Current().Platform.RootUrl + Url(session,entity));
        }

        public virtual TableRowStatusIndicator TableStatusIndicator(ISessionService session, BaseEntity entity)
        {
            return null;
        }

        public virtual async Task<EntityScanResults> Scanned(ISessionService session, string data)
        {
            Guid guidParsed = default(Guid);
            int intParsed = -1;
            BaseEntity model = null;
            bool foundGeneric = false;
            if(data.Contains("http") && data.Contains("/core/"))
            {
                data = data.Split('/').Last().Split('?').First();
            }
            if (Guid.TryParse(data, out guidParsed))
            {
                var exists = session.Data.GetTypedModel(Type.Name, guidParsed.ToString());
                if (exists != null)
                {
                    model = exists;
                }
            }
            else if(int.TryParse(data, out intParsed))
            {
                var exists = session.Data.GetTypedModel(Type.Name, intParsed);
                if (exists != null)
                {
                    model = exists;
                }
            }
            else if(data.Length < 200 && session.Data.Set<AdditionalReference>().Any(w => w.Reference == data))
            {
                var first = session.Data.Set<AdditionalReference>().First(w => w.Reference == data);
                model = session.GetModel(first.ModelType, first.ModelId, false);
            }
            else
            {
                try
                {
                    var complexModel = JsonConvert.DeserializeObject<ComplexQRModel>(data);
                    if(complexModel.Ref != null || complexModel.Id != null || complexModel.Key != null)
                    {
                        if(complexModel.Ref != null)
                        {
                            model = session.Data.GetTypedModel(complexModel.EntityType, complexModel.Ref.Value);
                        }
                        else if(complexModel.Id != null)
                        {
                            model = session.Data.GetTypedModel(Type.Name, complexModel.Id.Value.ToString());
                            if(model == null)
                            {
                                var first = session.Data.Set<AdditionalReference>().FirstOrDefault(w => w.Reference == complexModel.Id.ToString());
                                if(first != null)
                                {
                                    model = session.GetModel(first.ModelType, first.ModelId, false);
                                }
                            }
                        }
                        else
                        {
                            model = session.Data.GetTypedModel(Type.Name, complexModel.Key);
                        }
                    }
                }
                catch { }
            }
            if (model != null)
            {
                return new EntityScanResults()
                {
                    Items = new List<EntityScanResults.Item>() { new EntityScanResults.Item() { Action = EntityScanResults.ActionType.ViewDetails, Type = Type.Name, Description = "View Details", Id = model.Id } }
                };
            }
            return new EntityScanResults() { Message = "No Results found.", Title = "No Results.", ShowMessage = true };
        }

        public virtual List<CommunicationOption> CommunicationOptions(ISessionService session, BaseEntity parent)
        {
            var props = parent.GetType().GetProperties().Where(w => w.GetCustomAttribute(typeof(DataTypeAttribute)) != null).Select(s => new { DataType = (DataTypeAttribute)s.GetCustomAttribute(typeof(DataTypeAttribute)), Prop = s }).Where(w => w.DataType.DataType == DataType.EmailAddress || w.DataType.DataType == DataType.PhoneNumber).ToList();
            var ret = new List<CommunicationOption>();
            foreach(var prop in props)
            {
                var val = prop.Prop.GetMethod.Invoke(parent, null)?.ToString();
                if(val != null && val != "")
                {
                    if (prop.DataType.DataType == DataType.PhoneNumber)
                    {
                        ret.Add(new CommunicationOption() {
                             EntityId = parent.Id.ToString(),
                              Method = CommunicationMethods.SMS,
                               Name = val + " [" + prop.Prop.Meta().DisplayName + "]",
                                Value = val
                        });
                    }
                    if (prop.DataType.DataType == DataType.EmailAddress)
                    {
                        ret.Add(new CommunicationOption()
                        {
                            EntityId = parent.Id.ToString(),
                            Method = CommunicationMethods.Email,
                            Name = val + " [" + prop.Prop.Meta().DisplayName + "]",
                            Value = val
                        });
                    }
                }
            }
            return ret;
        }

        public virtual IQueryable<ImageAttachment> GetImages(BaseDB db, BaseEntity entity)
        {
            var type = entity.GetType().Name;
            return db.Set < ImageAttachment>().Where(w => w.ModelType == type && w.ModelId == entity.Id);
        }

        public virtual int GetImagesCount(BaseDB db, BaseEntity entity)
        {
            try
            {
                var type = entity.GetType().Name;
                return db.Set<ImageAttachment>().Count(w => w.ModelType == type && w.ModelId == entity.Id);
            }
            catch
            {
                return 0;
            }
        }

        public virtual List<ListItem> GetDropdownDataSource(ISessionService session, BaseEntity entity, string property)
        {
            using(var ctx = session.NewContext())
            {
                var prop = entity.GetType().GetProperty(property);
                if (prop != null)
                {
                    if (prop.GetCustomAttribute<AccountingAccount>() != null)
                    {
                        if (Settings.Current().Features.AccountingSystem)
                        {
                            try
                            {
                                var accounts = new AccountingLogic(session).Accounts();
                                return accounts.Select(s => new ListItem(s.Name + " [" + s.Code + "]", s.AccountId)).ToList();
                            }
                            catch { }
                        }
                    }
                    if (prop.GetCustomAttribute<AccountingTaxRate>() != null)
                    {
                        if (Settings.Current().Features.AccountingSystem)
                        {
                            try
                            {
                                var accounts = new AccountingLogic(session).TaxRates();
                                return accounts.Select(s => new ListItem(s.Name, s.Type)).ToList();
                            }
                            catch { }
                        }
                    }
                    if (prop.GetCustomAttribute<Attributes.AccountingUser>() != null)
                    {
                        if (Settings.Current().Features.AccountingSystem)
                        {
                            try
                            {
                                var accounts = new AccountingLogic(session).Users();
                                return accounts.Select(s => new ListItem(s.FirstName + " " + s.LastName, s.UserID)).ToList();
                            }
                            catch { }
                        }
                    }
                    if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                    {
                        if (session.GetModels(prop.PropertyType.Name, false, ctx).Count(w => w.Meta.Description == null) > 0)
                        {
                            var all = session.GetModels(prop.PropertyType.Name, false, ctx).Where(w => w.Meta.Description == null).ToList();
                            foreach (var item in all) { item.PopulateMetaDescription(); }
                            ctx.PushChanges();
                        }
                        var ret = session.GetModels(prop.PropertyType.Name, false, ctx).Select(s => new { s.Id, s.Meta.Description }).ToList().Select(s => new ListItem(s.Description, s.Id, null)).ToList();

                        return ret;
                    }

                    if (typeof(DBUser).IsAssignableFrom(prop.PropertyType))
                    {
                        return ctx.SafeUsers.Select(s => new { s.DisplayName, s.Id }).ToList().Select(s => new ListItem(s.DisplayName, s.Id)).ToList();
                    }
                    if (prop.PropertyType.IsEnum || (Nullable.GetUnderlyingType(prop.PropertyType)?.IsEnum ?? false))
                    {
                        if ((Nullable.GetUnderlyingType(prop.PropertyType)?.IsEnum ?? false))
                        {
                            var enumType = Enum.GetNames(Nullable.GetUnderlyingType(prop.PropertyType));
                            var eTypes = enumType.Select(s => new ListItem(s.AddSpaces(), Enum.Parse(Nullable.GetUnderlyingType(prop.PropertyType), s), Enum.Parse(Nullable.GetUnderlyingType(prop.PropertyType), s).EnumIcon())).ToList();
                            eTypes.Insert(0, new ListItem("Please Select..", null, null));
                            return eTypes;
                        }
                        else
                        {
                            var enumType = Enum.GetNames(prop.PropertyType);
                            return enumType.Select(s => new ListItem(s.AddSpaces(), Enum.Parse(prop.PropertyType, s), Enum.Parse(prop.PropertyType, s).EnumIcon())).ToList();
                        }
                    }
                }


                return new List<ListItem>();
            }            
        }

        public virtual List<ListingReport> ListingReports(ISessionService session, IQueryable<BaseEntity> currentQuery)
        {
            return new List<ListingReport>();
        }

        public virtual List<EntityListCounter> RowCounters(ISessionService session, List<Guid> ids, List<BaseEntity> entities)
        {
            using (var db = session.NewContext())
            {
                var ret = new List<EntityListCounter>();
                var meta = Type.Meta();
                var showComments = meta.Comments;
                var showFiles = meta.Attachments;
                var showPhotos = meta.Photos;
                var showNotes = meta.Notes;
                var showTaggedUsers = meta.UserTagging;
                if (showComments && Type.HasCommentsPermissions(session))
                {
                    var counts = db.Set<Comment>().Where(w => w.ModelType == Type.Name && ids.Contains(w.ModelId)).Select(s => new { s.ModelId }).GroupBy(g => g.ModelId).Select(s => new { Key = s.Key, Count = s.Count() }).ToList();
                    var counter = new EntityListCounter()
                    {
                        Icon = typeof(Comment).Meta().Icon,
                        Name = "Comments",
                        Type = EntityListCounter.CounterType.Comments,
                        Rows = counts.Select(s => new EntityListCounter.Row()
                        {
                            Id = s.Key,
                            Badge = s.Count.ToString()
                        }).ToList()
                    };
                    ret.Add(counter);
                }
                if (showNotes && Type.HasNotesPermissions(session))
                {
                    var counts = db.Set<Note>().Where(w => w.ModelType == Type.Name && ids.Contains(w.ModelId)).Select(s => new { s.ModelId }).GroupBy(g => g.ModelId).Select(s => new { Key = s.Key, Count = s.Count() }).ToList();
                    var counter = new EntityListCounter()
                    {
                        Icon = typeof(Note).Meta().Icon,
                        Name = "Notes",
                        Type = EntityListCounter.CounterType.Notes,
                        Rows = counts.Select(s => new EntityListCounter.Row()
                        {
                            Id = s.Key,
                            Badge = s.Count.ToString()
                        }).ToList()
                    };
                    ret.Add(counter);
                }
                if (showTaggedUsers && Type.HasUserTagPermissions(session))
                {
                    var counts = db.Set<TaggedUser>().Where(w => w.ModelType == Type.Name && ids.Contains(w.ModelId)).Select(s => new { s.ModelId }).GroupBy(g => g.ModelId).Select(s => new { Key = s.Key, Count = s.Count() }).ToList();
                    var counter = new EntityListCounter()
                    {
                        Icon = typeof(TaggedUser).Meta().Icon,
                        Name = "People",
                        Type = EntityListCounter.CounterType.People,
                        Rows = counts.Select(s => new EntityListCounter.Row()
                        {
                            Id = s.Key,
                            Badge = s.Count.ToString()
                        }).ToList()
                    };
                    ret.Add(counter);
                }
                if (showFiles && Type.HasAttachmentsPermissions(session))
                {
                    var counts = db.Set<Attachment>().Where(w => w.ModelType == Type.Name && ids.Contains(w.ModelId)).Select(s => new { s.ModelId }).GroupBy(g => g.ModelId).Select(s => new { Key = s.Key, Count = s.Count() }).ToList();
                    var counter = new EntityListCounter()
                    {
                        Icon = typeof(Attachment).Meta().Icon,
                        Name = "Files",
                        Type = EntityListCounter.CounterType.Attachments,
                        Rows = counts.Select(s => new EntityListCounter.Row()
                        {
                            Id = s.Key,
                            Badge = s.Count.ToString()
                        }).ToList()
                    };
                    ret.Add(counter);
                }
                if (showPhotos && Type.HasPhotosPermissions(session))
                {
                    var counts = db.Set<ImageAttachment>().Where(w => w.ModelType == Type.Name && ids.Contains(w.ModelId)).Select(s => new { s.ModelId }).GroupBy(g => g.ModelId).Select(s => new { Key = s.Key, Count = s.Count() }).ToList();
                    var counter = new EntityListCounter()
                    {
                        Icon = typeof(ImageAttachment).Meta().Icon,
                        Name = "Photos",
                        Type = EntityListCounter.CounterType.Photos,
                        Rows = counts.Select(s => new EntityListCounter.Row()
                        {
                            Id = s.Key,
                            Badge = s.Count.ToString()
                        }).ToList()
                    };
                    ret.Add(counter);
                }

                //Lists
                var props = Type.GetProperties();
                var childProps = props.Where(w => w.PropertyType.GenericTypeArguments.Any()).Where(w => w.PropertyType.GenericTypeArguments[0].IsSubclassOf(typeof(BaseEntity)) || w.PropertyType.GenericTypeArguments[0].BaseType.IsSubclassOf(typeof(BaseEntity))).ToList();

                foreach (var nav in childProps)
                {
                    if (nav.Meta().ListingCounter)
                    {
                        var navType = nav.PropertyType.GenericTypeArguments[0];
                        var navMeta = navType.Meta();
                        var fProps = navType.GetProperties().Where(w => w.PropertyType == Type);
                        if (fProps.Count() == 1)
                        {
                            var fProp = navType.GetProperties().Where(w => w.PropertyType == Type).First();
                            var query = "";
                            foreach (var id in ids)
                            {
                                query += fProp.Name + ".Id == \"" + id + "\"";
                                if (id != ids.Last()) { query += " OR "; }
                            }
                            var m = db.GetTypedModels(navType.Name);
                            var counts = m.Where(query).Select(fProp.Name + ".Id").ToDynamicList().Cast<Guid>().GroupBy(g => g).ToList();
                            var counter = new EntityListCounter()
                            {
                                Icon = navMeta.Icon,
                                Name = navMeta.Plural,
                                Type = EntityListCounter.CounterType.Entity,
                                EntityType = navType.Name,
                                Rows = counts.Select(s => new EntityListCounter.Row()
                                {
                                    Id = s.Key,
                                    Badge = s.Count().ToString()
                                }).ToList()
                            };
                            ret.Add(counter);
                        }
                    }
                }
                return ret;
            }
        }

        public virtual List<EntityStage> StageProgress(ISessionService session, BaseEntity entity)
        {
            var process = ProcessDefinition();
            if(process != null)
            {
                var currentStep = process.CurrentStage(entity);
                var ret = new List<EntityStage>();

                foreach(var stagGroup in process.Stages.GroupBy(g => g.Step))
                {
                    var main = stagGroup.First();
                    var hasMultipleOptions = stagGroup.Count() > 1;
                    var complete = false;
                    if (currentStep.Step < stagGroup.Key)
                    {
                        //Previous completed step
                    }
                    if (currentStep.Step > stagGroup.Key)
                    {
                        //Previous completed step
                        complete = true;
                    }
                    if (currentStep.Step == stagGroup.Key)
                    {
                        //Previous completed step
                        complete = true;
                    }
                    if (currentStep.Step == main.Step && main != currentStep)
                    {
                        main = currentStep;
                    }
                    var stage = new EntityStage(main.Name, main.Icon.CssClass, complete) { Current = true };
                    ret.Add(stage);
                    if (complete && currentStep.Step > stagGroup.Key)
                    {
                        stage.Current = false;
                    }
                    else
                    {
                        stage.SuccessOverrideBGColor = main.CompleteColor;
                    }
                }

                return ret;
            }
            return new List<EntityStage>();
        }

        public virtual EntityProcess ProcessDefinition()
        {
            return null;
        }

        public virtual void OnNoteAdded(ISessionService session, Note note, BaseEntity entity)
        {
            
        }

        public List<EntityFunctionDetails> AvailableFunctions()
        {
            var funcs = this.GetType().GetMethods().Where(w => w.GetCustomAttribute<EntityFunction>() != null).ToList();
            return funcs.Select(s => FuncModel(s)).ToList();
        }

        private EntityFunctionDetails FuncModel(MethodInfo w)
        {
            var att = w.GetCustomAttribute<EntityFunction>();
            return new EntityFunctionDetails() {
                Name = att.Name,
                MethodName = w.Name,
                Description = att.Description,
                Icon = att.Icon             
            };
        }

        public BaseEntity GetExampleSavePayload(ISessionService session)
        {
            var i = Activator.CreateInstance(Type) as BaseEntity;
            foreach(var prop in Type.GetProperties())
            {
                if (prop.PropertyType == typeof(string))
                {
                    prop.SetValue(i, "Text value..");
                }
                if (prop.PropertyType == typeof(DateTime))
                {
                    prop.SetValue(i, DateTime.Now);
                }
                if (prop.PropertyType == typeof(TimeSpan))
                {
                    prop.SetValue(i, TimeSpan.FromSeconds(999));
                }
                if (prop.PropertyType == typeof(Guid))
                {
                    prop.SetValue(i, Guid.NewGuid());
                }
                if (prop.PropertyType == typeof(int))
                {
                    prop.SetValue(i, 999);
                }
                if (prop.PropertyType == typeof(decimal))
                {
                    prop.SetValue(i, (decimal)999.99);
                }
                if (prop.PropertyType == typeof(float))
                {
                    prop.SetValue(i, (float)999.99);
                }
                if (prop.PropertyType == typeof(long))
                {
                    prop.SetValue(i, (long)999);
                }
            }
            return i;
        }

        public virtual bool AllowListingCreate(ISessionService session, BaseEntity parent)
        {
            if (Type == typeof(DynamicEntity))
            {
                return true;
            }
            else
            {
                if (Type.Meta().CanBeCreated)
                {
                    if (parent != null)
                    {
                        var parentLogic = parent.GetType().GetBaseEntityLogic();
                        var childLogic = Type.GetBaseEntityLogic();
                        if (parentLogic.CanCreateChild(session, parent as BaseEntity, Type) && childLogic.CanCreateWithParent(session, parent as BaseEntity))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    return true;
                }
                return false;
            }
        }

        public virtual async Task CreateEntity(IUserInteraction ui, BaseEntity parent)
        {
            var successPopup = true;
            var offerRedirect = true;
            if (Type.Meta().DisableDetailsPage)
            {
                offerRedirect = false;
            }
            await ui.CreateEntity(Type, offerRedirect, successPopup, parent);            
        }

        public virtual void BeforeRenderCreateForm(ISessionService session, BaseEntity entity, BaseEntity parent)
        {
           
        }

        public virtual void BeforeRenderEditForm(ISessionService session, BaseEntity entity)
        {
            
        }

        public virtual async Task<bool> DeleteEntity(IUserInteraction ui, BaseEntity entity)
        {
            var result = await ui.DeleteEntity(entity);
            return result;
        }

        public virtual bool CanDelete(ISessionService session, BaseEntity entity)
        {
            return true;
        }

        public Invoice GetAccountingInvoiceModel(ISessionService session, BaseEntity instance, bool isBill)
        {
            var invoice = new Invoice();

            foreach (var prop in Type.GetProperties().Select(s => new { Property = s, Field = s.GetCustomAttribute<AccountingField>() }).Where(w => w.Field != null))
            {
                if (prop.Field.Type == AccountingFieldType.ContactId)
                {
                    var val = prop.Property.GetValue(instance);
                    if (val is string) { invoice.Contact = new Contact() { ContactID = val as string }; }
                    if (val is IAccountingEntity contactid) { invoice.Contact = new Contact() { ContactID = contactid.AccountingId }; }
                }
                if (prop.Field.Type == AccountingFieldType.DueDate)
                {
                    var val = prop.Property.GetValue(instance);
                    invoice.DueDate = (DateTime)val;
                }
                if (prop.Field.Type == AccountingFieldType.InvoiceDate)
                {
                    var val = prop.Property.GetValue(instance);
                    invoice.Date = (DateTime)val;
                }
                if (prop.Field.Type == AccountingFieldType.Number)
                {
                    var val = prop.Property.GetValue(instance)?.ToString();
                    invoice.InvoiceNumber = val;
                }
                if (prop.Field.Type == AccountingFieldType.Reference)
                {
                    var val = prop.Property.GetValue(instance)?.ToString();
                    invoice.Reference = val;
                }
                if (prop.Field.Type == AccountingFieldType.LineItems)
                {
                    session.Data.Entry(instance).Navigation(prop.Property.Name).Load();
                    var val = prop.Property.GetValue(instance)as IList;
                    var lines = val.Cast<object>();
                    foreach(var line in lines)
                    {
                        var lineModel = new LineItem();
                        invoice.LineItems.Add(lineModel);
                        foreach(var lineProp in line.GetType().GetProperties().Select(s => new { Property = s, Field = s.GetCustomAttribute<AccountingField>() }).Where(w => w.Field != null))
                        {
                            if (lineProp.Field.Type == AccountingFieldType.Quanitity)
                            {
                                lineModel.Quantity = (int)lineProp.Property.GetValue(line);
                            }
                            if (lineProp.Field.Type == AccountingFieldType.UnitCost)
                            {
                                lineModel.UnitAmount = (decimal)lineProp.Property.GetValue(line);
                            }
                            if (lineProp.Field.Type == AccountingFieldType.AccountId)
                            {
                                lineModel.AccountID = lineProp.Property.GetValue(line)?.ToString();
                            }
                            if (lineProp.Field.Type == AccountingFieldType.TaxType)
                            {
                                lineModel.TaxType = lineProp.Property.GetValue(line)?.ToString();
                            }
                            if (lineProp.Field.Type == AccountingFieldType.Name)
                            {
                                lineModel.Description = lineProp.Property.GetValue(line)?.ToString();
                            }
                        }
                    }
                }
            }

            return invoice;
        }

        public Contact GetAccountingContactModel(ISessionService session, BaseEntity instance)
        {
            var contact = new Contact();

            foreach(var prop in Type.GetProperties().Select(s => new { Property = s, Field = s.GetCustomAttribute<AccountingField>() }).Where(w => w.Field != null))
            {
                if (prop.Field.Type == AccountingFieldType.Name)
                {
                    contact.Name = prop.Property.GetValue(instance)?.ToString();
                }
                if (prop.Field.Type == AccountingFieldType.Email)
                {
                    contact.EmailAddress = prop.Property.GetValue(instance)?.ToString();
                }
                if (prop.Field.Type == AccountingFieldType.Phone)
                {
                    contact.ContactNumber = prop.Property.GetValue(instance)?.ToString();
                }
            }

            return contact;
        }

        public ExpenseClaim GetAccountingExpenseClaimModel(ISessionService session, BaseEntity instance, bool v)
        {
            var claim = new ExpenseClaim();
            /*
            foreach (var prop in Type.GetProperties().Select(s => new { Property = s, Field = s.GetCustomAttribute<AccountingField>() }).Where(w => w.Field != null))
            {
                if (prop.Field.Type == AccountingFieldType.ContactId)
                {
                    var val = prop.Property.GetValue(instance);
                    if (val is string) { claim.Contact = new Contact() { ContactID = val as string }; }
                    if (val is IAccountingEntity contactid) { claim.Contact = new Contact() { ContactID = contactid.AccountingId }; }
                }
                if (prop.Field.Type == AccountingFieldType.DueDate)
                {
                    var val = prop.Property.GetValue(instance);
                    claim.DueDate = (DateTime)val;
                }
                if (prop.Field.Type == AccountingFieldType.InvoiceDate)
                {
                    var val = prop.Property.GetValue(instance);
                    claim.Date = (DateTime)val;
                }
                if (prop.Field.Type == AccountingFieldType.Number)
                {
                    var val = prop.Property.GetValue(instance)?.ToString();
                    claim.InvoiceNumber = val;
                }
                if (prop.Field.Type == AccountingFieldType.Reference)
                {
                    var val = prop.Property.GetValue(instance)?.ToString();
                    claim.Reference = val;
                }
                if (prop.Field.Type == AccountingFieldType.LineItems)
                {
                    session.Data.Entry(instance).Navigation(prop.Property.Name).Load();
                    var val = prop.Property.GetValue(instance) as IList;
                    var lines = val.Cast<object>();
                    foreach (var line in lines)
                    {
                        var lineModel = new LineItem();
                        claim.LineItems.Add(lineModel);
                        foreach (var lineProp in line.GetType().GetProperties().Select(s => new { Property = s, Field = s.GetCustomAttribute<AccountingField>() }).Where(w => w.Field != null))
                        {
                            if (lineProp.Field.Type == AccountingFieldType.Quanitity)
                            {
                                lineModel.Quantity = (int)lineProp.Property.GetValue(line);
                            }
                            if (lineProp.Field.Type == AccountingFieldType.UnitCost)
                            {
                                lineModel.UnitAmount = (decimal)lineProp.Property.GetValue(line);
                            }
                            if (lineProp.Field.Type == AccountingFieldType.AccountId)
                            {
                                lineModel.AccountID = lineProp.Property.GetValue(line)?.ToString();
                            }
                            if (lineProp.Field.Type == AccountingFieldType.TaxType)
                            {
                                lineModel.TaxType = lineProp.Property.GetValue(line)?.ToString();
                            }
                            if (lineProp.Field.Type == AccountingFieldType.Name)
                            {
                                lineModel.Description = lineProp.Property.GetValue(line)?.ToString();
                            }
                        }
                    }
                }
            }
            */
            return claim;
        }

        public virtual string OverrideTableForm(ISessionService session, BaseEntity parent, string fields)
        {
            return fields;
        }

        public virtual void OnPersonAdded(ISessionService session, BaseEntity entity, TaggedUser person)
        {
            
        }

        public virtual void OnPersonRemoved(ISessionService session, BaseEntity entity, TaggedUser person)
        {
           
        }

        public virtual List<DBUser> TaggablePeople(ISessionService session, BaseEntity instance)
        {
            using (var db = session.NewContext())
            {
                var logic = (instance as BaseEntity).Logic(session);
                var mapped = logic.TaggedUsers().Select(s => s.UserId).ToList();
                var users = db.SafeUsers.Include(s => s.Tenant).Where(w => !mapped.Contains(w.Id)).ToList();
                return users;
            }
        }

        public virtual List<DBUser> TaggablePeople(ISessionService session)
        {
            using (var db = session.NewContext())
            {
                var users = db.SafeUsers.Include(s => s.Tenant).ToList();
                return users;
            }
        }

        public virtual List<KanbanItemModel> KanbanModel(ISessionService session, List<BaseEntity> entities)
        {
            using (var db = session.NewContext())
            {
                var item = entities.Select(entity => new KanbanItemModel() { Url = entity.Logic(session).Url, Id = entity.Id.ToString(), Description = entity.Meta.Description, Title = "#" +entity.Key , Model = entity }).ToList();
                var ids = entities.Select(s => s.Id).ToList();
                var typeName = Type.Name;

                var assigneees = db.Set<TaggedUser>().Where(w => w.ModelType == typeName && ids.Contains(w.ModelId)).Select(s => new { s.UserId, s.ModelId }).AsNoTracking().ToList();
                var assigneeesIds = assigneees.Select(s => s.UserId.ToString()).ToList();
                var assigneeesUsers = session.Data.Users.Where(w => assigneeesIds.Contains(w.Id)).ToList();
                var images = db.Set<ImageAttachment>().Where(w => ids.Contains(w.ModelId)).Select(s => new { s.Image, s.ModelId }).AsNoTracking().ToList();
                var couters = RowCounters(session, ids, entities);

                foreach (var ret in item)
                {
                    var task = ret.Model as BaseEntity;
                    ret.Title = task.Key;
                    ret.Description = task.Meta.Description;

                    foreach (var counter in couters)
                    {
                        var row = counter.Rows.FirstOrDefault(f => f.Id == task.Id);
                        if (row != null)
                        {
                            ret.Counters.Add(new KanbanItemModel.Counter() { Badge = row.Badge, Icon = counter.Icon, Help = counter.Name });
                        }
                    }

                    var ass = assigneees.Where(w => w.ModelId == task.Id).Select(s => assigneeesUsers.FirstOrDefault(f => f.Id == s.UserId)).ToList();
                    var pics = images.Where(w => w.ModelId == task.Id).ToList();
                    ret.Images.AddRange(pics.Select(s => new EntityImage() { ThumbUrl = session.ConvertToWebPath(s.Image.ThumbnailFilePath) }));
                    ret.Users.AddRange(ass.Select(s => s.ToModel()));

                }
                return item;
            }
        }

        public List<DashboardItem> DashboardItems(ISessionService session, BaseEntity entity)
        {
            var uifactory = BaseDB.LoaddedAssemblies().FirstOrDefault(f => f.FullName.Contains("MoltenCore.Web.UI")).DefinedTypes.FirstOrDefault(f => f.Name == "UIFactory");
            var items = uifactory.GetMethod("DashboardItems").Invoke(null, new object[] { Type, session }) as List<DashboardItem>;
            return items;
        }

        public virtual GantModel GetGanttModels(ISessionService session, IQueryable<BaseEntity> entities)
        {
            return new GantModel();
        }

        public virtual void LoadNavigationProperties(ISessionService session, BaseEntity entity)
        {
            var navs = entity.Logic(session).GetNavigationModels();
            foreach(var nav in navs)
            {
                var currentValue = nav.GetValue(entity);
                if(currentValue == null)
                {
                    if(!session.Data.Entry(entity).Navigation(nav.Name).IsLoaded)
                    {
                        session.Data.Entry(entity).Navigation(nav.Name).Load();
                    }
                }
            }
        }

        public virtual void OnCommentDeleted(ISessionService session, BaseEntity entity, Comment comment)
        {
           
        }

        public virtual void OnCommentUpdated(ISessionService session, BaseEntity entity, Comment comment)
        {
            
        }
    }
}
