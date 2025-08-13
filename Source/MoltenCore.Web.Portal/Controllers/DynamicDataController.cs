using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Utility;
using MoltenCore.Web.Models;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI;
using MoltenCore.Web.UI.ControllerPaths;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Diagnostics;
using MoltenCore.Data.SQL.Entities.Dynamic;
using System.IO;

namespace MoltenCore.Web.Controllers
{
    [Authorize]
    public class DynamicDataController : BaseController
    {
        private readonly ILogger<DynamicDataController> _logger;

        public DynamicDataController(ILogger<DynamicDataController> logger, SessionService session) : base(session)
        { 
            _logger = logger;
        }

        public IActionResult Index(string type)
        {
            return Redirect("/core/" + type + "/listing");
        }

        public ActionResult File(string id)
        {
            var path = System.IO.Path.Join(Session.PrivateUploadPath, id);
            var bytes = System.IO.File.ReadAllBytes(path);
            var mime = "";
            if (path.ToLower().EndsWith(".png")) { mime = "image/png"; }
            if (path.ToLower().EndsWith(".jpg")) { mime = "image/jpg"; }
            if (path.ToLower().EndsWith(".jpeg")) { mime = "image/jpeg"; }
            if (path.ToLower().EndsWith(".mp4")) { mime = "video/mp4"; }
            if (path.ToLower().EndsWith(".mpeg4")) { mime = "video/mpeg4"; }
            if (path.ToLower().EndsWith(".png")) { mime = "image/png"; }
            return base.File(bytes, mime);
        }

        public async Task<IActionResult> Avatar(string type, string id, bool thumb = true)
        {
            var entity = Session.GetModel(type, id, false);
            var avatar = entity.GetType().GetBaseEntityLogic().AvatarImagePath(Session, entity, thumb);
            if (avatar != null)
            {
                var t = "image/jpg";
                if (avatar.ToLower().EndsWith("jpg") || avatar.ToLower().EndsWith("jpeg")) { t = "image/jpg"; }
                if (avatar.ToLower().EndsWith("png")) { t = "image/png"; }
                if (avatar.ToLower().EndsWith("gif")) { t = "image/gif"; }
                return base.File(System.IO.File.ReadAllBytes(avatar), t);
            }
            return NotFound();
        }

