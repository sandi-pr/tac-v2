using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;

namespace MoltenCore.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResendEmailConfirmationModel : PageModel
    {
        private readonly UserManager<DBUser> _userManager;
        MoltenCore.Logic.ISessionService Session;
        public ResendEmailConfirmationModel(UserManager<DBUser> userManager, MoltenCore.Logic.ISessionService session)
        {
            _userManager = userManager;
            Session = session;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = Session.Data.Users.IgnoreQueryFilters().Include(s => s.Tenant).FirstOrDefault(s => s.Email == Input.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Verification email sent. Please check your email.");
                return Page();
            }
            Session.Data.TenantId = user.Tenant.Id;
            var userId = await _userManager.GetUserIdAsync(user);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new { userId = userId, code = code },
                protocol: Request.Scheme);
           await  user.Logic().Email.ConfirmEmail(Session, user, HtmlEncoder.Default.Encode(callbackUrl));

            return Redirect("/identity/account/ResendEmailConfirmationSuccess");
        }
    }
}
