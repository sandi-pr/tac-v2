using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    [ApiController]
    [Route("/api/core/user/[action]")]
    public class UserController : BaseApiController
    {
        private ILogger<UserController> _logger;

        public UserController(SessionService session, ILogger<PrivateController> logger) : base(session, logger)
        {
            
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<RegisterResponse> Register(RegisterModel model)
        {
            if(Settings.Current().Security.Registration)
            {
                var user = new DBUser() {FirstName = model.FirstName, LastName = model.LastName, Email = model.Email, PhoneNumber = model.Phone, UserName = Guid.NewGuid().ToString() };
                var register = await Session.UserManager.CreateAsync(user, model.Password);
                if(register.Succeeded)
                {
                    CoreLogic.Events.User.Handlers.TriggerUserCreated(new CoreLogic.Events.User.Handlers.UserCreatedEvent(CoreLogic.Events.User.Handlers.UserCreatedEvent.Types.Registered, user));
                    return new RegisterResponse() {  Message = "Your account has been created.", Success = true};
                }
                else
                {
                    return new RegisterResponse() { Message = String.Join(Environment.NewLine,register.Errors) , Success = false };
                }
            }
            return new RegisterResponse() {   Message = "Registration is currently closed."};
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public CurrentUser Me()
        {
            return Session.CurrentUser.ToCurrentUserModel();
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object Notifications()
        {
            return Session.CurrentUser.Logic().RecentNotifications(Session, Session.CurrentUser, 100).ToList().Select(s => s.ToModel());
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object Directory()
        {
            return Data.SafeUsers.ToList().Select(s => s.ToModel());
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object MessageRooms()
        {
            var messaging = new ChatLogic(Session.CurrentUser, Session);
            return messaging.Rooms().ToList().Select(s => s.ToModel(Session.CurrentUser)).ToList();
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object MessageRoom(string id)
        {
            return true;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object Messages(string id, int sequence)
        {
            return true;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object SendMessage(string id, string message)
        {
            return true;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object TaskLists()
        {
            return true;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object TaskList(string id)
        {
            return true;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object Task(string id)
        {
            return true;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object CompleteTask(string id)
        {
            return true;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public object UnCompleteTask(string id)
        {
            return true;
        }
    }
}