        public async Task<IActionResult> UploadPhoto(string type, string id)
        {
            var url = "";
            var tmp = System.IO.Path.GetTempFileName();
            var file = Request.Form.Files[0];
            using (var stream = new FileStream(tmp, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var model = Session.GetModel(type, id);
            var realType = BaseDB.GetDBTypeFromName(type);
            if (model == null)
            {
                var image = new ImageAttachment() { ModelType = realType.Name, ModelId = new Guid(id), Image = new Data.SQL.Entities.Owned.UploadedImage() };
                image.Image.WriteFile(tmp, file.FileName, Session.WebUploadPath, null);
                Session.Data.Add(image);
                Session.SaveChanges();
                url = "/dynamicdata/image/" + image.Id;
            }
            else
            {
                var img = await model.Logic(Session).AddPhoto(System.IO.File.ReadAllBytes(tmp), file.FileName);
                url = "/dynamicdata/image/" + img.Id;
            }
            System.IO.File.Delete(tmp);
            return Json(url);
        }
        public async Task<IActionResult> Image(Guid id)
        {
            var img = Session.Data.Set<ImageAttachment>().FirstOrDefault(f => f.Id == id);
            return File(System.IO.File.ReadAllBytes(img.Image.FilePath), "image/" + img.Image.Extension.ToLower());
        }
        public async Task<IActionResult> Upload(string type, string id)
        {
            var realType = BaseDB.GetDBTypeFromName(type);
            var meta = realType.Meta();

            if (meta.Attachments || meta.Photos)
            {
                var onlyImages = !meta.Attachments && meta.Photos;
                var onlyfiles = meta.Attachments && !meta.Photos;

                var url = "";
                var tmp = System.IO.Path.GetTempFileName();
                var file = Request.Form.Files[0];

                var IsImage = file.FileName.ToLower().EndsWith(".png") || file.FileName.ToLower().EndsWith(".jpg") || file.FileName.ToLower().EndsWith(".jpeg") || file.FileName.ToLower().EndsWith(".gif");
                if (!IsImage && onlyImages) { return null; }

                using (var stream = new FileStream(tmp, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                var model = Session.GetModel(type, id);
                if (model == null)
                {
                    if(IsImage && meta.Photos)
                    {
                        var image = new ImageAttachment() { ModelType = realType.Name, ModelId = new Guid(id), Image = new Data.SQL.Entities.Owned.UploadedImage() };
                        image.Image.WriteFile(tmp, file.FileName, Session.WebUploadPath, null);
                        Session.Data.Add(image);
                        Session.SaveChanges();
                        url = "/dynamicdata/image/" + image.Id;
                    }
                    else
                    {
                        var image = new Attachment() { ModelType = realType.Name, ModelId = new Guid(id), File = new Data.SQL.Entities.Owned.UploadedFile() };
                        image.File.WriteFile(tmp, file.FileName, Session.WebUploadPath, null);
                        Session.Data.Add(image);
                        Session.SaveChanges();
                        url = "/dynamicdata/image/" + image.Id;
                    }
                   
                }
                else
                {
                    if (IsImage && meta.Photos)
                    {
                        var img = await model.Logic(Session).AddPhoto(System.IO.File.ReadAllBytes(tmp), file.FileName);
                        url = "/dynamicdata/image/" + img.Id;
                    }
                    else
                    {
                        var image = new Attachment() { ModelType = realType.Name, ModelId = new Guid(id), File = new Data.SQL.Entities.Owned.UploadedFile() };
                        image.File.WriteFile(tmp, file.FileName, Session.WebUploadPath, null);
                        Session.Data.Add(image);
                        Session.SaveChanges();
                        url = "/dynamicdata/image/" + image.Id;
                    }
                }
                System.IO.File.Delete(tmp);
                return Json(url);
            }
            return null;
        }


        public IActionResult Dashboard(string type)
        {
            Trace.WriteLine("Requested Dashboard Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_", "");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasDashboardPermissions(Session))
                {
                    ViewBag.Type = type;
                    ViewBag.Title = dynamicDefinition.Plural;
                    return View("~/Views/DynamicData/Dashboard.cshtml");
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasDashboardPermissions(Session))
                {
                    if (BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.Dashboard && BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.All) { return NotFound(); }
                    Session.AddAuditLog(Session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.ViewDashboard, BaseDB.GetDBTypeFromName(type), default(Guid));
                    ViewBag.Type = type;
                    var t = BaseDB.GetDBTypeFromName(type);
                    var meta = t.Meta();
                    ViewBag.Title = meta.Plural;
                    CoreLogic.Events.Entity.Handlers.TriggerViewedDashboard(new CoreLogic.Events.Entity.Handlers.ViewedDashboardEvent(t));
                    return View("~/Views/DynamicData/Dashboard.cshtml");
                }
            }
            return Unauthorized();
        }

        public IActionResult Type(string type)
        {
            Trace.WriteLine("Requested Type Admin Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_", "");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasAdminPermissions(Session))
                {
                    ViewBag.Type = type;
                    ViewBag.Title = dynamicDefinition.Plural;
                    return View("~/Views/DynamicData/Admin.cshtml");
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasAdminPermissions(Session))
                {
                    ViewBag.Type = type;
                    var t = BaseDB.GetDBTypeFromName(type);
                    var meta = t.Meta();
                    ViewBag.Title = meta.Plural;
                    return View("~/Views/DynamicData/Admin.cshtml");
                }
            }
            return Unauthorized();
        }

