using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Data;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Utility;
using MoltenCore.Web.Models;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI;
using MoltenCore.Web.UI.ControllerPaths;
using MoltenCore.Web.UI.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Web.Portal;
 
namespace MoltenCore.Web.Controllers
{
    public class BaseController : Controller, IMoltenCoreController
    {
        protected override void Dispose(bool disposing)
        {
            Session = null;
            UIContext = null;
            base.Dispose(disposing);
        }
        public static bool HasSetupRoles { get; set; }
        public static bool HasSetupDictionaries { get; set; }
        public static bool HasSeeded { get; set; }
        public UIContext UIContext { get; set; }
        public SessionService Session { get; set; }
        public BaseController(SessionService session)
        {
            
            Session = session;
        }

        public BaseDB Data
        {
            get { return Session.Data; }
        }


        public async override Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            try
            {
                await CoreInit.Init(Session); 
                CoreLogic.Events.System.Handlers.TriggerWebRequest(new CoreLogic.Events.System.Handlers.WebRequestEvent(Request.GetDisplayUrl(), CoreLogic.Events.System.Handlers.WebRequestEvent.Sources.Web, Session?.CurrentUser?.Id, RequestIPAddress));
                if(Settings.Current().Features.History)
                {
                    HistoryLogic.AddHistory(Session, Request.HttpContext.Request.GetDisplayUrl());
                }
                if(User.Identity.IsAuthenticated)
                {
                    if(Session.CurrentUser == null)
                    {
                        var Cookieoption1 = new CookieOptions();
                        Cookieoption1.Path = HttpContext.Request.PathBase;

                        foreach (var cookieKey in Request.Cookies.Keys)
                        {
                            HttpContext.Response.Cookies.Delete(cookieKey, Cookieoption1);
                        }
                    }
                }

                if (Session.IsAuthenticated)
                {
                    Session.UpdateUserRequestTime();
                }
                UIContext = new UIContext(Request.Host.ToString(), Request.Path, RequestIPAddress, Session);
                GenerateUI();

                ViewBag.UIContext = UIContext;
                ViewBag.Session = Session;
            }
            catch(Exception e)
            {

            }
                await base.OnActionExecutionAsync(context, next);
        }
        static Random Rand = new Random();
        public object RandomEnum(Type type)
        {
            var items = Enum.GetValues(type).ToDynamicArray();
            var num = Rand.Next(0, items.Length);
            return items[num];
        }
    
        public void GenerateUI()
        {
            UIContext.Breadcrumb.Add(new BreadcrumbItem(Settings.Current().Platform.Name, "/"));
            if (UIContext.RequestPath.ToString().StartsWith("/core/") && !UIContext.RequestPath.ToString().Contains("/core/view/"))
            {
                var segs = UIContext.RequestPath.ToString().Replace("/core/", "").Replace("index", "Listing View").Split('/').ToList();
                if (segs.Contains("details"))
                {
                    segs = segs.Take(2).ToList();
                }
                var meta = BaseDB.GetDBTypeFromName(segs[0]).Meta();
                var plural = meta.Plural;
                var link = "/core/"+ segs[0] + "/home";
                if (meta.App != null) { UIContext.Breadcrumb.Add(new BreadcrumbItem(meta.App, null)); }
                UIContext.Breadcrumb.Add(new BreadcrumbItem(plural, link));
                segs = segs.Skip(1).ToList();
                foreach (var seg in segs)
                {
                    UIContext.Breadcrumb.Add(new BreadcrumbItem(seg.Replace("listing", "Listing View").Replace("create", "Create").Replace("dashboard", "Dashboard").Replace("details", "Details").AddCapitals().AddSpaces(), null));
                }
            }
            else if (UIContext.RequestPath.ToString().Contains("/core/view/"))
            {
                var fnl = UIContext.RequestPath.ToString().Split(new string[] { "/core/view/" }, StringSplitOptions.None).Last().Split(new string[] { "/" }, StringSplitOptions.None).ToList();
                var name = fnl[1];
                var group = fnl[0];
                var view = CoreUI.ControllerPaths.Find(group, name);
                if (view != null)
                {
                    UIContext.Breadcrumb.Add(new BreadcrumbItem(view.Group.AddSpaces(), null));
                    UIContext.Breadcrumb.Add(new BreadcrumbItem(view.Name.AddSpaces(), null));
                }
            }

            CoreUI.Navigation.GenerateWebUIContext(Session, UIContext.Navigation);
        }

        public void OnActionExecuted()
        {
            
        }

        public void OnActionExecuting()
        {
            
        }

        public string RequestIPAddress
        {
            get
            {
                return Request.HttpContext.Connection.RemoteIpAddress?.ToString();
            }
        }
    }
}
