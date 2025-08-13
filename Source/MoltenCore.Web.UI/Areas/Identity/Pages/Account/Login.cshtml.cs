using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Data;
using Microsoft.EntityFrameworkCore;
using Twilio.TwiML.Messaging;
using System.Diagnostics;

namespace MoltenCore.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly UserManager<DBUser> _userManager;
        private readonly SignInManager<DBUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        ISessionService Session;

        public LoginModel(SignInManager<DBUser> signInManager,  ILogger<LoginModel> logger, UserManager<DBUser> userManager, ISessionService session)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            Session = session;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public bool MultiTenant { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }


            public string TenantId { get; set; }

        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl = returnUrl ?? Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
           // await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = new List<AuthenticationScheme>();  //  (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            ReturnUrl = returnUrl;

            MultiTenant = Settings.Current().Platform.MultiTenantMode;
        }
        public List<LoginTenant> Tenants { get; set; }
        public string TenantId { get; set; }
        public class LoginTenant
        {
            public string Name { get; set; }
            public string Id { get; set; }
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            MultiTenant = Settings.Current().Platform.MultiTenantMode;
            returnUrl = returnUrl ?? Url.Content("~/");

            if (!ModelState.IsValid)
            {
                if(Settings.Current().Platform.MultiTenantMode)
                {
                    if(Input.Email != null)
                    {
                        var matches = Session.Data.Users.IgnoreQueryFilters().Include(i => i.Tenant).Include(s => s.Tenant).Where(w => w.Email == Input.Email).ToList();
                        if (matches.Where(w => w.Tenant != null).Any())
                        {
                            Tenants = matches.OrderBy(o => o.Tenant.Ref).Select(s => new LoginTenant() { Name = s.Tenant?.Name ?? "No Tenant", Id = s.Tenant?.Id.ToString() ?? "Null" }).ToList();
                        }
                    }
                }
            }
            else
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                DBUser user = null;
                if(Settings.Current().Platform.MultiTenantMode)
                {
                    var tid = new Guid(Input.TenantId);
                    user = Session.Data.Users.IgnoreQueryFilters().Include(i => i.Tenant).FirstOrDefault(s => s.Email == Input.Email && s.Tenant.Id == tid);
                }
                else
                {
                    user = Session.Data.Users.IgnoreQueryFilters().Include(i => i.Tenant).FirstOrDefault(s => s.Email == Input.Email);
                }
                var canlogin = false;
                if(user != null)
                {
                    canlogin = await _signInManager.CanSignInAsync(user);
                }
              
                await Session.SyncClaims(user);
                var result = await _signInManager.PasswordSignInAsync(user, Input.Password, Input.RememberMe, lockoutOnFailure: Settings.Current().Security.LockoutForFailedAccess);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");

                    _logger.LogInformation("Check your access limit...");
                    var users_online = Session.Data.Users
                        .Where(s => s.LastRequest.HasValue && s.LastRequest > DateTime.Now.AddMinutes(-3));
                    if (users_online.Count() > Settings.Current().Security.MaxUsersAccess)
                    {
                        ModelState.AddModelError(string.Empty,
                            "You have reached your access limit. Please try again later.");
                        return Page();
                    }

                    user.LastLogin = DateTime.Now;
                    Session.Data.PushChanges();

                    await user.Logic().Email.NewLogin(Session, user, Request.HttpContext.Connection.RemoteIpAddress.ToString(), "a Web Browser");

                    CoreLogic.Events.User.Handlers.TriggerLoginSuccess(new CoreLogic.Events.User.Handlers.LoginSuccessEvent(user));
                    BaseDB.AddAuditLog(user, Constants.AuditLogTypes.Login, null, Guid.NewGuid());
                    return LocalRedirect(returnUrl);
                }
                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    if(canlogin)
                    {
                        await user.Logic().Email.AccountLocked(Session, user, Request.HttpContext.Connection.RemoteIpAddress.ToString());
                    }
                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    BaseDB.AddAuditLog(user, Constants.AuditLogTypes.FailedLogin, null, Guid.NewGuid());
                    CoreLogic.Events.User.Handlers.TriggerLoginFailed(new CoreLogic.Events.User.Handlers.LoginFailedEvent(Input.Email, Request.HttpContext.Connection.RemoteIpAddress.ToString()));
                    ModelState.AddModelError(string.Empty, "Login failed.");
                    return Page();
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
