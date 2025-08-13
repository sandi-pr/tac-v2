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
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Mobile.Analytics;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Web.Models;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    [ApiController]
    [Route("/api/core/analytics/[action]")]
    public class AnalyticsController : BaseApiController
    {
        public AnalyticsController(SessionService session, ILogger<AnalyticsController> _logger) : base(session, _logger)
        {
            
        }
        [HttpPost]
        public bool AppLaunched(AppEvent ev)
        {
            var device = Session.Data.Set < MobileDevice>().IgnoreQueryFilters().FirstOrDefault(f => f.DeviceId == ev.DeviceId);
            if (device != null)
            {
                Trace.WriteLine("App Launched: " + ev.ToString());
                device.LastRequest = DateTime.Now;
                device.AppState = "Foreground";
                device.Launched = DateTime.Now;
                Session.SaveChanges();
            }
            return true;
        }
        [HttpPost]
        public bool AppSleep(AppEvent ev)
        {
            var device = Session.Data.Set < MobileDevice>().IgnoreQueryFilters().FirstOrDefault(f => f.DeviceId == ev.DeviceId);
            if (device != null)
            {
                Trace.WriteLine("App Sleep: " + ev.ToString());
                device.LastRequest = DateTime.Now;
                device.AppState = "Background";
                Session.SaveChanges();
            }
            return true;
        }
        [HttpPost]
        public bool AppWakeUp(AppEvent ev)
        {
            var device = Session.Data.Set < MobileDevice>().IgnoreQueryFilters().FirstOrDefault(f => f.DeviceId == ev.DeviceId);
            if (device != null)
            {
                Trace.WriteLine("App Wakeup: " + ev.ToString());
                device.LastRequest = DateTime.Now;
                device.AppState = "Foreground";
                Session.SaveChanges();
            }
            return true;
        }
        [HttpPost]
        public bool PageAppeared(PageEvent ev)
        {            
            var device = Session.Data.Set < MobileDevice>().IgnoreQueryFilters().FirstOrDefault(f => f.DeviceId == ev.DeviceId);
            if (device != null)
            {
                Trace.WriteLine("App Page Appeared: " + ev.ToString());
                device.LastRequest = DateTime.Now;
                device.CurrentPage = ev.Type;
                device.CurrentTitle = ev.Title;
                Session.SaveChanges();
            }
            return true;
        }
        [HttpPost]
        public bool PageDisappeared(PageEvent ev)
        {
            var device = Session.Data.Set < MobileDevice>().IgnoreQueryFilters().FirstOrDefault(f => f.DeviceId == ev.DeviceId);
            if (device != null)
            { 
                Trace.WriteLine("App Page Disappeared: " + ev.ToString());
                device.LastRequest = DateTime.Now;
                Session.SaveChanges();
            }
            return true;
        }

        [HttpPost]
        public bool PageTouch(PageEvent ev)
        {
            Trace.WriteLine("App Page Touched: " + ev.ToString());
            return true;
        }
    }
}
