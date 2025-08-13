using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Logic;
using MoltenCore.Utility;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI.Components.Admin;
using MoltenCore.Web.UI.Components.Core;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.DynamicLinq;
using static MoltenCore.Web.UI.ChartHelpers.CountGroupModel;
using System.Linq.Dynamic.Core;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Web.UI.ViewModels.ModalStack;
using MoltenCore.Web.UI.ViewModels;
using MoltenCore.Web.UI.Components.User;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities.Tasks;
using MoltenCore.Web.UI.Components.RefData;

namespace MoltenCore.Web.UI
{
    public class UIFactory
    {
        private MethodInfo GetStaticMethod(string type, string name, BaseDB db)
        {
            var pocoType = BaseDB.GetDBTypeFromName(type);
            return pocoType.GetMethod(name, BindingFlags.Public | BindingFlags.Static);
        }

        public ListingViewContext2 DynamicListing(string type, ISessionService session)
        {
            var tname = type.Replace("d_", "").Replace("%20", " ");
            var def = session.Data.Set < DynamicDefinition>().Single(s => s.Name.ToLower() == tname);

            IQueryable<BaseEntity> models = session.Data.Entry(def).Collection("Entities").Query().Cast<DynamicEntity>().Include(o => o.Properties).ThenInclude(o => o.Property);
            var fields = DynamicEntityLogic.TableForm(def, session);
            var opfields = "";// meta.TableOptionalForm();

            var listingModel = GetStaticMethod(type, "ListingModels", session.Data);
            var realType = typeof(DynamicEntity);
            if (listingModel != null)
            {
                try
                {
                    var listingMethod = GetStaticMethod(type, "Listing", session.Data);
                    listingMethod.Invoke(null, new object[] { session });
                }
                catch
                {
                    models = Enumerable.Empty<BaseEntity>().AsQueryable();
                }
            }

            if (models == null)
            {
                if (realType.HasListPermissions(session))
                {
                    models = session.GetModels(type);
                }
                else if (realType.HasListMinePermissions(session))
                {
                    var user = session.CurrentUser;
                    models = session.GetModels(type).Where(w => w.Creator.Id == user.Id);
                }
            }
            return new ListingViewContext2(fields, opfields, null, models, realType, session, null) { DynamicType = def };
        }

        public ListingViewContext2 Listing(string type, object parentModel, ISessionService session)
        {
            if (type.StartsWith("d_")) { return DynamicListing(type, session); }
            IQueryable<BaseEntity> models = null;
            var meta = BaseDB.GetDBTypeFromName(type).Meta();
            var fields = meta.TableForm();
            var listFields = meta.ListForm();
            var opfields = meta.TableOptionalForm();
            var beforeCreateEntity = meta.BeforeCreateEntity;

            var realType = BaseDB.GetDBTypeFromName(type);

            fields = realType.GetBaseEntityLogic().OverrideTableForm(session, parentModel as BaseEntity, fields);


            if (models == null)
            {
                models = realType.GetBaseEntityLogic().GetModels(session.Data, session);
            }
            var ret = new ListingViewContext2(fields, opfields, listFields, models, realType, session, beforeCreateEntity);
            ret.DisplayMode = meta.DefaultListingDisplayMode;
            if (typeof(BaseEntity).IsAssignableFrom(realType))
            {
                var logic = realType.GetBaseEntityLogic();
                var reports = logic.ListingReports(session, models);
                ret.QuickFilters = reports;
            }
            return ret;
        }

