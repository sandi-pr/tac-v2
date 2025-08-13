using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO.Mobile.Analytics;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using static MoltenCore.Data.DTO.Mobile.MobileAction;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    [ApiController]
    [Route("/api/core/session/[action]")]
    public class SessionController : BaseApiController
    {
        private ILogger<SessionController> _logger;

        public SessionController(SessionService session, ILogger<AnalyticsController> _logger) : base(session, _logger)
        {
            
        }

        [HttpPost]
        public bool KeepAlive(string id)
        {
            var device = Session.Data.Set<MobileDevice>().IgnoreQueryFilters().FirstOrDefault(f => f.DeviceId == id);
            if (device != null)
            {
                device.LastRequest = DateTime.Now;
            }
            return true;
        }

        [HttpPost]
        public bool Log(AppEvent ev)
        {
            Trace.WriteLine("Remote User Log: " + ev.ToString());
            return true;
        }

    }
}
