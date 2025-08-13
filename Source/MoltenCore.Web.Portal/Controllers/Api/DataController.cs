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
using System.Dynamic;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    [ApiController]
    [Route("/api/data/[action]")]
    public class DataController : BaseApiController
    {
        private ILogger<CoreController> _logger;

        public DataController(SessionService session, ILogger<AnalyticsController> _logger) : base(session, _logger)
        {
            
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public object Get(string type, string id = null, int pageSize = 100, int page = 0, bool hideNulls = false, string properties = "*", bool hideMetaData = false, string search = null, string searchProperty = null)
        {
            try
            {
                if (BaseDB.GetDBTypeFromName(type).HasViewPermissions(Session))
                {
                    var realType = BaseDB.GetDBTypeFromName(type);
                    if (id != null)
                    {
                        var model = Session.GetModel(realType.Name, new Guid(id), true);
                        return model.Logic(Session).JsonModel(false, hideNulls, properties, hideMetaData);
                    }
                    else
                    {
                        return Session.SearchModels(realType.Name, search, searchProperty, true).Skip(pageSize * page).Take(pageSize).ToList().Select(s => s.Logic(Session).JsonModel(false, hideNulls, properties, hideMetaData));
                    }
                }
                return StatusCode(401, new { Error = "You do not have permission to use this endpoint." });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { Error = e.Message });
            }            
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public object Save(string type, [FromBody]ExpandoObject data, string id = null)
        {
            try
            {
                if (BaseDB.GetDBTypeFromName(type).HasEditPermissions(Session))
                {
                    var realType = BaseDB.GetDBTypeFromName(type);
                    BaseEntity model = null;
                    if (id == null)
                    {
                        model = Activator.CreateInstance(realType) as BaseEntity;
                        model.Tenant = Session.CurrentTenant;
                        Session.Data.Add(model);
                    }
                    else
                    {
                        model = Session.GetModel(type, new Guid(id), true);
                    }

                    model.Logic(Session).UpdateModel(data);
                    Session.SaveChanges();
                    return new { Id = model.Id, Success = true };
                }
                return StatusCode(401, new { Error = "You do not have permission to use this endpoint." });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { Error = e.Message + e.StackTrace });
            }
        }

        public class PhotoUpload
        {
            public byte[] Data { get; set; }
            public string Name { get; set; }
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public async Task<object> AddPhoto(string type, string id, PhotoUpload image)
        {
            
            try
            {
                if (BaseDB.GetDBTypeFromName(type).HasPhotosPermissions(Session))
                {
                    var realType = BaseDB.GetDBTypeFromName(type);
                    BaseEntity model = Session.GetModel(type, new Guid(id), true);
                    var logic = model.Logic(Session);
                    var photo = await logic.AddPhoto(image.Data, image.Name);
                    Session.SaveChanges();
                    return new { Id = photo.Id, Success = true };
                }
                return StatusCode(401, new { Error = "You do not have permission to use this endpoint." });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { Error = e.Message + e.StackTrace });
            }
        }
    }
}