        public MapViewContext Map(string type, ISessionService session)
        {
            IQueryable<BaseEntity> models = null;
            var meta = BaseDB.GetDBTypeFromName(type).Meta();

            var listingModel = GetStaticMethod(type, "ListingModels", session.Data);
            var realType = BaseDB.GetDBTypeFromName(type);
            if (listingModel != null)
            {
                try
                {
                    var listingMethod = GetStaticMethod(type, "Listing", session.Data);
                    listingMethod.Invoke(null, new object[] { session });
                }
                catch
                {
                    models = Enumerable.Empty<BaseEntity>().AsQueryable();
                }
            }

            if (models == null)
            {
                if (realType.HasListPermissions(session))
                {
                    models = session.GetModels(type);
                }
                else if (realType.HasListMinePermissions(session))
                {
                    var user = session.CurrentUser;
                    models = session.GetModels(type).Where(w => w.Creator.Id == user.Id);
                }
                else if (realType.HasListAssignedToPermissions(session))
                {
                    var user = session.CurrentUser;
                    models = session.GetModels(type).Where(w => w.AssignedTo.Id == user.Id);
                }
                else if (realType.HasListTaggedPermissions(session))
                {
                    var user = session.CurrentUser;
                    var tags = session.Data.Set<TaggedUser>().Where(w => w.ModelType == realType.Name && w.UserId == session.CurrentUser.Id).Select(s => s.ModelId).ToList();

                    models = session.GetModels(type).Where(w => tags.Contains(w.Id));
                }
            }
            var loc = realType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines));
            return new MapViewContext(String.Join(",", loc.Select(s => s.Name)), models, realType, session);
        }

        public DetailsViewContext TypeAdmin(string type, ISessionService session)
        {
            var realType = BaseDB.GetDBTypeFromName(type);
            var typeMeta = realType.Meta();

            var ret = new DetailsViewContext();
            ret.Title = typeMeta.Name + " Admin";

            ret.Tabs.Add(new DetailsViewTab("Info", WebIcon.Duotone.InfoSquare, delegate
            {
                var context = new InfoViewContext(new object(), session);

                var classInfo = new InfoViewSection() { Name = "Class Info" };
                context.Sections.Add(classInfo);
                classInfo.Items.Add(new InfoViewItem() { Title = "Properties", Data = realType.GetProperties().Count().ToString() });
                classInfo.Items.Add(new InfoViewItem() { Title = "Fields", Data = realType.GetFields().Count().ToString() });
                classInfo.Items.Add(new InfoViewItem() { Title = "Methods", Data = realType.GetMethods().Count().ToString() });
                classInfo.Items.Add(new InfoViewItem() { Title = "Navigation Lists" });
                classInfo.Items.Add(new InfoViewItem() { Title = "Navigation Links" });

                var tablesize = session.Data.GetTableSize(realType);
                var tablecount = session.GetModels(type).Count();
                var acg = 0.ToString();
                if (tablecount > 0 && tablesize > 0)
                {
                    acg = (tablesize / (decimal)tablecount).ToString();
                    if (acg.Length > 6)
                    {
                        acg = acg.Substring(0, 6);
                    }
                }
                var dbInfo = new InfoViewSection() { Name = "Database Info" };
                context.Sections.Add(dbInfo);
                dbInfo.Items.Add(new InfoViewItem() { Title = "Columns" });
                dbInfo.Items.Add(new InfoViewItem() { Title = "Rows", Data = tablecount.ToString() });
                dbInfo.Items.Add(new InfoViewItem() { Title = "Size", Data = tablesize + "MB" });
                dbInfo.Items.Add(new InfoViewItem() { Title = "Indexes" });
                dbInfo.Items.Add(new InfoViewItem() { Title = "Avg. Row Size", Data = acg + "MB" });
                var indexes = session.Data.GetIndexes(realType);
                var cols = session.Data.GetColumns(realType);

                var dnIndex = new InfoViewSection() { Name = "Indexes" };
                context.Sections.Add(dnIndex);

                var dnCols = new InfoViewSection() { Name = "Columns" };
                context.Sections.Add(dnCols);

                foreach (var col in cols)
                {
                    dnCols.Items.Add(new InfoViewItem() { Title = col.Name, Data = col.Type });
                }

                foreach (var index in indexes)
                {
                    dnIndex.Items.Add(new InfoViewItem() { Title = index.Name, Data = String.Join(",", index.Fields) });
                }
                var ret = new InfoViewViewTabPanel(context);
                return ret;
            }));

            ret.Tabs.Add(new DetailsViewTab("Preferences", WebIcon.Duotone.Wrench, delegate
            {
                var ret = new DetailsBlazorTabView(typeof(TypePreferenceEditorComponent), new List<KeyValuePair<string, object>>() {
                    new KeyValuePair<string, object>("Type",type)
                }); ;
                return ret;
            }));

            /*
            ret.Tabs.Add(new DetailsViewTab("Data", WebIcon.Duotone.Database, delegate
            {
                return new DetailsViewTabListPanel()
            }));*/

            if(realType.Meta().Dashboard)
            {
                ret.Tabs.Add(new DetailsViewTab("Dashboard", WebIcon.Duotone.LineChart, delegate
                {
                    return new DashboardTabPanel(Dashboard(type, session));
                }));
            }

            return ret;
        }

        public DetailsViewContext TypeHome(string type, ISessionService session)
        {
            if (type.StartsWith("d_")) { return DynamicTypeHome(type,  session); }
            var realType = BaseDB.GetDBTypeFromName(type);
            var typeMeta = realType.Meta();

            var ret = new DetailsViewContext();
            ret.DataType = realType;
            ret.Title = typeMeta.Name + " Home";


            if (realType.HasListPermissions(session) ||realType.HasListTaggedPermissions(session) || realType.HasListAssignedToPermissions(session) || realType.HasListMinePermissions(session) || realType.HasListTeamPermissions(session) || realType.HasListOrgPermissions(session) || realType.HasListDepartmentPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab(typeMeta.Plural, WebIcon.Duotone.AlternateList, delegate
                {
                    return new DetailsViewTabListPanel(null, null, null, realType);
                }));
                if (realType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines)).Any())
                {
                    var loc = realType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines)).First();
                    ret.Tabs.Add(new DetailsViewTab("Map", WebIcon.Duotone.Map, delegate
                    {
                        return new DetailsViewTabMapPanel(loc.Name, null, null, realType);
                    }));
                }
            }
          
            if (typeMeta.Tasks && realType.HasTasksPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Tasks", WebIcon.Duotone.ClipboardListwithCheck, delegate
                {
                    return new DetailsBlazorTabView(typeof(TasksListComponentV2), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("ModelType", realType.Name)
                    });
                }, (ui) => {
                    return session.Data.Set<TaskListItem>().Count(w => w.ModelType == realType.Name && !w.Complete && !w.Deleted).ToString();
                }));
            }
            if (realType.HasDashboardPermissions(session) && realType.Meta().Dashboard)
            {
                ret.Tabs.Add(new DetailsViewTab("Dashboard", WebIcon.Duotone.LineChart, delegate
                {
                    return new DashboardTabPanel(Dashboard(type, session));
                }));
            }
            if (realType.Meta().AuditTrail && realType.HasAuditPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("History", WebIcon.Duotone.History, delegate
                {
                    var ret = new DetailsBlazorTabView(typeof(AuditLogViewComponent), new List<KeyValuePair<string, object>>() {
                    new KeyValuePair<string, object>("Type",type)
                }); ;
                    return ret;
                }));
            }
            if (realType.Meta().Archivable && realType.HasArchivePermission(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Archive", WebIcon.Duotone.Archive, delegate
                {
                    return new DetailsViewTabListPanel(null, null, null, realType, true);
                }));
            }
            if (session.IsAdmin)
            {
                ret.Tabs.Add(new DetailsViewTab("Info", WebIcon.Duotone.InfoSquare, delegate
                {
                    var context = new InfoViewContext(new object(), session);

                    var classInfo = new InfoViewSection() { Name = "Class Info" };
                    context.Sections.Add(classInfo);
                    classInfo.Items.Add(new InfoViewItem() { Title = "Properties", Data = realType.GetProperties().Count().ToString() });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Fields", Data = realType.GetFields().Count().ToString() });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Methods", Data = realType.GetMethods().Count().ToString() });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Navigation Lists" });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Navigation Links" });

                    var tablesize = session.Data.GetTableSize(realType);
                    var tablecount = session.GetModels(type).Count();
                    var acg = 0.ToString();
                    if (tablecount > 0 && tablesize > 0)
                    {
                        acg = (tablesize / (decimal)tablecount).ToString();
                        if (acg.Length > 6)
                        {
                            acg = acg.Substring(0, 6);
                        }
                    }
                    var dbInfo = new InfoViewSection() { Name = "Database Info" };
                    context.Sections.Add(dbInfo);
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Columns" });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Rows", Data = tablecount.ToString() });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Size", Data = tablesize + "MB" });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Indexes" });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Avg. Row Size", Data = acg + "MB" });

                    var indexes = session.Data.GetIndexes(realType);
                    var cols = session.Data.GetColumns(realType);

                    var dnIndex = new InfoViewSection() { Name = "Indexes" };
                    context.Sections.Add(dnIndex);

                    var dnCols = new InfoViewSection() { Name = "Columns" };
                    context.Sections.Add(dnCols);

                    foreach (var col in cols)
                    {
                        var c = new InfoViewItem() { Title = col.Name, Data = col.Type };
                        dnCols.Items.Add(c);
                        if(col.MaxLength != null)
                        {
                            c.Data += " [" + col.MaxLength + "]";
                        }
                    }

                    foreach (var index in indexes)
                    {
                        dnIndex.Items.Add(new InfoViewItem() { Title = index.Name, Data = String.Join(",", index.Fields) });
                    }

                    var ret = new InfoViewViewTabPanel(context);
                    return ret;
                }));
                ret.Tabs.Add(new DetailsViewTab("Preferences", WebIcon.Duotone.Wrench, delegate
                {
                    var dic = new Dictionary<string, object>();
                    dic.Add("Level", PreferenceLevel.System);
                    dic.Add("CurrentType", realType);
                    dic.Add("ContextMode", EntityManagerComponent.DisplayContext.TypeHome);
                    return new DetailsBlazorTabView(typeof(EntityManagerComponent), dic.ToList());
                }));
                if(realType.GetBaseEntityLogic().ProcessDefinition() != null)
                {
                    ret.Tabs.Add(new DetailsViewTab("Process", WebIcon.Duotone.Sitemap, delegate
                    {
                        var ret = new DetailsBlazorTabView(typeof(ProcessVisualizerVewComponent), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("Type",type)
                    }); ;
                        return ret;
                    }));
                }
            }
            if (typeMeta.Automation && realType.HasAutomationPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Automation", WebIcon.Duotone.PlayCircle, delegate
                {
                    return new DetailsBlazorTabView(typeof(AutomationManagerComponent), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("ModelType", realType.Name)
                    });
                }));
            }
            return ret;
        }

        public DetailsViewContext DynamicTypeHome(string type, ISessionService session)
        {
            var tname = type.Replace("d_", "").Replace("%20", " ");
            var def = session.Data.Set<DynamicDefinition>().Single(s => s.Name.ToLower() == tname);
            var realType = typeof(DynamicEntity);

            var ret = new DetailsViewContext();
            ret.DataType = typeof(DynamicEntity);
            ret.Title = def.Name + " Home";


            if (realType.HasListPermissions(session) || realType.HasListMinePermissions(session) || realType.HasListTeamPermissions(session) || realType.HasListOrgPermissions(session) || realType.HasListDepartmentPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab(def.Plural, WebIcon.Duotone.AlternateList, delegate
                {
                    return new DetailsViewTabListPanel(null, null, null, realType) { DynamicTypeId = def.Id };
                }));
                /*
                if (realType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines)).Any())
                {
                    var loc = realType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines)).First();
                    ret.Tabs.Add(new DetailsViewTab("Map", WebIcon.Duotone.Map, delegate
                    {
                        return new DetailsViewTabMapPanel(loc.Name, null, null, realType);
                    }));
                }*/
            }
            /*
            if (def.Tasks && realType.HasTasksPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Tasks", WebIcon.Duotone.ClipboardListwithCheck, delegate
                {
                    return new DetailsBlazorTabView(typeof(TasksListComponent), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("ModelType", realType.Name)
                    });
                }, (ui) => {
                    return session.Data.Set<TaskListItem>().Count(w => w.ModelType == realType.Name && !w.Complete && !w.Deleted).ToString();
                }));
            }*/
            /*
            if (realType.HasDashboardPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Dashboard", WebIcon.Duotone.BarChart, delegate
                {
                    return new DashboardTabPanel(Dashboard(type, session));
                }));
            }
            if (realType.HasDashboardPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Info", WebIcon.Duotone.InfoSquare, delegate
                {
                    var context = new InfoViewContext(new object(), session);

                    var classInfo = new InfoViewSection() { Name = "Class Info" };
                    context.Sections.Add(classInfo);
                    classInfo.Items.Add(new InfoViewItem() { Title = "Properties", Data = realType.GetProperties().Count().ToString() });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Fields", Data = realType.GetFields().Count().ToString() });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Methods", Data = realType.GetMethods().Count().ToString() });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Navigation Lists" });
                    classInfo.Items.Add(new InfoViewItem() { Title = "Navigation Links" });

                    var tablesize = session.Data.GetTableSize(realType);
                    var tablecount = session.GetModels(type).Count();
                    var acg = 0.ToString();
                    if (tablecount > 0 && tablesize > 0)
                    {
                        acg = (tablesize / (decimal)tablecount).ToString();
                        if (acg.Length > 6)
                        {
                            acg = acg.Substring(0, 6);
                        }
                    }
                    var dbInfo = new InfoViewSection() { Name = "Database Info" };
                    context.Sections.Add(dbInfo);
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Columns" });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Rows", Data = tablecount.ToString() });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Size", Data = tablesize + "MB" });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Indexes" });
                    dbInfo.Items.Add(new InfoViewItem() { Title = "Avg. Row Size", Data = acg + "MB" });

                    var ret = new InfoViewViewTabPanel(context);
                    return ret;
                }));

                ret.Tabs.Add(new DetailsViewTab("Preferences", WebIcon.Duotone.Wrench, delegate
                {
                    var ret = new DetailsBlazorTabView(typeof(TypePreferenceEditorComponent), new List<KeyValuePair<string, object>>() {
                    new KeyValuePair<string, object>("Type",type)
                }); ;
                    return ret;
                }));
            }*/

            return ret;
        }
        public DetailsViewContext DynamicDetails(string type, string id, ISessionService session)
        {
            var model = session.GetModel("DynamicEntity", id, true) as DynamicEntity;
            var logic = model.Logic(session);
            var dynamicLogic = model.DynamicLogic(session);
            var typeDef = model.Type;

            var ret = new DetailsViewContext();
            ret.Title = model.ToString();

            if (typeDef.InfoPanel)
            {
                ret.Tabs.Add(new DetailsViewTab("Info", WebIcon.Duotone.InfoSquare, delegate
                {
                    return new InfoViewViewTabPanel(Info(type, new Guid(id), session));
                }));
            }
            if (typeDef.CanBeEdited)// && realType.HasEditPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Edit", WebIcon.Duotone.Edit, delegate
                {
                    return new BaseEntityDetailsViewTabFormPanel(model.Id, type);
                }));
            }

            // nav props

            // custom tabs

            if (typeDef.Comments)// && realType.HasCommentsPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Comments", WebIcon.Duotone.AlternateComment, delegate
                {
                    return new BaseEntityCommentsViewTabFormPanel(model.Id, type);
                }, (ui) => {
                    return model.Logic(session).CommentsCount().ToString();
                }));
            }

            if (typeDef.Attachments)// && realType.HasAttachmentsPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Files", WebIcon.Duotone.Folders, delegate
                {
                    return new BaseEntityAttachmentsViewTabFormPanel(model.Id, type);
                }, (ui) => {
                    return model.Logic(session).AttachmentsCount().ToString();
                }));
            }
            if (typeDef.AuditTrail)// && realType.HasAuditPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("History", WebIcon.Duotone.History, delegate
                {
                    var logs = session.Data.Set < AuditLog>().Where(w => w.ModelId == model.Id);
                    return new DetailsBlazorTabView(typeof(AuditLogViewComponent), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("Id", new Guid(id)),
                        new KeyValuePair<string, object>("Type", type)
                    });
                }));
            }

            return ret;
        }


        public List<EntityListCounter> EntityListCounters(ISessionService oldSession, string type, List<BaseEntity> entities)
        {
            var ids = entities.Select(s => s.Id).ToList();
            var parentType = BaseDB.GetDBTypeFromName(type);
            return parentType.GetBaseEntityLogic().RowCounters(oldSession, ids, entities);
        }
        public DetailsViewContext Details(string type, string id, ISessionService session)
        {
            if (type.StartsWith("d_")) { return DynamicDetails(type, id, session); }
            var realType = BaseDB.GetDBTypeFromName(type);
            if (realType == typeof(DynamicEntity)) { return DynamicDetails(type, id, session); }
            var typeMeta = realType.Meta();

            var model = session.GetModel(type, id, true);
            var logic = model.Logic(session);

            var ret = new DetailsViewContext();
            ret.Title = model.ToString();
            var slogic = realType.GetBaseEntityLogic();

            if (typeMeta.ShowInfoPanel)
            {
                ret.Tabs.Add(new DetailsViewTab("Info", WebIcon.Duotone.InfoSquare, delegate
                {
                    return new InfoViewViewTabPanel(Info(type, new Guid(id), session));
                }));
            }
            if (typeMeta.CanBeEdited && realType.HasEditPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Edit", WebIcon.Duotone.Edit, delegate
                {
                    return new BaseEntityDetailsViewTabFormPanel(model.Id, type);
                }));
            }

            var dynamicEntityLinkProps = realType.GetMethods().Where(w => w.ReturnType == typeof(DynamicEntity) && w.GetParameters().Count() == 1).ToList();
            foreach (var linkProp in dynamicEntityLinkProps)
            {
                var val = linkProp.Invoke(model, new object[] { session }) as DynamicEntity;
                if (val != null)
                {
                    if (val.Type == null) { session.Data.Entry(val).Navigation("Type").Load(); }
                    ret.Tabs.Add(new DetailsViewTab(val.Type.Name, WebIcon.FromString(val.Type.Icon), delegate
                    {
                        return new BaseEntityDetailsViewTabFormPanel(val.Id, val.GetType().Name);
                    }));
                }
            }

            if (model is Tenant)
            {
                var tLogic = (model as Tenant).TenantLogic();
                foreach (var settingType in CoreData.TenantSettings.TenantSettingsTypes.Where(w => w.Location != CoreData.TenantSettings.Location.TenantManager))
                {
                    ret.Tabs.Add(new DetailsViewTab(settingType.DisplayName, settingType.Icon, (com) =>
                    {
                        var ob = tLogic.GetTenantSetting(session, model as Tenant, settingType.Type);
                        return new PocoDetailsViewTabFormPanel(ob, ob.AllEditPropertyNames(), delegate {
                            tLogic.SetTenantSetting(session, model as Tenant, ob);
                        });
                    }));
                }
            }

            var maptypes = new List<PropertyInfo>();

            foreach (var nav in logic.GetNavigationLists())
            {
                var meta = nav.Meta();
                if (meta.NavTab)
                {
                    var navType = nav.PropertyType.GenericTypeArguments[0];
                    if (navType == typeof(DynamicEntity))
                    {
                        if (true)//(navType.HasListPermissions(session) || navType.HasListPermissions(session))
                        {
                            var entityType = model as DynamicDefinition;
                            var fake = new DynamicEntity() { Type = entityType };
                            var dynamicLogic = fake.DynamicLogic(session);
                            var navTableForm = dynamicLogic.TableFormFields;
                            ret.Tabs.Add(new DetailsViewTab("Entities", WebIcon.FromString(entityType.Icon), delegate
                            {
                                if (!session.Data.Entry(model).Collection(nav.Name).IsLoaded)
                                {
                                    //session.Data.Entry(model).Collection(nav.Name).Load();
                                }
                                var cast = typeof(Queryable).GetMethod("Cast");
                                var i = session.Data.Entry(model).Collection(nav.Name).Query();
                                var casted = cast.MakeGenericMethod(navType).Invoke(null, new object[] { i });
                                var include = typeof(Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions).GetMethods().Where(w => w.Name == "Include" && w.GetParameters().Last().ParameterType == typeof(string)).First();
                                var val = include.MakeGenericMethod(navType).Invoke(null, new object[] { casted, "Creator" });
                                var val2 = include.MakeGenericMethod(navType).Invoke(null, new object[] { val, "AssignedTo" });
                                var val3 = include.MakeGenericMethod(navType).Invoke(null, new object[] { val, "Properties" });

                                // var items = (nav.GetGetMethod().Invoke(model, null) as IEnumerable<IBaseEntity>).AsQueryable();
                                var items = (val3 as IEnumerable<BaseEntity>).AsQueryable();
                                var cast2 = cast.MakeGenericMethod(navType);
                                var fnl = cast2.Invoke(null, new object[] { items }) as IQueryable<BaseEntity>;
                                fnl = BaseEntityLogic<Notification>.PermissionedQuery(fnl, session.Data, session, true, navType);
                                return new DetailsViewTabListPanel(navTableForm, fnl, model, navType);
                            }));
                        }
                    }
                    else
                    {
                        if (navType.HasListPermissions(session) || navType.HasListPermissions(session))
                        {
                            if (navType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines)).Any())
                            {
                                maptypes.Add(nav);
                            }
                            var navTableForm = meta.NavTableFields ?? navType.Meta().TableForm();
                            ret.Tabs.Add(new DetailsViewTab(meta.DisplayName, WebIcon.FromString(navType.Meta().Icon), delegate
                            {
                                if (!session.Data.Entry(model).Collection(nav.Name).IsLoaded)
                                {
                                    //session.Data.Entry(model).Collection(nav.Name).Load();
                                }
                                var cast = typeof(Queryable).GetMethod("Cast");
                                var i = session.Data.Entry(model).Collection(nav.Name).Query();
                                var casted = cast.MakeGenericMethod(navType).Invoke(null, new object[] { i });
                                var include = typeof(Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions).GetMethods().Where(w => w.Name == "Include" && w.GetParameters().Last().ParameterType == typeof(string)).First();
                                var val = include.MakeGenericMethod(navType).Invoke(null, new object[] { casted, "Creator" });
                                var val2 = include.MakeGenericMethod(navType).Invoke(null, new object[] { val, "AssignedTo" });

                                // var items = (nav.GetGetMethod().Invoke(model, null) as IEnumerable<IBaseEntity>).AsQueryable();
                                var items = (val2 as IEnumerable<BaseEntity>).AsQueryable();
                                var cast2 = cast.MakeGenericMethod(navType);
                                var fnl = cast2.Invoke(null, new object[] { items }) as IQueryable<BaseEntity>;
                                fnl = BaseEntityLogic<Notification>.PermissionedQuery(fnl, session.Data, session, true, navType);
                                return new DetailsViewTabListPanel(navTableForm, fnl, model, navType);
                            }, (ui) => {
                                if (model as BaseEntity == null) { return null; }
                                try
                                {
                                    using(var db = session.NewContext())
                                    {
                                        var m = model.GetBaseEntityLogic().GetModel(db, session, model.Id);
                                        return db.Entry(m).Collection(nav.Name).Query().Count().ToString();
                                    }
                                }
                                catch
                                {
                                    return null;
                                }
                            }));
                        }
                    }
                }
            }

            var mapProps = realType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines));

            if (maptypes.Any() || mapProps.Any())
            {
                ret.Tabs.Insert(1, new DetailsViewTab("Map", WebIcon.Duotone.Map, delegate
                {
                    var sets = new List<MapViewContext.MultiModeModel>();
                    if (mapProps.Any())
                    {
                        var mapType = realType;
                        var props = mapProps;
                        var query = new List<object>() { model }.AsQueryable();
                        sets.Add(new MapViewContext.MultiModeModel(String.Join(",", props.Select(s => s.Name)), query, mapType));
                    }

                    foreach (var mapCollectionPRoperty in maptypes)
                    {
                        var mapType = mapCollectionPRoperty.PropertyType.GetGenericArguments()[0];
                        var props = mapType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines)).ToList();
                        var query = session.Data.Entry(model).Collection(mapCollectionPRoperty.Name).Query().AsQueryable().Cast<object>();
                        sets.Add(new MapViewContext.MultiModeModel(String.Join(",", props.Select(s => s.Name)), query, mapType));
                    }
                    return new DetailsViewTabMapPanel(sets);
                }));

            }


            var logicRegistrations = CoreLogic.TypeActions.GetEntry(realType);
            var uiRegistrations = CoreUI.DetailsViews.GetEntry(realType);
            foreach (var entry in uiRegistrations.Tabs)
            {
                if (entry.ShouldShow(session))
                {
                    ret.Tabs.Add(entry.Tab);
                }
            }

            if (typeMeta.Tasks && realType.HasTasksPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Tasks", WebIcon.Duotone.ClipboardListwithCheck, delegate
                {
                    return new DetailsBlazorTabView(typeof(TasksListComponentV2), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("ModelType", model.GetType().Name),
                         new KeyValuePair<string, object>("ModelId", model.Id)
                    });
                }, (ui) => {
                    return model.Logic(session).TasksCount().ToString();
                }));
            }
            if (typeMeta.UserTagging && realType.HasUserTagPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("People", WebIcon.Duotone.Users, delegate
                {
                    return new BaseEntityUserTaggingViewTabFormPanel(model.Id, type);
                }, (ui) => {
                    return model.Logic(session).TaggedUsersCount().ToString();
                }));
            }

            if (typeMeta.Comments && realType.HasCommentsPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Comments", WebIcon.Duotone.comments, delegate
                {
                    return new BaseEntityCommentsViewTabFormPanel(model.Id, type);
                }, (ui) => {
                    return model.Logic(session).CommentsCount().ToString();
                }));
            }


            if (typeMeta.Notes && realType.HasNotesPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Notes", WebIcon.Duotone.StickyNote, delegate
                {
                    return new BaseEntityNotesViewTabFormPanel(model.Id, type);
                }, (ui) => {
                    return model.Logic(session).NotesCount().ToString();
                }));
            }



            if (typeMeta.Photos && realType.HasPhotosPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Photos", WebIcon.Duotone.Image, delegate
                {
                    return new DetailsBlazorTabView(typeof(PhotosViewComponent), new List<KeyValuePair<string, object>>() { new KeyValuePair<string, object>("Id", model.Id), new KeyValuePair<string, object>("Type", type) });
                }, (ui) => {
                    return model.Logic(session).ImagesCount().ToString();
                }));
            }

            if (typeMeta.Attachments && realType.HasAttachmentsPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Files", WebIcon.Duotone.Folders, delegate
                {
                    return new BaseEntityAttachmentsViewTabFormPanel(model.Id, type);
                }, (ui) => {
                    return model.Logic(session).AttachmentsCount().ToString();
                }));
            }
            if (typeMeta.Comms && realType.HasCommsViewPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("Comms", WebIcon.Duotone.bullhorn, delegate
                {
                    var logs = session.Data.Set<AuditLog>().Where(w => w.ModelId == model.Id);
                    return new DetailsBlazorTabView(typeof(CommsComponent), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("Id", id)
                    });
                }));
            }
            if (typeMeta.AuditTrail && realType.HasAuditPermissions(session))
            {
                ret.Tabs.Add(new DetailsViewTab("History", WebIcon.Duotone.History, delegate
                {
                    var logs = session.Data.Set<AuditLog>().Where(w => w.ModelId == model.Id);
                    return new DetailsBlazorTabView(typeof(AuditLogViewComponent), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("Id", new Guid(id)),
                        new KeyValuePair<string, object>("Type", type)
                    });
                }));
            }

            if (session.IsAdmin)
            {
                ret.Tabs.Add(new DetailsViewTab("Debug", WebIcon.Duotone.Bug, delegate
                {
                    var logs = session.Data.Set<AuditLog>().Where(w => w.ModelId == model.Id);
                    return new DetailsBlazorTabView(typeof(DebugViewComponent), new List<KeyValuePair<string, object>>() {
                        new KeyValuePair<string, object>("Id", id),
                        new KeyValuePair<string, object>("Type", type)
                    });
                }));
            }

            ret.Model = model;

            var parentTypes = model.GetType().GetProperties().Where(w => w.PropertyType != typeof(DictionaryItem) && w.PropertyType.IsSubclassOf(typeof(BaseEntity))).Where(w => w.PropertyType != typeof(Tenant)).ToList();
            if (parentTypes.Any())
            {
                var nonnulls = parentTypes.Where(w => w.GetValue(model) != null);
                if (nonnulls.Any())
                {
                    var casted = nonnulls.Select(s => s.GetValue(model)).Cast<BaseEntity>();
                    var first = casted.First();
                    var parentLogic = first.Logic(session);
                    ret.BackUrl = parentLogic.Url;
                }
                else
                {
                    ret.BackUrl = "/core/" + type;
                }
            }
            else
            {
                ret.BackUrl = "/core/" + type;
            }
            /*
            ret.ActionProvider = (detailsView) => {
                var ret = new List<CoreLogic.TypeActions.EntityInstanceAction>();

                foreach (var entry in logicRegistrations.InstanceActions)
                {
                    if (entry.ShouldShow(session,model))
                    {
                        ret.Add(entry.Action);
                    }
                }
                return ret;
            };*/
            return ret;
        }

        public FormViewContext DynamicEdit(string type, string id, ISessionService session)
        {
            try
            {
                var model = session.Data.Set < DynamicEntity>().Include(s => s.Properties).ThenInclude(s => s.Property).Single(s => s.Id == new Guid(id));
                model.DynamicLogic(session).InitializeProperties();
                var ret = new FormViewContext(model.DynamicLogic(session).EditFormFields, model, session);
                ret.OnSave = delegate {
                    session.SaveChanges();
                };
                return ret;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public FormViewContext Edit(string type, string id, ISessionService session)
        {
            if (type.StartsWith("d_")) { return DynamicEdit(type, id, session); }
            if (type.ToLower() == "dynamicentity") { return DynamicEdit(type, id, session); }

            var model = session.GetModel(type, id);
            model.GetBaseEntityLogic().BeforeRenderEditForm(session, model);
            var ret = new FormViewContext(model.Logic(session).EditFormFields, model, session) { IsFactoryDefault = true };
            ret.OnSave = delegate {
                session.SaveChanges();
            };
            return ret;
        }

        public FormViewContext Edit(object model, string fields, ISessionService session)
        {
            if (fields == null)
            {
                if (model is BaseEntity)
                {
                    fields = (model as BaseEntity).Logic(session).EditFormFields;
                }
                else
                {
                    fields = String.Join(",", model.GetType().GetProperties().Select(s => s.Name));
                }
            }
            if (model is BaseEntity) { (model as BaseEntity).GetBaseEntityLogic().BeforeRenderEditForm(session, (model as BaseEntity)); }
            var ret = new FormViewContext(fields, model, session) { IsFactoryDefault = true };
            ret.OnSave = delegate {

            };
            return ret;
        }

        public FormViewContext CreateDynamic(string type, ISessionService session, object parent)
        {
            var dType = type.Replace("d_", "");
            var dynamicDefinition = session.Data.Set < DynamicDefinition>().Include(o => o.Sections).ThenInclude(o => o.Fields).FirstOrDefault(s => s.Name == dType);
            var model = new DynamicEntity() { Type = dynamicDefinition };
            model.DynamicLogic(session).InitializeProperties();
            if (parent != null)
            {
                var parentType = parent.GetType();
                var parentProp = model.GetType().GetProperties().SingleOrDefault(s => s.GetSetMethod() != null && s.PropertyType == parentType);
                if (parentProp != null)
                {
                    parentProp.GetSetMethod().Invoke(model, new object[] { parent });
                }
            }
            var ret = new FormViewContext(model.DynamicLogic(session).CreateFormFields, model, session);
            ret.OnSave = delegate {
                if (model.Ref == 0)
                {
                    session.Data.AddModel(model);

                }

                session.SaveChanges();
            };
            return ret;
        }

        public FormViewContext Create(string type, ISessionService session, object parent)
        {
            if (session == null) { return null; }
            if (type.StartsWith("d_")) { return CreateDynamic(type, session, parent); }
            var realType = BaseDB.GetDBTypeFromName(type);
            if (realType == typeof(DynamicEntity))
            {
                if (parent != null && parent is DynamicDefinition)
                {
                    var t = (parent as DynamicDefinition).Name;
                    return CreateDynamic("d_" + t, session, null);
                }
            }
            var model = session.Data.CreateModel(type);
            if (parent != null)
            {
                var parentType = parent.GetType();
                var parentProp = model.GetType().GetProperties().SingleOrDefault(s => s.GetSetMethod() != null && s.PropertyType == parentType);
                if (parentProp != null)
                {
                    parentProp.GetSetMethod().Invoke(model, new object[] { parent });
                }
            }
            var logic = model.GetBaseEntityLogic();
            logic.BeforeRenderCreateForm(session, model, parent as BaseEntity);
            var ret = new FormViewContext(model.Logic(session).CreateFormFields, model, session);
            ret.OnSave = delegate {
                if (model.Ref == 0)
                {
                    session.Data.AddModel(model);
                }

                session.SaveChanges();
            };
            return ret;
        }

        public FormViewContext CreateUser(ISessionService session)
        {
            var model = new DBUser() { Tenant = session.CurrentTenant };
            var ret = new FormViewContext(model.Logic().CreateFormFields(session, model), model, session);
            var saved = false;
            ret.OnSave = delegate {
                if (!saved)
                {
                    model.UserName = Guid.NewGuid().ToString();
                    model.Created = DateTime.Now;
                    IdentityResult ret = null;
                    Task.Run(async delegate {
                        ret = await session.UserManager.CreateAsync(model);
                        if (ret.Succeeded)
                        {
                            model.Logic().AfterCreate(session, model);
                        }
                    });
                    while (ret == null)
                    {
                        Thread.Sleep(10);
                    }
                    if (ret.Succeeded)
                    {
                        saved = true;
                    }
                }
                session.SaveChanges();
            };
            return ret;
        }

        public InfoViewContext DynamicInfo(string type, Guid id, ISessionService session)
        {
            var model = session.GetModel(typeof(DynamicEntity).Name, id.ToString(), true) as DynamicEntity;
            var logic = model.DynamicLogic(session);
            return new InfoViewContext(logic.InfoFormFields, model, session);
        }

        public InfoViewContext Info(string type, Guid id, ISessionService session)
        {
            if (type.StartsWith("d_")) { return DynamicInfo(type, id, session); }
            var realType = BaseDB.GetDBTypeFromName(type);
            var model = realType.GetBaseEntityLogic().GetModel(session.Data, session, id, true);
            var logic = model.Logic(session);
            var infoFields = logic.InfoFormFields;

            var ret = new InfoViewContext(infoFields, model, session);
            ret.Stages = (session, model) => {
                return model.GetBaseEntityLogic().StageProgress(session, model as BaseEntity);
            };
            return ret;
        }


        public InfoViewContext Info(DBUser user, ISessionService session)
        {
            var ret = new InfoViewContext(user, session, (model, ret) => {
                using (var ctx = session.NewContext())
                {

                    var user = model as DBUser;
                    ret.Clear();
                    var info = new InfoViewSection() { Name = "Info", Icon = WebIcon.Duotone.InfoSquare };
                    //NAmes
                    info.Items.Add(new InfoViewItem { Title = "Name", Data = user.DisplayName });
                    //Org
                    info.Items.Add(new InfoViewItem { Title = "Organisation", Data = "??" });
                    //Dep
                    info.Items.Add(new InfoViewItem { Title = "Department", Data = user.Department });
                    //Title
                    info.Items.Add(new InfoViewItem { Title = "Job", Data = user.JobTitle });

                    var activity = new InfoViewSection() { Name = "Activity", Icon = WebIcon.Duotone.CircleNotched };
                    //online
                    activity.Items.Add(new InfoViewItem { Title = "Online", Data = user.IsOnline.ToString() });
                    //last login
                    activity.Items.Add(new InfoViewItem { Title = "Last Login", Data = user.LastLogin?.ToString("dd/MM/yyyy") ?? "Never" });
                    //last request
                    activity.Items.Add(new InfoViewItem { Title = "Last Request", Data = user.LastRequest?.ToString("dd/MM/yyyy") ?? "Never" });
                    //created
                    activity.Items.Add(new InfoViewItem { Title = "Joined", Data = user.Created.ToString("dd/MM/yyyy") });

                    var email = new InfoViewSection() { Name = "Email", Icon = WebIcon.Duotone.At };
                    //email
                    email.Items.Add(new InfoViewItem { Title = "Address", Data = user.Email });
                    //email enabled
                    email.Items.Add(new InfoViewItem { Title = "Alerts", Data = user.EmailNotifications.ToString() });
                    //email confirmed
                    email.Items.Add(new InfoViewItem { Title = "Confirmed", Data = user.EmailConfirmed.ToString() });

                    var phone = new InfoViewSection() { Name = "Phone", Icon = WebIcon.Duotone.Phone };
                    //phone
                    phone.Items.Add(new InfoViewItem { Title = "Number", Data = user.PhoneNumber });
                    //sms enabled
                    phone.Items.Add(new InfoViewItem { Title = "Alerts", Data = user.SMSNotifications.ToString() });
                    //phone confirmed
                    phone.Items.Add(new InfoViewItem { Title = "Confirmed", Data = user.PhoneNumberConfirmed.ToString() });

                    var security = new InfoViewSection() { Name = "Security", Icon = WebIcon.Duotone.key };
                    //disabled
                    security.Items.Add(new InfoViewItem { Title = "Disabled", Data = user.Disabled.ToString() });
                    //locked out
                    security.Items.Add(new InfoViewItem { Title = "Locked Out", Data = "??" });
                    // two factor enabled
                    security.Items.Add(new InfoViewItem { Title = "Two-Factor Enabled", Data = user.TwoFactorEnabled.ToString() });
                    //lockout enabled
                    security.Items.Add(new InfoViewItem { Title = "Lockout Possible", Data = user.LockoutEnabled.ToString() });
                    //failed logins
                    security.Items.Add(new InfoViewItem { Title = "Failed Logins", Data = user.AccessFailedCount.ToString() });
                    //can login
                    security.Items.Add(new InfoViewItem { Title = "Can Login", Data = "??" });

                    var team = new InfoViewSection()
                    {
                        Name = "Team",
                        Icon = WebIcon.Duotone.Users
                    };
                    //Manager
                    team.Items.Add(new InfoViewItem { Title = "Manager", Data = user.Manager?.DisplayName ?? "No Manager" });
                    //peers
                    var manager = user.Manager?.Id ?? "";

                    team.Items.Add(new InfoViewItem { Title = "Peers", Data = ctx.SafeUsers.Where(w => w.Manager.Id == manager).Count().ToString() });
                    //subordinates
                    team.Items.Add(new InfoViewItem { Title = "Subordinates", Data = ctx.SafeUsers.Where(w => w.Manager.Id == user.Id).Count().ToString() });

                    ret.Add(info);
                    ret.Add(activity);
                    ret.Add(email);
                    ret.Add(phone);
                    ret.Add(security);
                    ret.Add(team);
                }
            });


            return ret;
        }

        public DashboardViewContext Dashboard(DBUser user, ISessionService session)
        {
            var dashboard = new DashboardViewContext();
            var group = new DashboardGroup("");
            dashboard.Groups.Add(group);
            
            group.Add(new DashboardCounter("User_Counter_Created_Total")
            {
                Title = "Created",
                Color = ColorType.Success,
                Icon = WebIcon.Duotone.asterisk,
                DataProvider = (x, y) =>
                {
                    return "-1";
                }
            },3);

            //edited counter
            group.Add(new DashboardCounter("User_Counter_Edited_Total")
            {
                Title = "Data Edited",
                Color = ColorType.Info,
                Icon = WebIcon.Duotone.pencil,
                DataProvider = (x, y) =>
                {
                    return "-1";
                }
            }, 3);

            //changes count
            group.Add(new DashboardCounter("User_Counter_Fields_Edited_Total")
            {
                Title = "Field Edits",
                Color = ColorType.Warning,
                Icon = WebIcon.Duotone.Edit,
                DataProvider = (x, y) =>
                {
                    return "-1";
                }
            }, 3);

            //deletyed counter
            group.Add(new DashboardCounter("User_Counter_Deleted_Total")
            {
                Title = "Deleted",
                Color = ColorType.Danger,
                Icon = WebIcon.Duotone.Trash,
                DataProvider = (x, y) =>
                {
                    return "-1";
                }
            }, 3);


            // over time graph, edits, creates, deletes, logins, logouts, view details, view dashboard

            // counter for each data type which has count > 0
            foreach (var app in BaseDB.DataTypes.GroupBy(g => g.Meta().App))
            {
                var index = 0;
                foreach (var type in app)
                {
                    group.Add(new DashboardCounter("User_" + type.Name + "_Counter_Created_Total")
                    {
                        Title = type.Meta().Plural,
                        Color = ColorUtility.IndexColor(index),
                        Icon = WebIcon.FromString(type.Meta().Icon),
                        DataProvider = (x, y) =>
                        {
                            using (var data = session.NewContext())
                            {
                                var count = data.GetCreatedModels(type.Name, user).Count();
                                data.Dispose();
                                return count.ToString();

                            }
                        }
                    }, 3);
                    index++;
                }
            }


            //recently created table
            group.Add(new DashboardTable("User_Table_Recently_Created")
            {
                Title = "Recently Created",
                Color = ColorType.Purple
            }, 6);

            //recently edited table
            group.Add(new DashboardTable("User_Table_Recently_Edited")
            {
                Title = "Recent Edits",
                Color = ColorType.Purple
            }, 6);

            //recently viewed table
            group.Add(new DashboardTable("User_Table_Recently_Viewed")
            {
                Title = "Recently Viewed",
                Color = ColorType.Purple
            }, 6);

            //login history table
            group.Add(new DashboardTable("User_Table_Recently_Login")
            {
                Title = "Recent Logins",
                Color = ColorType.Purple
            }, 6);
            return dashboard;
        }

     
        public static DashboardViewContext Dashboard(string type, ISessionService session)
        {
            var realType = BaseDB.GetDBTypeFromName(type);
            var meta = realType.Meta();
            var dashboard = new DashboardViewContext();
            var group = new DashboardGroup("");
            dashboard.Groups.Add(group);
            var items = realType.GetBaseEntityLogic().DashboardItems(session, null);   
            foreach(var item in items)
            {
                if (item is DashboardCounter) { group.Add(item, 3); }
                if (item is DashboardCounterGroupChart) { group.Add(item, 6); }
                if (item is DashboardXYDateTimeChart) { group.Add(item, 12); }
                if (item is DashboardTable) { group.Add(item, 6); }
            }
            return dashboard;
        }

        public static List<DashboardItem> DashboardItems(Type realType, ISessionService session)
        {
            var ret = new List<DashboardItem>();
            //Total, Created today, edited today
            ret.Add(new DashboardCounter(realType.Name + "_Counter_Total")
            {
                Title = "Total",
                Color = ColorType.Info,
                Icon = WebIcon.Duotone.List,
                DataProvider = (x, y) =>
                {
                    using (var data = session.NewContext())
                    {
                        var slogic = realType.GetBaseEntityLogic();
                        var ret = slogic.GetModels(data, session).Count().ToString();
                        return ret;
                    }
                }
            });
            ret.Add(new DashboardCounter(realType.Name + "_Counter_Created_Today")
            {
                Title = "Created Today",
                Color = ColorType.Success,
                Icon = WebIcon.Duotone.asterisk,
                DataProvider = (x, y) =>
                {
                    using (var data = session.NewContext())
                    {
                        if (realType.Meta().AuditTrail)
                        {
                            var co = DateTime.Now.Date;
                            var ret = data.CountAuditLogs(realType, Constants.AuditLogTypes.Created, co, session.CurrentTenant.Ref).ToString();
                            return ret;
                        }
                        else
                        {
                            var co = DateTime.Now.Date;
                            var ret = data.GetTypedModels(realType.Name).Count(c => c.Created > co);
                            return ret.ToString();
                        }
                    }
                }
            });
            ret.Add(new DashboardCounter(realType.Name + "_Counter_Edited_Today")
            {
                Title = "Edited Today",
                Color = ColorType.Warning,
                Icon = WebIcon.Duotone.pencil,
                DataProvider = (x, y) =>
                {
                    using (var data = session.NewContext())
                    {
                        if (realType.Meta().AuditTrail)
                        {
                            var co = DateTime.Now.Date;
                            var ret = data.CountAuditLogs(realType, Constants.AuditLogTypes.ObjectEdit, co, session.CurrentTenant.Ref).ToString();
                            return ret;
                        }
                        else
                        {
                            var co = DateTime.Now.Date;
                            var ret = data.GetTypedModels(realType.Name).Count(c => c.LastUpdated > co);
                            return ret.ToString();
                        }
                    }
                }
            });
            if (realType.Meta().AuditTrail)
            {
                ret.Add(new DashboardCounter(realType.Name + "_Counter_Deleted_Today")
                {
                    Title = "Deleted Today",
                    Color = ColorType.Danger,
                    Icon = WebIcon.Duotone.Trash,
                    DataProvider = (x, y) =>
                    {
                        using (var data = session.NewContext())
                        {

                            var co = DateTime.Now.Date;
                            var ret = data.CountAuditLogs(realType, Constants.AuditLogTypes.Deleted, co, session.CurrentTenant.Ref).ToString();
                            return ret;
                        }
                    }
                });
            }


            //loop over all multi type fields, enums, bools, entity navs, dictionaries,
            var multiProps = realType.GetProperties().Where(w => w.Name != "AllTenants").Where(w => w.IsDropDown() || w.IsDictionary() || w.IsEnum() || w.IsEnum() || w.Isbool()).Where(w => w.Meta().ShowOnDashboard).ToList();

            var colors = Enum.GetValues(typeof(ColorType)).Cast<ColorType>().ToList();
            //pie chart of each multi type
            foreach (var prop in multiProps)
            {
                var index = multiProps.IndexOf(prop);
                if (index > colors.Count - 1)
                {
                    index = index - (colors.Count - 1);
                }
                ret.Add(new DashboardCounterGroupChart(realType.Name + "_" + prop.Name + "_Pie_Chart")
                {

                    Title = prop.Meta().DisplayName,
                    Color = colors[index],
                    Options = new List<string>() { "All Time", "Today", "This Week", "This Month", "This Year" },
                    DataProvider = (session, options) => {
                        try
                        {
                            using (var data = session.NewContext())
                            {
                                var logic = realType.GetBaseEntityLogic();
                                var results = new List<CountGroupDataItem>();
                                var groupKey = prop.Name;
                                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                                {
                                    groupKey += ".Id";
                                }
                                if (options == "All Time")
                                {
                                    results = logic.GetModels(data, session).CastReflected(realType).Where(prop.Name + " != null").GroupBy(groupKey).Select("new { Key, Count() AS Count }").ToDynamicList().Select(s => new ChartHelpers.CountGroupModel.CountGroupDataItem()
                                    {
                                        Name = TextHelpers.CounterGroupLegendNameFromKey(((object)s.Key)?.ToString(), prop),
                                        Count = ((int)s.Count)
                                    }).ToList();
                                }

                                if (options == "Today")
                                {
                                    var co = DateTime.Now.Date;
                                    results = logic.GetModels(data, session).Where(w => w.Created > co).CastReflected(realType).GroupBy(prop.Name).Select("new { Key, Count() AS Count }").ToDynamicList().Select(s => new ChartHelpers.CountGroupModel.CountGroupDataItem()
                                    {
                                        Name = TextHelpers.CounterGroupLegendNameFromKey(((object)s.Key)?.ToString(), prop),
                                        Count = ((int)s.Count)
                                    }).ToList();
                                }

                                if (options == "This Week")
                                {
                                    var co = DateTime.Now.Date.AddDays(-7);
                                    results = logic.GetModels(data, session).Where(w => w.Created > co).CastReflected(realType).GroupBy(prop.Name).Select("new { Key, Count() AS Count }").ToDynamicList().Select(s => new ChartHelpers.CountGroupModel.CountGroupDataItem()
                                    {
                                        Name = TextHelpers.CounterGroupLegendNameFromKey(((object)s.Key)?.ToString(), prop),
                                        Count = ((int)s.Count)
                                    }).ToList();
                                }

                                if (options == "This Month")
                                {
                                    var co = DateTime.Now.Date.AddDays(-30);
                                    results = logic.GetModels(data, session).Where(w => w.Created > co).CastReflected(realType).GroupBy(prop.Name).Select("new { Key, Count() AS Count }").ToDynamicList().Select(s => new ChartHelpers.CountGroupModel.CountGroupDataItem()
                                    {
                                        Name = TextHelpers.CounterGroupLegendNameFromKey(((object)s.Key)?.ToString(), prop),
                                        Count = ((int)s.Count)
                                    }).ToList();
                                }

                                if (options == "This Year")
                                {
                                    var co = DateTime.Now.Date.AddDays(-365);
                                    results = logic.GetModels(data, session).Where(w => w.Created > co).CastReflected(realType).GroupBy(prop.Name).Select("new { Key, Count() AS Count }").ToDynamicList().Select(s => new ChartHelpers.CountGroupModel.CountGroupDataItem()
                                    {
                                        Name = TextHelpers.CounterGroupLegendNameFromKey(((object)s.Key)?.ToString(), prop),
                                        Count = ((int)s.Count)
                                    }).ToList();
                                }

                                if (prop.IsDictionary())
                                {
                                    var dicKey = prop.GetCustomAttribute(typeof(CoreDictionary)) as CoreDictionary;
                                    var dicItems = data.Set<DictionaryItem>().Where(w => w.Dictionary.Key == dicKey.Key);
                                    foreach (var key in results)
                                    {
                                        var match = dicItems.SingleOrDefault(s => s.Key == key.Name.Replace(" ", ""));
                                        if (match != null) { key.Name = match.Name; }
                                    }
                                }
                                if (typeof(BaseEntity).IsAssignableFrom(prop.PropertyType))
                                {
                                    foreach (var key in results)
                                    {
                                        var st = BaseDB.GetDBTypeFromName(prop.PropertyType.Name);
                                        var slogic = st.GetBaseEntityLogic();
                                        var match = slogic.GetModel(data, session, key.Name);
                                        if (match != null) { key.Name = match.ToString(); } else { key.Name = "None"; }
                                    }
                                }
                                var ret = new ChartHelpers.CountGroupModel()
                                {
                                    Title = prop.Name,
                                    DataSets = results
                                };
                                data.Database.CloseConnection();
                                return ret;

                            }
                        }
                        catch (Exception e)
                        {
                            throw e;
                        }

                    }
                });
            }

            if (realType.Meta().AuditTrail && false)
            {
                // graph of edits vs deletes vs creates vs active users per day 
                var modelType = realType.Name;
                var co = DateTime.Now.AddDays(-30);
                // var audits = session.Data.Set<AuditLog>().Where(w => w.ModelType == modelType && w.Created > co).Where(w => w.Type == Constants.AuditLogTypes.Created || w.Type == Constants.AuditLogTypes.Deleted || w.Type == Constants.AuditLogTypes.Created).Include(o => o.Creator).ToList();
                //var activeUser = audits.Select(s => s.Creator).Distinct().ToList();
                ret.Add(new DashboardXYDateTimeChart(realType.Name + "_Chart_Activity_Dates")
                {
                    Title = "Activity",
                    DataProvider = (x, y) =>
                    {

                        using (var data = session.NewContext())
                        {
                            /*
                            var creates = "SELECT * FROM `auditlog` USE INDEX (IX_AuditLog_ModelType_Type_Created) WHERE `ModelType` = '" + realType.Name + "' AND `Type` = " + (int)AuditLogTypes.Created + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var createGrpupedbyDate = data.Set<AuditLog>().FromSqlRaw(creates).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();

                            var edits = "SELECT * FROM `auditlog` USE INDEX (IX_AuditLog_ModelType_Type_Created) WHERE  `ModelType` = '" + realType.Name + "' AND `Type` = " + (int)AuditLogTypes.ObjectEdit + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var editsGroupdByDate = data.Set<AuditLog>().FromSqlRaw(edits).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();

                            var deletes = "SELECT * FROM `auditlog` USE INDEX (IX_AuditLog_ModelType_Type_Created) WHERE  `ModelType` = '" + realType.Name + "' AND `Type` = " + (int)AuditLogTypes.Deleted + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var deletesGroupdByDate = data.Set<AuditLog>().FromSqlRaw(deletes).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();


                            var views = "SELECT * FROM 'auditlog' USE INDEX (IX_AuditLog_ModelType_Type_Created) WHERE  'ModelType' = '" + realType.Name + "' AND 'Type' = " + (int)AuditLogTypes.ViewDetails + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var viewsGroupdByDate = data.Set<AuditLog>().FromSqlRaw(views).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();
                            */
                            var coa = DateTime.Now.AddDays(-30);
                            var cob = DateTime.Now;

                            var creates = "SELECT * FROM 'auditlog' WHERE 'ModelType' = '" + realType.Name + "' AND 'Type' = " + (int)AuditLogTypes.Created + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var createGrpupedbyDate = data.Set<AuditLog>().Where(w => w.ModelType == realType.Name && w.Type == AuditLogTypes.Created && w.Created > coa && w.Created < cob).GroupBy(g => new { Date = g.Created }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();// data.Set<AuditLog>().FromSqlRaw(creates).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();

                            var edits = "SELECT * FROM 'AuditLog' WHERE  'ModelType' = '" + realType.Name + "' AND 'Type' = " + (int)AuditLogTypes.ObjectEdit + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var editsGroupdByDate = data.Set<AuditLog>().Where(w => w.ModelType == realType.Name && w.Type == AuditLogTypes.ObjectEdit && w.Created > coa && w.Created < cob).GroupBy(g => new { Date = g.Created }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();// data.Set<AuditLog>().FromSqlRaw(edits).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();

                            var deletes = "SELECT * FROM 'AuditLog' WHERE  'ModelType' = '" + realType.Name + "' AND 'Type' = " + (int)AuditLogTypes.Deleted + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var deletesGroupdByDate = data.Set<AuditLog>().Where(w => w.ModelType == realType.Name && w.Type == AuditLogTypes.Deleted && w.Created > coa && w.Created < cob).GroupBy(g => new { Date = g.Created }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();// data.Set<AuditLog>().FromSqlRaw(deletes).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();


                            var views = "SELECT * FROM 'AuditLog' WHERE  'ModelType' = '" + realType.Name + "' AND 'Type' = " + (int)AuditLogTypes.ViewDetails + " AND  Created > '" + DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") + "' AND Created < '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            var viewsGroupdByDate = data.Set<AuditLog>().Where(w => w.ModelType == realType.Name && w.Type == AuditLogTypes.ViewDetails && w.Created > coa && w.Created < cob).GroupBy(g => new { Date = g.Created }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();// data.Set<AuditLog>().FromSqlRaw(views).GroupBy(g => new { Date = EF.Property<DateTime>(g, "Created").Date }).Select(s => new { Date = s.Key.Date, Count = s.Count() }).ToList();

                            var end = DateTime.Now.AddDays(1).Date.AddSeconds(-5);
                            var start = DateTime.Now.Date.AddDays(-28);
                            var dates = Enumerable.Range(0, 1 + end.Subtract(start).Days).Select(offset => start.AddDays(offset)).ToArray();
                            // data.Dispose();
                            return new ChartHelpers.XYDateTimeModel()
                            {
                                DataSets = new List<ChartHelpers.XYDateTimeModel.XYDateTimeDataGroup>()
                             {
                                 new ChartHelpers.XYDateTimeModel.XYDateTimeDataGroup(){ Name = "Created", Items = dates.Select(s => new ChartHelpers.XYDateTimeModel.XYDateTimeDataPoint(){
                                      Date = s,
                                      Count = createGrpupedbyDate.SingleOrDefault(w => w.Date == s)?.Count ?? 0
                                     }).ToList()
                                 },
                                 new ChartHelpers.XYDateTimeModel.XYDateTimeDataGroup(){ Name = "Edited", Items = dates.Select(s => new ChartHelpers.XYDateTimeModel.XYDateTimeDataPoint(){
                                      Date = s,
                                      Count = editsGroupdByDate.SingleOrDefault(w => w.Date == s)?.Count ?? 0
                                     }).ToList()
                                 },
                                 new ChartHelpers.XYDateTimeModel.XYDateTimeDataGroup(){ Name = "Deleted", Items = dates.Select(s => new ChartHelpers.XYDateTimeModel.XYDateTimeDataPoint(){
                                      Date = s,
                                      Count = deletesGroupdByDate.SingleOrDefault(w => w.Date == s)?.Count ?? 0
                                     }).ToList()
                                 },
                                 new ChartHelpers.XYDateTimeModel.XYDateTimeDataGroup(){ Name = "Viewed", Items = dates.Select(s => new ChartHelpers.XYDateTimeModel.XYDateTimeDataPoint(){
                                      Date = s,
                                      Count = viewsGroupdByDate.SingleOrDefault(w => w.Date == s)?.Count ?? 0
                                     }).ToList()
                                 }
                             }
                            };

                        }

                    }
                });

                if (false)
                {
                    // table of edited recently
                    ret.Add(new DashboardTable(realType.Name + "_Table_Recently_Edited")
                    {
                        Title = "Recently Updated",
                        Color = ColorType.Warning,
                        DataProvider = (x, y) =>
                        {
                            using (var data = session.NewContext())
                            {
                                var items = data.Set<AuditLog>().Where(w => w.ModelType == realType.Name && w.Type == AuditLogTypes.ObjectEdit).OrderBy(o => o.Created).Include(s => s.Creator).Take(5).ToList();
                                return new DashboardTableDataSource()
                                {
                                    Fields = "User,Item,Date",
                                    Models = items.Select(s => new { User = s.Creator, Item = s.ToString(), Date = s.Created }).Cast<object>().ToList()
                                };

                            }
                        }
                    });
                    //table of created recently*/
                    ret.Add(new DashboardTable(realType.Name + "_Table_Recently_Created")
                    {
                        Title = "Recently Created",
                        Color = ColorType.Success,
                        DataProvider = (x, y) =>
                        {
                            using (var data = session.NewContext())
                            {
                                var items = data.Set<AuditLog>().Where(w => w.ModelType == realType.Name && w.Type == AuditLogTypes.Created).OrderBy(o => o.Created).Include(s => s.Creator).Take(5).ToList();
                                return new DashboardTableDataSource()
                                {
                                    Fields = "User,Item,Date",
                                    Models = items.Select(s => new { User = s.Creator, Item = s.ToString(), Date = s.Created }).Cast<object>().ToList()
                                };

                            }
                        }
                    });

                    // table of recent active users
                    ret.Add(new DashboardTable(realType.Name + "_Table_Recently_Active_Users")
                    {
                        Title = "Recent Active Users",
                        Color = ColorType.Purple,
                        DataProvider = (x, y) =>
                        {
                            using (var data = session.NewContext())
                            {
                                var items = data.Set<AuditLog>().Where(w => w.ModelType == realType.Name && w.Type == AuditLogTypes.ObjectEdit || w.Type == AuditLogTypes.Created || w.Type == AuditLogTypes.Deleted).OrderBy(o => o.Created).Include(s => s.Creator).Take(150).ToList().GroupBy(g => g.Creator).Select(s => new { User = s.Key, Action = s.First() }).Take(5).ToList();
                                return new DashboardTableDataSource()
                                {
                                    Fields = "User,Action,Date",
                                    Models = items.Select(s => new { User = s.User, Action = s.Action.Type, Date = s.Action.Created }).Cast<object>().ToList()
                                };

                            }
                        }
                    });
                }
            }

            var entry = CoreUI.DashboardViews.GetEntry(realType);

            foreach (var item in entry.DashboardItems.OrderBy(o => o.Index))
            {
                if (item.ShouldShow(session))
                {
                    ret.Add(item.DashboardItem);
                }
            }
            return ret;
        }

    }
}
