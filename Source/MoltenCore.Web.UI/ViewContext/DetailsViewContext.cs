using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using MoltenCore.Web.UI.Components;
using MoltenCore.Web.UI.Components.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewContext
{
    public class DetailsViewContext
    {
        public DetailsViewContext()
        {
            ActionProvider = (x) => {
                return new List<CoreLogic.TypeActions.EntityInstanceAction>();
            };
        }
        public List<DetailsViewTab> Tabs { get; set; } = new List<DetailsViewTab>();
        public Func<DetailsViewComponent, List<CoreLogic.TypeActions.EntityInstanceAction>> ActionProvider { get; set; }
        public string Title { get;  set; }
        public string BackUrl { get; set; }
        public object Model { get; set; }
        public HeaderModes HeaderMode { get; set; }
        public Type CustomerHeaderComponentType { get; set; }
        public Type DataType { get; internal set; }

        public enum HeaderModes
        {
            Default,
            CustomComponent,
            None
        }
    }

    /*
    public class DetailsViewActions
    {
        public static DetailsViewActions CreateAction(string name, WebIcon icon, Func<DetailsViewComponent, object, Task<Response>> action)
        {
            var ret = new DetailsViewActions();
            ret.Icon = icon;
            ret.Name = name;
            ret.Action = action;
            ret.Type = ActionTypes.Action;
            return ret;
        }
        public class Response
        {
            public Response(bool refresh = false)
            {
                ForceRefresh = refresh;
            }

            public bool ForceRefresh { get; set; }
        }

        public string Name { get; set; }
        public WebIcon Icon { get; set; }
        public Func<DetailsViewComponent, object, string> Url { get; set; }
        public Func<DetailsViewComponent, object, string> OnClick { get; set; }
        public Func<DetailsViewComponent,object, Task<Response>> Action { get; set; }
        public ActionTypes Type { get; set; }

        public Type CreateType { get; set; }
        public object ParentModel { get; set; }

        public enum ActionTypes
        {
            Url,
            Javascript,
            ExternalUrl,
            CreateView,
            Action
        }
    }*/

    public class DetailsViewTab
    {
        public DetailsViewTab(string name, WebIcon icon, Func<DetailsViewInitializationContext,DetailsViewTabView> tab, Func<IUserInteraction, string> badgeProvider = null)
        {
            Name = name;
            Icon = icon;
            Tab = tab;
            Badge = badgeProvider;
            if (Badge == null)
            {
                Badge = (ui) => { return null; };
            }
        }

        public string Name { get; set; }
        private string CachedBadge = null;
        private DateTime LastBadgeUpdate = DateTime.Now.AddDays(-1);
        private Func<IUserInteraction, string> Badge { get; set; }

        public string GetBadge(IUserInteraction ui)
        {
            if (LastBadgeUpdate > DateTime.Now.AddSeconds(-5) && CachedBadge != null) { return CachedBadge; }
            CachedBadge = Badge(ui);
            LastBadgeUpdate = DateTime.Now;
            return CachedBadge;
        }
        public ColorType Color { get; set; } = ColorType.Danger;
        public WebIcon Icon { get; set; }
        public Func<DetailsViewInitializationContext, DetailsViewTabView> Tab { get; set; }

        public List<DetailsViewCommandButton> Commands { get; set; }
    }

    public class DetailsViewInitializationContext
    {
        public DetailsViewInitializationContext(SessionService sess, object model, DetailsViewComponent com, IUserInteraction ui, string controllerPath, string id) 
        { 
            Session = sess; 
            Model = model; 
            Component = com; 
            Interaction = ui;
            Id = id;
            ControllerView = controllerPath;
        }
        public SessionService Session { get; set; }
        public object Model { get; set; }
        public DetailsViewComponent Component { get; set; }
        public IUserInteraction Interaction { get; set; }
        public string ControllerView { get; set; }
        public string Id { get; set; }
    }

    public class DetailsViewCommandButton
    {
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
        public string OnClick { get; set; }
        public Action Command { get; set; }
    }

    public class DetailsViewTabView
    {        
    }

    public class DetailsBlazorTabView : DetailsViewTabView
    {
        public Type Type { get; set; }
        public List<KeyValuePair<string, object>> Args { get; set; }
        public DetailsBlazorTabView(Type type, List<KeyValuePair<string,object>> args = null)
        {
            if(args == null)
            {
                Args = new List<KeyValuePair<string, object>>();
            }
            else
            {
                Args = args;
            }
            Type = type;
        }
    }

    public class InfoViewViewTabPanel : DetailsViewTabView
    {
        public InfoViewContext Context { get; set; }
        public InfoViewViewTabPanel(InfoViewContext context)
        {
            Context = context;
        }
    }

    public class DetailsViewTabListPanel : DetailsViewTabView
    {
        public IQueryable<object> Items { get; set; }
        public string Fields { get; set; }
        public Type Type { get; set; }
        public object ParentModel { get; set; }
        public bool IsTypeMode { get; set; }
        public bool Archive { get; set; }
        public Guid? DynamicTypeId { get; set; }
        public DetailsViewTabListPanel(string fields, IQueryable<object> items, object parent = null, Type type = null, bool archive = false)
        {
            Fields = fields;
            Items = items;
            Type = type;
            ParentModel = parent;
            Archive = archive;
        }
        public DetailsViewTabListPanel(Type type, object parent = null, bool archive = false)
        {
            Archive = archive;
            ParentModel = parent;
            Type = type;
            IsTypeMode = true;
        }
    }

    public class DetailsViewTabMapPanel : DetailsViewTabView
    {
        public List<MapViewContext.MultiModeModel> Sets;

        public IQueryable<object> Items { get; set; }
        public string Field { get; set; }
        public Type Type { get; set; }
        public object ParentModel { get; set; }
        public DetailsViewTabMapPanel(string field, IQueryable<object> items, object parent = null, Type type = null)
        {
            Field = field;
            Items = items;
            Type = type;
            ParentModel = parent;
        }

        public DetailsViewTabMapPanel(List<MapViewContext.MultiModeModel> sets, object parent = null)
        {
            ParentModel = parent;
            Sets = sets;
        }
    }

    public class BaseEntityDetailsViewTabFormPanel : DetailsViewTabView
    {
        public Guid Id { get; set; }
        public string Type { get; set; }

        public BaseEntityDetailsViewTabFormPanel(Guid id, string type)
        {
            Id = id;
            Type = type;
        }
    }

    public class BaseEntityCommentsViewTabFormPanel : DetailsViewTabView
    {
        public Guid Id { get; set; }
        public string Type { get; set; }

        public BaseEntityCommentsViewTabFormPanel(Guid id, string type)
        {
            Id = id;
            Type = type;
        }
    }

    public class BaseEntityUserTaggingViewTabFormPanel : DetailsViewTabView
    {
        public Guid Id { get; set; }
        public string Type { get; set; }

        public BaseEntityUserTaggingViewTabFormPanel(Guid id, string type)
        {
            Id = id;
            Type = type;
        }
    }

    public class BaseEntityNotesViewTabFormPanel : DetailsViewTabView
    {
        public Guid Id { get; set; }
        public string Type { get; set; }

        public BaseEntityNotesViewTabFormPanel(Guid id, string type)
        {
            Id = id;
            Type = type;
        }
    }



    public class BaseEntityAttachmentsViewTabFormPanel : DetailsViewTabView
    {
        public Guid Id { get; set; }
        public string Type { get; set; }

        public BaseEntityAttachmentsViewTabFormPanel(Guid id, string type)
        {
            Id = id;
            Type = type;
        }
    }

    public class PocoDetailsViewTabFormPanel : DetailsViewTabView
    {
        public object Model { get; set; }
        public string Fields { get; set; }
        public Action OnSave { get; set; }

        public PocoDetailsViewTabFormPanel(object model, string fields, Action onsave)
        {
            Model = model;
            Fields = fields;
            OnSave = onsave;
        }
    }

    public class DashboardTabPanel : DetailsViewTabView
    {
        public DashboardViewContext Model { get; set; }
        public DashboardTabPanel(DashboardViewContext model)
        {
            Model = model;
        }
    }
}
