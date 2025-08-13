using MoltenCore.Constants;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MoltenCore.Attributes;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Data.DTO.Mobile.UI.Shell;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Utility;
using MoltenCore.Web.Models;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI;
using Newtonsoft.Json;
using MoltenCore.Web.UI.ViewContext;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.App;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    [ApiController]
    [Route("/api/app/[action]")]
    public class AppController : BaseApiController
    {
        private ILogger<AppController> _logger;

        public AppController(SessionService session, ILogger<AppController> _logger) : base(session, _logger)
        {
            
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
   




        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Info(string type, string id)
        {
            if (BaseDB.GetDBTypeFromName(type).HasViewPermissions(Session))
            {
                var model = Session.GetModel(type, id);
                var item = (new UIFactory()).Info(type, new Guid(id), Session);
                var data = item.GenerateSections(Session.Data);
                return new InfoPanelContext()
                {
                    Title = "Info",
                    Groups = data.Select(s => new InfoItemGroup()
                    {
                        Title = s.Name,
                        Icon = s.Icon.CssClass,
                        TextColor = s.Color,
                        Groups = s.Items.Select(x => new InfoItem()
                        {
                            Icon = x.Icon.CssClass,
                            Textcolor = "#000000",
                            Title = x.Title,
                            Value = x.Data
                        }).ToList()
                    }).ToList()
                };
            }
            return Unauthorized();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public async Task<object> Scanned(string type, string data)
        {
            if (BaseDB.GetDBTypeFromName(type).HasViewPermissions(Session))
            {
                var entityType = BaseDB.GetDBTypeFromName(type);
                var logic = entityType.GetBaseEntityLogic();
                return await logic.Scanned(Session, data);
            }
            return Unauthorized();
        }


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Actions(string type, string id)
        {
            BaseEntity model = null;
            if(id != null)
            {
                model = Session.GetModel(type, id);
            }

            var realType = BaseDB.GetDBTypeFromName(type);
            List<CoreLogic.TypeActions.EntityInstanceAction> actions = new List<CoreLogic.TypeActions.EntityInstanceAction>();
            if(model != null)
            {
                actions = realType.GetBaseEntityLogic().Actions(Session, model).ToList();
                foreach (var action in actions.ToList())
                {
                    var has = model.GetType().HasTypeActionPermission(Session, action);
                    if (!has)
                    {
                        actions.Remove(action);
                    }
                }
            }
            else
            {
                actions = CoreLogic.TypeActions.TypeLevelActions(realType).Where(w => w.ShouldShow(Session, null)).Select(s => s.Action).ToList();
                foreach (var action in actions.ToList())
                {
                    var has = realType.HasTypeActionPermission(Session, action);
                    if (!has)
                    {
                        actions.Remove(action);
                    }
                }
            }

            if (actions.Any())
            {
                return actions.Select(s => new EntityAction()
                {
                    Icon = s.Icon.CssClass,
                    Type = type,
                    Name = s.Name(Session, model),
                    Id = id
                }).ToList();
            }
            return null;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Photos(string type, string id)
        {
            if (BaseDB.GetDBTypeFromName(type).HasPhotosPermissions(Session))
            {
                var model = Session.GetModel(type, id);
                var photos = model.Logic(Session).Images().ToList().Where(w => w.Image != null && w.Image.HasFile).ToList();
                return photos.Select(s => new Data.DTO.EntityImage()
                {
                    Extension = s.Image.Extension,
                    Height = s.Image.Height,
                    Size = s.Image.Size,
                    Width = s.Image.Width,
                    Url = "https://" + Request.Host + Session.ConvertToWebPath(s.Image.FilePath),
                    ThumbUrl = "https://" + Request.Host + Session.ConvertToWebPath(s.Image.ThumbnailFilePath)
                });
            }
            return Unauthorized();
        }
        /*
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Files(string type, string id)
        {
            if (Data.GetDBTypeFromName(type).HasAttachmentsPermissions(Session))
            {
                var model = Session.GetModel(type, id);
                var photos = model.Logic(Session).Attachments().ToList().Where(w => w.File != null && w.File.HasFile).ToList();
                return photos.Select(s => new Data.DTO.EntityFile()
                {
                    Creator = s.Creator.ToModel(),
                    Name = s.Name,
                    Date = s.Created,
                    Type = s.File.Extension.ToUpper(),
                    Size = s.File.FileSizeString()
                });
            }
            return Unauthorized();
        }*/
 
        /*
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Comments(string type, string id)
        {
            if (Data.GetDBTypeFromName(type).HasCommentsPermissions(Session))
            {
                var model = Session.GetModel(type, id);
                var photos = model.Logic(Session).Comments().ToList().ToList();
                return photos.Select(s => ToCommentModel(s));
            }
            return Unauthorized();
        }
       
        private EntityComment ToCommentModel(Comment comment)
        {
            var replies = comment.Replies.Select(s => ToCommentModel(s)).ToList();
            return new EntityComment()
            {
                Comments = replies,
                Comment = comment.Message,
                Creator = comment.Creator.ToModel(),
                Date = comment.Created
            };
        }*/


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Details(string type, string id)
        {
            if (BaseDB.GetDBTypeFromName(type).HasViewPermissions(Session))
            {
                var model = Session.GetModel(type, id);
                var ret = new DetailsContext() { PageTitle = model.GetType().Meta().Name + " Details", ModelTitle = model.GetBaseEntityLogic().Name(model) };
                var realType = BaseDB.GetDBTypeFromName(type);
                var typeMeta = realType.Meta();

                var actions = realType.GetBaseEntityLogic().Actions(Session, model);
                if (actions.Any())
                {
                    ret.Actions = actions.Select(s => new EntityAction()
                    {
                        Icon = s.Icon.CssClass,
                        Type = type,
                        Name = s.Name(Session,model),
                        Id = id
                    }).ToList();
                }

                if (typeMeta.ShowInfoPanel)
                {
                    ret.Tabs.Add(new DetailsContextTab("Info", WebIcon.Duotone.InfoSquare, DetailsContextTab.TabTypes.Info));
                }
                if (typeMeta.CanBeEdited && realType.HasEditPermissions(Session))
                {
                    ret.Tabs.Add(new DetailsContextTab("Edit", WebIcon.Duotone.Edit, DetailsContextTab.TabTypes.Edit));
                }

                foreach(var customTab in CoreUI.DetailsViews.GetEntry(realType).Tabs)
                {
                    if(customTab.ShouldShow(Session))
                    {
                        try
                        {
                            var tab = customTab.Tab.Tab(new UI.ViewContext.DetailsViewInitializationContext(Session,model, null, null, null, id));
                            if (tab is InfoViewViewTabPanel)
                            {
                              //  var info = tab as InfoViewViewTabPanel;
                              //  info.Context.
                              //  ret.Tabs.Add(new DetailsContextTab(customTab.Tab.Name, customTab.Tab.Icon, DetailsContextTab.TabTypes.Info))
                            }
                            if (tab is DetailsViewTabListPanel)
                            {
                                var list = tab as DetailsViewTabListPanel;
                            }
                            if (tab is DetailsViewTabMapPanel)
                            {
                                var map = tab as DetailsViewTabMapPanel;
                            }
                            if (tab is BaseEntityDetailsViewTabFormPanel)
                            {
                                var form = tab as BaseEntityDetailsViewTabFormPanel;
                                if(form.Type != null && form.Id != default(Guid))
                                {
                                    ret.Tabs.Add(new DetailsContextTab(customTab.Tab.Name, customTab.Tab.Icon, DetailsContextTab.TabTypes.Form, form.Type, form.Id.ToString()));
                                }
                            }
                        }
                        catch { }
                    }
                }

                var maptypes = new List<PropertyInfo>();
                var logic = model.Logic(Session);
                foreach (var nav in logic.GetNavigationLists())
                {
                    var meta = nav.Meta();
                    if (meta.NavTab)
                    {
                        var navType = nav.PropertyType.GenericTypeArguments[0];
                        if(true)
                        {
                            if (navType.HasListPermissions(Session) || navType.HasListPermissions(Session))
                            {
                                if (navType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines)).Any())
                                {
                                    maptypes.Add(nav);
                                }
                                var navTableForm = meta.NavTableFields ?? navType.Meta().TableForm();
                                ret.Tabs.Add(new DetailsContextTab(meta.DisplayName, WebIcon.FromString(navType.Meta().Icon), DetailsContextTab.TabTypes.Listing, navType.Name) { Badge = Session.Data.Entry(model).Collection(nav.Name).Query().Cast<BaseEntity>().Count().ToString() });
                            }
                        }
                    }
                }

                var mapProps = realType.GetProperties().Where(w => w.PropertyType == typeof(GeoLocation) || w.PropertyType == typeof(GeoLines));

                if (maptypes.Any() || mapProps.Any())
                {
                    ret.Tabs.Insert(1, new DetailsContextTab("Map", WebIcon.Duotone.Map,  DetailsContextTab.TabTypes.Map));

                }

                var logicRegistrations = CoreLogic.TypeActions.GetEntry(realType);
                var uiRegistrations = CoreUI.DetailsViews.GetEntry(realType);
                foreach (var entry in uiRegistrations.Tabs)
                {
                    if (entry.ShouldShow(Session))
                    {
                        //ret.Tabs.Add(entry.Tab);
                    }
                }


                if (typeMeta.Comments && realType.HasCommentsPermissions(Session))
                {
                   // ret.Tabs.Add(new DetailsContextTab("Comments", WebIcon.Duotone.AlternateComment, DetailsContextTab.TabTypes.Comments) { Badge = model.Logic(Session).CommentsCount().ToString() });
                }


                if (typeMeta.Photos && realType.HasPhotosPermissions(Session))
                {
                    ret.Tabs.Add(new DetailsContextTab("Photos", WebIcon.Duotone.Image, DetailsContextTab.TabTypes.Photos) { Badge = model.Logic(Session).ImagesCount().ToString() });
                }

                if (typeMeta.Attachments && realType.HasAttachmentsPermissions(Session))
                {
                    //ret.Tabs.Add(new DetailsContextTab("Files", WebIcon.Duotone.Folders,  DetailsContextTab.TabTypes.Files) { Badge = model.Logic(Session).AttachmentsCount().ToString() });
                }

                if (typeMeta.AuditTrail && realType.HasAuditPermissions(Session))
                {
                   // ret.Tabs.Add(new DetailsContextTab("History", WebIcon.Duotone.History,  DetailsContextTab.TabTypes.Audit));
                }
                return ret;
            }
            return Unauthorized();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public object FormFieldChanged(FormFieldChangedRequest request)
        {
            BaseEntity model = null;

            if (request.Id != null && request.Id != "")
            {
                model = Activator.CreateInstance(BaseDB.GetDBTypeFromName(request.Type)) as BaseEntity;
            }
            else
            {
                model = Session.GetModel(request.Type, request.Id, true);
            }
            var formLogic = new FormLogic(model,Session,String.Join(",",request.Fields.Select(s => s.Name)));
            formLogic.LoadValuesFromMobileFormFieldCollection(request.Fields);
            formLogic.ProcessFormUpdate(request);

            var updatedForm = formLogic.GenerateMobileForm("", request.Id, null, Request.Host.ToString(), null, null);
            var oldFields = request.Fields;
            var changed = new List<MobileFormField>();
            foreach(var updatedField in updatedForm.AllFields())
            {
                var oldField = oldFields.FirstOrDefault(f => f.Name == updatedField.Name);
                if(oldField != null)
                {
                    if(oldField.Value.Value != updatedField.Value.Value)
                    {
                        changed.Add(updatedField);
                    }
                }
            }

            return new FormFieldChangedResponse()
            {
                Hidden = updatedForm.Hidden,
                ReadOnly = updatedForm.ReadOnly,
                Updates = changed
            };
        }


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Form(string type,string id = null, string parentType = null, string parentId = null)
        {
            if (BaseDB.GetDBTypeFromName(type).HasEditPermissions(Session))
            {
                var realType = BaseDB.GetDBTypeFromName(type);
                PropertyInfo parentProperty = null;
                var meta = realType.Meta();
                BaseEntity instance = null;
                var form = "";
                var title = "New " + meta.Name;
                if (id == null) 
                { 
                    form = meta.CreateForm();
                    instance = Activator.CreateInstance(realType) as BaseEntity;
                    if(parentType != null)
                    {
                        var pType = BaseDB.GetDBTypeFromName(parentType);
                        var parent = Session.GetModel(parentType, parentId);
                        var prop = realType.GetProperties().Where(w => w.PropertyType == pType).FirstOrDefault();
                        if(prop != null)
                        {
                            prop.SetValue(instance, parent);
                            parentProperty = prop;
                        }
                    }
                } 
                else 
                { 
                    instance = Session.GetModel(type, id, true);
                    form = meta.DetailsForm();
                    title = "Edit " + meta.Name;
                }

                var slogic = instance.GetBaseEntityLogic();
                var formLogic = new FormLogic(instance, Session, form);
                return formLogic.GenerateMobileForm(title, id, parentProperty, Request.Host.ToString(), parentType, parentId);                
            }
            return Unauthorized();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public object SaveForm(MobileFormContext form)
        {
            if (BaseDB.GetDBTypeFromName(form.Type).HasEditPermissions(Session))
            {
                var realType = BaseDB.GetDBTypeFromName(form.Type);
                BaseEntity model = null;

                if(form.Id != null)
                {
                    model = Session.GetModel(form.Type, form.Id);
                }
                else
                {
                    model = Activator.CreateInstance(realType) as BaseEntity;
                    Session.Data.Add(model);
                    if(form.ParentProperty != null)
                    {
                        var prop = realType.GetProperty(form.ParentProperty);
                        var parent = Session.GetModel(form.ParentType, form.ParentId);
                        prop.SetValue(model, parent);
                    }
                    if (realType == typeof(ImageAttachment))
                    {
                        (model as ImageAttachment).ModelId = new Guid(form.ParentId);
                        (model as ImageAttachment).ModelType = form.ParentType;
                    }
                    if (realType == typeof(Comment))
                    {
                        (model as Comment).ModelId = new Guid(form.ParentId);
                        (model as Comment).ModelType = form.ParentType;
                    }
                    if (realType == typeof(Attachment))
                    {
                        (model as Attachment).ModelId = new Guid(form.ParentId);
                        (model as Attachment).ModelType = form.ParentType;
                    }
                }
                var fields = form.AllFields();
                var allowed = realType.GetProperties().Where(w => w.CanWrite).Where(w => !w.GetCustomAttributes().Where(w => w.GetType().Name.Contains("NotMapped")).Any()).Where(w => w.Meta().ShowOnInfo || w.Meta().ShowOnTable || w.Meta().ShowOnEdit || w.Meta().ShowOnCreate).ToList();
                var formLogic = new FormLogic(model, Session, String.Join(",",fields.Select(s => s.Name)));
                formLogic.LoadValuesFromMobileFormFieldCollection(fields);
                Session.SaveChanges();
                var ret = Form(form.Type, model.Id.ToString());
                if(ret as MobileFormContext != null)
                {
                    (ret as MobileFormContext).Success = true;
                    return ret;
                }
            }
            return Unauthorized();
        }



        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Dashboard(string type)
        {
            if (BaseDB.GetDBTypeFromName(type).HasDashboardPermissions(Session))
            {
                return true;
            }
            return Unauthorized();
        }


        [HttpGet]
        public MobileTheme Theme()
        {
            var theme = JsonConvert.SerializeObject( CoreData.Themes.CurrentTheme());
            var ret = new MobileTheme();
            JsonConvert.PopulateObject(theme, ret);
            return ret;
        }
    }
}
