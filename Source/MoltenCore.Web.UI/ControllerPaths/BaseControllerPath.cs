using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using MoltenCore.Web.UI.Components;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ControllerPaths
{
    public class ControllerPathContainer {
        public virtual void Init() { }
    }
    public class ControllerView
    {
        public enum Type
        {
            BlazorView,
            RazorView,
            DetailsView,
            InfoView,
            DashboardView,
            TableView,
            Action
        }
    }

    public class BaseControllerPath
    {
        public BaseControllerPath(string group, string name, string roles) { Name = name; Group = group; Roles = roles; }
        public string Name { get; set; }
        public WebIcon Icon { get; set; }
        public string Group { get; set; }
        public string Roles { get; set; }
        public bool EnableMenu { get; set; } = false;
        public ControllerView.Type Type { get; set; }

        public T GetView<T>(SessionService session, BaseComponent com)
        {
            return (T)View(session, com);
        }

        public virtual object View(SessionService session, BaseComponent com)
        {
            return null;
        }

        public async Task<bool> CanView(SessionService session)
        {
            if (String.IsNullOrEmpty(Roles)) { return true; }
            var result = session.IsInAnyRoles(Roles);
            return result;
        }
    }
    public class ActionControllerPath : BaseControllerPath
    {
        public Func<Controller, ISessionService, Task<IActionResult>> Action { get; set; }
        public ActionControllerPath(string group, string name, Func<Controller,ISessionService,Task<IActionResult>> action, string roles = null) : base(group, name, roles)
        {
            Action = action;
            CoreUI.ControllerPaths.Paths.Add(this);
            Type = ControllerView.Type.Action;
        }
        public override object View(SessionService session, BaseComponent com)
        {
            return null;
        }
    }
    public class BlazorControllerPath : BaseControllerPath
    {
        public Type ComponentType { get; set; }
        public List<KeyValuePair<string, object>> Args { get; set; }
        public BlazorControllerPath(string group, string name, Type componentType, List<KeyValuePair<string,object>> args = null, string roles = null) : base(group, name,roles) 
        {
            Args = args;
            if (Args == null) { Args = new List<KeyValuePair<string, object>>(); }
            ComponentType = componentType; 
            CoreUI.ControllerPaths.Paths.Add(this); 
            Type = ControllerView.Type.BlazorView; 
        }
        public override object View(SessionService session, BaseComponent com)
        {
            return null;
        }
    }

    public class RazorControllerPath : BaseControllerPath
    {
        public RazorControllerPath(string group, string name, Func<SessionService,BaseComponent, DetailsViewContext> view, string roles = null) : base(group, name, roles) 
        { 
            GenerateView = view;
            CoreUI.ControllerPaths.Paths.Add(this); 
            Type = ControllerView.Type.RazorView;
        }
        public override object View(SessionService session, BaseComponent com)
        {
            return GenerateView(session, com);
        }
        public Func<SessionService,BaseComponent, DetailsViewContext> GenerateView { get; set; } = (session, component) => { return null; };
    }

    public class DetailsControllerPath : BaseControllerPath
    {
        public DetailsControllerPath(string group, string name, Func<SessionService,BaseComponent, DetailsViewContext> view, string roles = null) : base(group, name, roles) 
        { 
            GenerateView = view;
            CoreUI.ControllerPaths.Paths.Add(this);
            Type = ControllerView.Type.DetailsView;
        }
        public override object View(SessionService session, BaseComponent com)
        {
            return GenerateView(session, com);
        }
        public Func<SessionService,BaseComponent,DetailsViewContext> GenerateView { get; set; } = (session, component) => { return null; };
    }

    public class InfoControllerPath : BaseControllerPath
    {
        public InfoControllerPath(string group, string name, Func<SessionService,BaseComponent, InfoViewContext> view, string roles = null) : base(group, name, roles) 
        { 
            GenerateView = view;
            CoreUI.ControllerPaths.Paths.Add(this); 
            Type = ControllerView.Type.InfoView; 
        }
        public override object View(SessionService session, BaseComponent com)
        {
            return GenerateView(session, com);
        }
        public Func<SessionService,BaseComponent, InfoViewContext> GenerateView { get; set; } = (session, component) => { return null; };
    }

    public class DashboardControllerPath : BaseControllerPath
    {
        public DashboardControllerPath(string group, string name, Func<SessionService,BaseComponent, DashboardViewContext> view, string roles = null) : base(group, name, roles) 
        {
            GenerateView = view;
            CoreUI.ControllerPaths.Paths.Add(this); 
            Type = ControllerView.Type.DashboardView; 
        }
        public override object View(SessionService session, BaseComponent com)
        {
            return GenerateView(session, com);
        }
        public Func<SessionService,BaseComponent, DashboardViewContext> GenerateView { get; set; } = (session, component) => { return null; };
    }

    public class ListingControllerPath : BaseControllerPath
    {
        public ListingControllerPath(string group, string name, Func<SessionService,BaseComponent, ListingViewContext2> view, string roles = null) : base(group,name, roles) 
        { 
            GenerateView = view;
            CoreUI.ControllerPaths.Paths.Add(this); 
            Type = ControllerView.Type.TableView; 
        }
        public override object View(SessionService session, BaseComponent com)
        {
            return GenerateView(session, com);
        }
        public Func<SessionService,BaseComponent, ListingViewContext2> GenerateView { get; set; } = (session, component) => { return null; };
    }
}
