using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MoltenCore.Data.DTO.Mobile.Analytics;
using MoltenCore.Logic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.Portal.Hubs
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class AnalyticsHub : BaseHub
    {
        public AnalyticsHub(ISessionService session) : base(session) { }

        public bool AppLaunched(AppEvent ev)
        {
            return true;
        }

        public bool AppSleep(AppEvent ev)
        {
            return true;
        }

        public bool AppWakeUp(AppEvent ev)
        {
            return true;
        }

        public bool PageAppeared(PageEvent ev)
        {
            return true;
        }

        public bool PageDisappeared(PageEvent ev)
        {
            return true;
        }

        public bool PageTouch(PageEvent ev)
        {
            return true;
        }
    }
}
