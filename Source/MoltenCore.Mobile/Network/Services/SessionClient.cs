using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Mobile.Analytics;
using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static MoltenCore.Data.DTO.Mobile.MobileAction;

namespace MoltenCore.Mobile.Network.Services
{
    public class SessionClient : ServiceClientBase
    {
        public SessionClient(string baseurl = null) : base(baseurl)
        {

        }

        public void Log(string log)
        {
            Task.Run(async delegate
            {
                var result = await base.Post<bool>("/api/core/session/Log", new AppEvent(MobileSession.Current.DeviceId), null);
                if (result.Success)
                {
                    return true;
                }
                return false;
            });
        }

        public async Task<bool> ActionCallback(CallbackWrapper response)
        {
            var result = await base.Post<bool>("/api/core/session/actioncallback", response, null);
            return result.Data;
        }

        public async Task<bool> KeepAlive()
        {
            var result = await base.Post<bool>("/api/core/session/keepalive/" + MobileSession.Current.DeviceId, null, null);
            return result.Data;
        }
    }
}
