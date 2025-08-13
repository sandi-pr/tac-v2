using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Mobile.Network.Services
{
    public class AuthenticationClient : ServiceClientBase
    {
        public AuthenticationClient(string baseurl = null) : base(baseurl)
        {

        }

        public async Task<LoginResult> Login(LoginModel login)
        {
            var result = await base.Post<TokenResponse>("/api/token/create", login, null);
            if(result.Success)
            {
                MobileSession.Current.Token = result.Data;
                MobileSession.Current.Username = login.Username;
                MobileSession.Current.Password = login.Password;
                await MobileSession.Current.Save();
                var client = new UserClient();
                await client.Me();
                return new LoginResult() { Success = true };
            }
            else
            {
                var error = result.ApiErrors();
            }
            return new LoginResult() { Error = result.Error };
        }

        public async Task<CanLoginResponse> CanLogin(CanLoginModel login)
        {
            var result = await base.Post<CanLoginResponse>("/api/token/CanLogin", login, null);
            if (result.Success)
            {
                return result.Data;
            }
            else
            {
                var error = result.ApiErrors();
            }
            return null;
        }
    }
}
