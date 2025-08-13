using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Security;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Logic;

namespace MoltenCore.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginWith2faModel : PageModel
    {
        private readonly SignInManager<DBUser> _signInManager;
        private readonly ILogger<LoginWith2faModel> _logger;
        ISessionService Session;
        public LoginWith2faModel(SignInManager<DBUser> signInManager, ILogger<LoginWith2faModel> logger, ISessionService session)
        {
            _signInManager = signInManager;
            _logger = logger;
            Session = session;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }

        public Modes Mode { get; set; }
        public bool BadAuthenticatorCode { get; private set; }

        public enum Modes
        {
            EnterCode,
            BadCode
        }
        public class InputModel
        {
            [Required]
            [DataType(DataType.Text)]
            [Display(Name = "2FA code")]
            public string TwoFactorCode { get; set; }

            [Display(Name = "Remember this machine")]
            public bool RememberMachine { get; set; }

            public string Code { get; set; }
            public string Message { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(bool rememberMe, string returnUrl = null)
        {
            // Ensure the user has gone through the username & password screen first
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            Input = new InputModel();
            if (!user.HasConfirmedAuthenticator)
            {
                var code = new TwoFactorCode();
                await user.Logic().Email.TwoFactorCode(Session,user,code.Code);
                Input.Code = code.Encode(Settings.Current().Security.EncryptionKey);
            }
            if (user == null)
            {
                throw new InvalidOperationException($"Unable to load two-factor authentication user.");
            }
            Mode = Modes.EnterCode;
            ReturnUrl = returnUrl;
            RememberMe = rememberMe;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(bool rememberMe, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            returnUrl = returnUrl ?? Url.Content("~/");
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                throw new InvalidOperationException($"Unable to load two-factor authentication user.");
            }

            if (!user.HasConfirmedAuthenticator)
            {
                var code = TwoFactorCode.Decode(Settings.Current().Security.EncryptionKey, Input.Code);
                if (Input.TwoFactorCode == code.Code && code.Expires > DateTime.Now)
                {
                    if (await _signInManager.CanSignInAsync(user))
                    {
                        await _signInManager.SignInAsync(user, true);
                        _logger.LogInformation("User with ID '{UserId}' logged in with 2fa.", user.Id);
                        return LocalRedirect(returnUrl);
                    }
                    else
                    {
                        _logger.LogWarning("User with ID '{UserId}' account locked out.", user.Id);
                        return RedirectToPage("./Lockout");
                    }
                }
                else
                {
                    _logger.LogWarning("Invalid code entered for user with ID '{UserId}'.", user.Id);
                    var msg = "Invalid code.";
                    ModelState.AddModelError(string.Empty, msg);
                    Mode = Modes.BadCode;
                    return Page();
                }
            }
            else
            {
                var login = await _signInManager.TwoFactorAuthenticatorSignInAsync(Input.TwoFactorCode,false,true);
                if(login.Succeeded)
                {
                    if (await _signInManager.CanSignInAsync(user))
                    {
                        await _signInManager.SignInAsync(user, true);
                        _logger.LogInformation("User with ID '{UserId}' logged in with 2fa.", user.Id);
                        return LocalRedirect(returnUrl);
                    }
                    else
                    {
                        _logger.LogWarning("User with ID '{UserId}' account locked out.", user.Id);
                        return RedirectToPage("./Lockout");
                    }
                }
                else
                {
                    _logger.LogWarning("Invalid code entered for user with ID '{UserId}'.", user.Id);
                    var msg = "Invalid code.";
                    BadAuthenticatorCode = true;
                    ModelState.AddModelError(string.Empty, msg);
                    Mode = Modes.BadCode;
                    return Page();
                }
            }
        }
    }
}
