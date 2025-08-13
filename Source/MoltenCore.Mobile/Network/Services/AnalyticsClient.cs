using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Mobile.Analytics;
using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Mobile.Network.Services
{
    public class AnalyticsClient : ServiceClientBase
    {
        public AnalyticsClient(string baseurl = null) : base(baseurl)
        {

        }

        public void AppLaunched()
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/AppLaunched", new AppEvent(MobileSession.Current.DeviceId), null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        public void AppSleep()
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/AppSleep", new AppEvent(MobileSession.Current.DeviceId), null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        public void AppWakeUp()
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/AppWakeUp", new AppEvent(MobileSession.Current.DeviceId), null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        public void PageTouch(PageEvent login)
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/PageTouch", login, null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        public void PageAppeared(PageEvent login)
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/PageAppeared", login, null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        public void PageDisappeared(PageEvent login)
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/PageDisappeared", login, null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        internal void CompletedPageSession()
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/CompletedPageSession", null, null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        internal void CompletedAppSession()
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/analytics/CompletedAppSession", null, null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }
    }
}
