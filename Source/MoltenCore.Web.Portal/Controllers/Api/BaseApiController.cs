using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using Newtonsoft.Json;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Diagnostics;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    public class BaseApiController : ControllerBase, IMoltenCoreController
    {
        public SessionService Session { get; set; }
        public BaseDB Data => Session?.Data;

        private MobileDeviceInfo _mobile; 
        public MobileDeviceInfo DeviceInfo
        {
            get
            {
                if (_mobile != null) { return _mobile; }
                if (Request.Headers.ContainsKey("DeviceId"))
                {
                    PopulateDeviceState();
                }
                return _mobile;
            }
        }
        private MobileAppInfo _app;
        public MobileAppInfo DeviceAppInfo
        {
            get
            {
                if (_app != null) { return _app; }
                if (Request.Headers.ContainsKey("DeviceId"))
                {
                    PopulateDeviceState();
                }
                return _app;
            }
        }
        private MobileStateInfo _state;
        public MobileStateInfo DeviceStateInfo
        {
            get
            {
                if (_state != null) { return _state; }
                if (Request.Headers.ContainsKey("DeviceId"))
                {
                    PopulateDeviceState();
                }
                return _state;
            }
        }

        MobileApp _currentApp;
        public MobileApp CurrentApp
        {
            get
            {
                if (_currentApp != null) { return _currentApp; }
                if(DeviceAppInfo != null)
                {
                    _currentApp = Data.Set < MobileApp>().SingleOrDefault(s => s.XamarinApp == DeviceAppInfo.XamarinApp);
                }
                return _currentApp;
            }
        }

        public void PopulateDeviceState()
        {
            if (Request.Headers.ContainsKey("DeviceId"))
            {
                Trace.WriteLine("API PopulateDeviceState");
                var deviceDataRaw = Request.Headers["DeviceId"];
                var dataItems = JsonConvert.DeserializeObject<List<string>>(deviceDataRaw);
                _mobile = MobileDeviceInfo.Decode(dataItems[1]);
                _app = MobileAppInfo.Decode(dataItems[0]);
                _state = MobileStateInfo.Decode(dataItems[2]);
            }
            else
            {
                Trace.WriteLine("API PopulateDeviceState : No Device Id");
            }
        }

        ILogger<BaseApiController> _logger;
        public BaseApiController(SessionService session, ILogger<BaseApiController> logger)
        {
            _logger = logger;
            Session = session;

        }

        DateTime? StartedRequest { get; set; }
        DateTime? EndedRequest { get; set; }
        public virtual void OnActionExecuting()
        {
            CoreInit.Init(Session).Wait();
            StartedRequest = DateTime.Now;
            CoreLogic.Events.System.Handlers.TriggerWebRequest(new CoreLogic.Events.System.Handlers.WebRequestEvent(Request.GetDisplayUrl(), CoreLogic.Events.System.Handlers.WebRequestEvent.Sources.Api, Session?.CurrentUser?.Id, RequestIPAddress));
            if (Session.IsAuthenticated)
            {
                Session.UpdateUserRequestTime();
            }
            if(Request.Headers.ContainsKey("DeviceId"))
            {
                Session.DeviceRequest(Request.Headers["DeviceId"]);
            }
            Response.Headers.Add("ip", RequestIPAddress);
        }

        public string RequestIPAddress
        {
            get
            {
                return Request.HttpContext.Connection.RemoteIpAddress?.ToString();
            }
        }

        public virtual void OnActionExecuted()
        {
            EndedRequest = DateTime.Now;
            var duration = EndedRequest - StartedRequest;
            _logger.LogInformation("API Request: " + Request.GetDisplayUrl() + " Took: " + duration);
        }
    }
}
