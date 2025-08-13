using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Mobile.Analytics;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Mobile.Network.Services
{
    public class UserClient : ServiceClientBase
    {
        public UserClient(string baseurl = null) : base(baseurl)
        {

        }

        public async Task<RegisterResponse> Register(RegisterModel register)
        {
            var result = await base.Post<RegisterResponse>("/api/core/user/register",register, null);
            if (result.Success)
            {
                return result.Data;
            }
            return null;
        }


        public async Task<CurrentUser> Me()
        {
            var result = await base.Get<CurrentUser>("/api/core/user/me", null);
            if (result.Success)
            {
                MobileSession.Current.Me = result.Data;
                MobileSession.Current.Save();
                return result.Data;
            }
            return MobileSession.Current.Me;
        }

        public async Task<List<User>> Directory()
        {
            var result = await base.Get<List<User>>("/api/core/user/Directory", null);
            if (result.Success)
            {
                return result.Data;
            }
            return null;
        }

        public async Task<List<Notification>> Notifications()
        {
            var result = await base.Get<List<Notification>>("/api/core/user/Notifications", null);
            if (result.Success)
            {
                return result.Data;
            }
            return null;
        }


    }
}