        public IActionResult Home(string type)
        {
            Trace.WriteLine("Requested Type Home Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_", "");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasViewPermissions(Session))
                {
                    ViewBag.Type = type;
                    ViewBag.Title = dynamicDefinition.Plural;
                    return View("~/Views/DynamicData/Composite.cshtml");
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasViewPermissions(Session))
                {
                    ViewBag.Type = type;
                    var t = BaseDB.GetDBTypeFromName(type);
                    var meta = t.Meta();
                    ViewBag.Title = meta.Plural;
                    return View("~/Views/DynamicData/Composite.cshtml");
                }
            }
            return Unauthorized();
        }
        /*
        public ActionResult Icon(string icon, string color)
        {
            var iconModel = WebIcon.FromString(icon);
            var svg = System.IO.File.ReadAllText(localPath);
            svg = svg.Replace("<path", "<path fill=\"" + color + "\" ");

            var data = Encoding.ASCII.GetBytes(svg);
            return File(data, "image/svg+xml");
        }

        public ActionResult IconAsPng(string icon, string color, int size = 100)
        {
            var iconModel = WebIcon.FromString(icon);
            var localPath = this.MapLocalPath(iconModel.SvgUrl);
            var svg = System.IO.File.ReadAllText(localPath);
            svg = svg.Replace("<path", "<path fill=\"" + color + "\" ");

            var doc = new XmlDocument();
            doc.LoadXml(svg);
            var svgDoc = SvgDocument.Open(doc);

            using (var stream = new MemoryStream())
            {
                var bitmap = new Bitmap(size, size);
                svgDoc.Draw(bitmap);
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                var data = stream.ToArray();
                return File(data, "image/png");
            }
        }*/

        public IActionResult Listing(string type)
        {
            Trace.WriteLine("Requested Listing Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_", "");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasListPermissions(Session) || dynamicDefinition.HasListMinePermissions(Session))
                {
                    ViewBag.Type = type;
                    ViewBag.Title = dynamicDefinition.Plural;
                    return View("~/Views/DynamicData/Index.cshtml");
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasListPermissions(Session) ||BaseDB.GetDBTypeFromName(type).HasListTaggedPermissions(Session) || BaseDB.GetDBTypeFromName(type).HasListMinePermissions(Session)|| BaseDB.GetDBTypeFromName(type).HasListAssignedToPermissions(Session))
                {
                    if (BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.Listing && BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.All) { return NotFound(); }
                    Session.AddAuditLog(Session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.ViewListing, BaseDB.GetDBTypeFromName(type), default(Guid));
                    ViewBag.Type = type;
                    var t = BaseDB.GetDBTypeFromName(type);
                    var meta = t.Meta();
                    ViewBag.Title = meta.Plural;
                    CoreLogic.Events.Entity.Handlers.TriggerViewedListing(new CoreLogic.Events.Entity.Handlers.ViewedListingEvent(t));
                    return View("~/Views/DynamicData/Index.cshtml");
                }
            }
            return Unauthorized();
        }

        public IActionResult Map(string type)
        {
            Trace.WriteLine("Requested Map Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_", "");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasListPermissions(Session) || dynamicDefinition.HasListMinePermissions(Session))
                {
                    ViewBag.Type = type;
                    ViewBag.Title = dynamicDefinition.Plural;
                    return View("~/Views/DynamicData/Map.cshtml");
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasListPermissions(Session) || BaseDB.GetDBTypeFromName(type).HasListMinePermissions(Session))
                {
                    if (BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.Listing && BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.All) { return NotFound(); }
                    Session.AddAuditLog(Session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.ViewListing, BaseDB.GetDBTypeFromName(type), default(Guid));
                    ViewBag.Type = type;
                    var t = BaseDB.GetDBTypeFromName(type);
                    var meta = t.Meta();
                    ViewBag.Title = meta.Plural;
                    CoreLogic.Events.Entity.Handlers.TriggerViewedListing(new CoreLogic.Events.Entity.Handlers.ViewedListingEvent(t));
                    return View("~/Views/DynamicData/Map.cshtml");
                }
            }
            return Unauthorized();
        }


        public IActionResult Details(string type, string id)
        {
            Trace.WriteLine("Requested Details Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_", "");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasViewPermissions(Session))
                {
                    ViewBag.Type = type;
                    ViewBag.Id = id;
                    var t = dynamicDefinition.Name;
                    ViewBag.Title = t + " Details";
                    return View();
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasViewPermissions(Session))
                {
                    if (BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.Details && BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.All) { return NotFound(); }
                    var realType = BaseDB.GetDBTypeFromName(type);
                    if (!Guid.TryParse(id, out var xx))
                    {
                        if (int.TryParse(id, out var xxx))
                        {
                            var model = Session.Data.Set(realType).FirstOrDefault(f => f.Ref == xxx);
                            id = model?.Id.ToString();
                        }
                        else
                        {
                            var model = Session.Data.Set(realType).FirstOrDefault(f => f.Key == id);
                            id = model?.Id.ToString();
                        }
                    }
                    Session.AddAuditLog(Session.CurrentUser, Data.TenantId, Constants.AuditLogTypes.ViewDetails, realType, new Guid(id));
                    ViewBag.Type = type;
                    ViewBag.Id = id;
                    var description = Session.GetModels(type).Where(w => w.Id == new Guid(id)).Select(s => new { s.Meta.Description }).FirstOrDefault();
                    ViewBag.Title = (string)(description?.Description ?? (realType.Meta().Name + " Details"));
                    CoreLogic.Events.Entity.Handlers.TriggerViewedDetails(new CoreLogic.Events.Entity.Handlers.ViewedDetailsEvent(BaseDB.GetDBTypeFromName(type), new Guid(id)));
                    return View();
                }
            }
            return Unauthorized();
        }

        public IActionResult Create(string type)
        {
            Trace.WriteLine("Requested Create Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_","");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasCreatePermissions(Session) && dynamicDefinition.CanBeCreated)
                {
                    if (dynamicDefinition != null)
                    {
                        ViewBag.Type = type;
                        ViewBag.Title = "New " + dynamicDefinition.Name;
                        return View();
                    }
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasCreatePermissions(Session) && BaseDB.GetDBTypeFromName(type).Meta().CanBeCreated)
                {
                    if (BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.Create && BaseDB.GetDBTypeFromName(type).Meta().CoreController != CoreController.All) { return NotFound(); }
                    ViewBag.Type = type;
                    var t = BaseDB.GetDBTypeFromName(type);
                    var meta = t.Meta();
                    ViewBag.Title = "New " + meta.Name;
                    return View();
                }
            }
            return Unauthorized();
        }

        public IActionResult Delete(string type, string id)
        {
            Trace.WriteLine("Requested Delete Page:" + type);
            if (type.StartsWith("d_"))
            {
                var dType = type.Replace("d_", "");
                var dynamicDefinition = Data.Set < DynamicDefinition>().FirstOrDefault(s => s.Name == dType);
                if (dynamicDefinition.HasDeletePermissions(Session) || dynamicDefinition.HasDeleteMinePermissions(Session))
                {
                    var model = Session.GetModel(dType, id);

                    if (!BaseDB.GetDBTypeFromName(type).HasDeletePermissions(Session) && model.Creator.Id != Session.CurrentUser?.Id) { return Unauthorized(); }
                    if (model != null)
                    {
                        Data.Remove(model);
                        Data.SaveChanges();
                    }

                    return View(model);
                }
            }
            else
            {
                if (BaseDB.GetDBTypeFromName(type).HasDeletePermissions(Session) || BaseDB.GetDBTypeFromName(type).HasDeleteMinePermissions(Session))
                {
                    var model = Session.GetModel(type, id);
                    if (!BaseDB.GetDBTypeFromName(type).HasDeletePermissions(Session) && model.Creator.Id != Session.CurrentUser?.Id) { return Unauthorized(); }
                    if (model != null)
                    {
                        Data.Remove(model);
                        Data.SaveChanges();
                    }

                    return View(model);
                }
            }
            return Unauthorized();
        }

        public IActionResult Attachment(string id)
        {
            Trace.WriteLine("Requested Attachment Page:" + id);
            var model = Session.GetModel(typeof(Attachment).Name, id);
            if (model != null)
            {
                Data.Remove(model);
                Data.SaveChanges();
            }
            return View(model);
        }

        public async Task<IActionResult> Pages(string group, string name, string id)
        {
            Trace.WriteLine("Requested Controller Path Group:" + group + " Name:" + name + " Id:" + (id ?? "NULL"));
            var result = CoreUI.ControllerPaths.Find(group,name);
            if (result == null) { return NotFound("The page you are looking for could not be found."); }
            ViewBag.ControllerViewName = name;
            ViewBag.ControllerViewGroup = group;
            ViewBag.ControllerViewId = id;
            ViewBag.Title = result.Name.AddSpaces();
            if (result != null)
            {
                var auth = await result.CanView(Session);
                if(auth)
                {
                    if (result is ActionControllerPath)
                    {
                        var res = result as ActionControllerPath;
                        return await res.Action(this, Session);
                    }
                    if (result is BlazorControllerPath)
                    {
                        if(group.ToLower() == "user" && name.ToLower() == "messaging")
                        {
                            ViewBag.Messaging = true;
                        }
                        var res = result as BlazorControllerPath;
                        ViewBag.ComponentType = res.ComponentType;
                        var args = new ExpandoObject();
                        foreach(var arg in res.Args)
                        {
                            args.TryAdd(arg.Key, arg.Value);
                        }
                        args.TryAdd("ControllerViewName", name);
                        args.TryAdd("ControllerViewGroup", group);
                        args.TryAdd("ControllerViewId",id);
                        ViewBag.ComponentArgs = args;
                        return View("~/Views/DynamicData/Blazor.cshtml");
                    }
                    else if (result is RazorControllerPath)
                    {

                    }
                    else if (result is DetailsControllerPath)
                    {
                        return View("~/Views/DynamicData/Details.cshtml");
                    }
                    else if (result is InfoControllerPath)
                    {
                        return View("~/Views/DynamicData/Info.cshtml");
                    }
                    else if (result is DashboardControllerPath)
                    {
                        return View("~/Views/DynamicData/Dashboard.cshtml");
                    }
                    else if (result is ListingControllerPath)
                    {
                        return View("~/Views/DynamicData/Index.cshtml");
                    }
                }
                else
                {
                    return Unauthorized();
                }
            }
            return NotFound();
        }

        public IActionResult NotFound(string message = null)
        {
            Trace.WriteLine("Requested Page Not Found");
            ViewBag.Title = "Not Found";
            ViewBag.Message = message ?? "The content you are looking was not found.";
            CoreLogic.Events.System.Handlers.TriggerNotFound(new CoreLogic.Events.System.Handlers.NotfoundEvent());
            return View("~/Views/DynamicData/NotFound.cshtml");
        }

        public IActionResult Unauthorized(string message = null)
        {
            Trace.WriteLine("Requested Page Not Authorised");
            ViewBag.Title = "Unauthorized";
            ViewBag.Message = message ?? "You are not authorized to view this content, you may need to contact your administrator for assistance if feel this is a mistake.";
            CoreLogic.Events.User.Handlers.TriggerUnauthorised(new CoreLogic.Events.User.Handlers.UnauthorisedEvent(Session.CurrentUser));
            return View("~/Views/DynamicData/Unauthorized.cshtml");
        }
    }
}
