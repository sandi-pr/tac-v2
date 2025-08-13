using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Web.Models;

namespace MoltenCore.Web.Controllers
{
    [Authorize]
    public class UserController : BaseController
    {
        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger, SessionService session) : base(session)
        {
            _logger = logger;
        }
        public async Task<IActionResult> Theme(string id)
        {
            return View("~/Views/User/Theme.cshtml",id);
        }
        public async Task<IActionResult> Logout()
        {
            var id = Session.CurrentUser.Id;
            var user = Data.SafeUsers.SingleOrDefault(s => s.Id == id);
            Session.AddAuditLog(user, user.Tenant.Id, Constants.AuditLogTypes.Logout, null, Guid.NewGuid());
            await Session.SignInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return Redirect("/user/lockscreen/" + id.ToString());
        }

        [AllowAnonymous]
        public IActionResult Lockscreen(string id)
        {
            if (id == null) { return Redirect("identity/account/login"); }
            var user = Data.Users.IgnoreQueryFilters().Include(s => s.Tenant).SingleOrDefault(s => s.Id == id);
            return View(user);
        }

        public IActionResult Profile(string id)
        {
            var userId = id ?? Session.CurrentUser.Id;
            ViewBag.UserId = userId;
            var user = Data.SafeUsers.Single(s => s.Id == userId);
            ViewData["Title"] = user.DisplayName;
            return View();
        }

        public IActionResult Notification(string id)
        {
            var Id = new Guid(id);
            var not = Data.Set < Notification>().Single(s => s.Id == Id);
            not.Clicked = true;
            not.Seen = true;
            Session.SaveChanges();
            return Redirect("/");
        }
    }
}
