using System;
using System.Collections.Generic;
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
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using MoltenCore.Web.Portal.Hubs;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    [ApiController]
    [Route("/api/token/[action]")]
    public class TokenController : BaseApiController
    {
        private ILogger<TokenController> _logger;

        public TokenController(SessionService session, ILogger<AnalyticsController> _logger) : base(session, _logger)
        {
            
        }

        [HttpPost]
        public async Task<IActionResult> Create(LoginModel model)
        {
            var users = Session.Data.Users.Where(s => s.Email == model.Username);
            if (users.Any())
            {
                DBUser user = null;
                if(model.Tenant != null)
                {
                    user = users.FirstOrDefault(f => f.Tenant.Id == new Guid(model.Tenant));
                }
                else
                {
                    user = users.FirstOrDefault();
                }
                if (user == null) { return Unauthorized(); }
                if (user != null && await Session.UserManager.CheckPasswordAsync(user, model.Password))
                {
                    var userRoles = await Session.UserManager.GetRolesAsync(user);

                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };

                    foreach (var userRole in userRoles)
                    {
                        authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                    }

                    var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Settings.Current().Security.JWTSecret));

                    var token = new JwtSecurityToken(
                        issuer: Settings.Current().Security.JWTValidIssuer,
                        audience: Settings.Current().Security.JWTValidAudience,
                        expires: DateTime.Now.AddHours(Settings.Current().Security.JWTExpiresInHours),
                        claims: authClaims,
                        signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                        );
                    try
                    {
                        await user.Logic().Email.NewLogin(Session, user, Request.HttpContext.Connection.RemoteIpAddress.ToString(), "a Mobile App");
                        CoreLogic.Events.User.Handlers.TriggerLoginSuccess(new CoreLogic.Events.User.Handlers.LoginSuccessEvent(user));
                    }
                    catch { }

                    BaseDB.AddAuditLog(user, Constants.AuditLogTypes.Login, null, Guid.NewGuid());

                    return Ok(new TokenResponse
                    {
                        Token = new JwtSecurityTokenHandler().WriteToken(token),
                        Expires = token.ValidTo
                    });
                }
            }

            return Unauthorized();
        }

        [HttpPost]
        public async Task<IActionResult> CanLogin(CanLoginModel model)
        {
            var users = Session.Data.Users.Include(s => s.Tenant).Where(s => s.Email == model.Username);
            if (users.Any())
            {
                return Ok(new CanLoginResponse()
                {
                    Success = true,
                    Tenants = users.Select(s => new CanLoginResponse.Tenant()
                    {
                        Id = s.Tenant.Id.ToString(),
                        Name = s.Tenant.Name
                    }).ToList()
                });
            }
            return Unauthorized();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public bool Validate()
        {
            return true;
        }

        [HttpGet]
        public async Task<object> Test()
        {
            var con = HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).First();
            var ret = await SessionHub.Hub.Alert(con.Value.DeviceId, new MoltenCore.Data.DTO.Interactions.AlertModel() { Text = "Hello", Title = "Yo", Button = "DEEP" });
            return ret;
        }

        [HttpGet]
        public async Task<object> Test2()
        {
            var con = HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).First();
            var ret = await SessionHub.Hub.Dialogue(con.Value.DeviceId, new MoltenCore.Data.DTO.Interactions.DialogueModel() { Text = "Hello", Title = "Yo", Ok = "DEEP", Cancel = "Nope" });
            return ret;
        }

        [HttpGet]
        public async Task<object> Test3()
        {
            var con = HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).First();
            var ret = await SessionHub.Hub.KillApp(con.Value.DeviceId, new MoltenCore.Data.DTO.Interactions.KillAppModel());
            return ret;
        }

        [HttpGet]
        public async Task<object> Test4()
        {
            var con = HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).First();
            var ret = await SessionHub.Hub.SelectionSheet(con.Value.DeviceId, new MoltenCore.Data.DTO.Interactions.SelectionSheetModel()
            {
                Title = "yup",
                Cancel = "c",
                Buttons = new List<Data.DTO.ListItem>() {
                new Data.DTO.ListItem("a","a"),
                new Data.DTO.ListItem("b","b")
            }
            });
            return ret;
        }


        [HttpGet]
        public async Task<object> Test5()
        {
            var con = HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).First();
            var ret = await SessionHub.Hub.OpenUrl(con.Value.DeviceId, new MoltenCore.Data.DTO.Interactions.OpenUrlModel() { Url = "https://www.google.com" });
            return ret;
        }
    }
}
