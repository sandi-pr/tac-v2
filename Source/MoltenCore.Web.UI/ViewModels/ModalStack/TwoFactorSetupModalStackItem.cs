using Microsoft.AspNetCore.Identity;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class TwoFactorSetupModalStackItem : ModalStackItem
    {
        ISessionService Session;
        Components.BaseUIUtility Utility;
        public TwoFactorSetupModalStackItem(ISessionService session, Components.BaseUIUtility utility) : base(null)
        {
            _urlEncoder = UrlEncoder.Default;
            Utility = utility;
            Session = session;
            Size = Constants.Enums.SizeType.Default;
            ShowConfirmButton = false;
            CancelText = "Done";

            if(session.CurrentUser.HasConfirmedAuthenticator)
            {
                Mode = Modes.Details;
            }
            else
            {
                Mode = Modes.Setup;
            }
        }

        public async Task Init()
        {
            await LoadSharedKeyAndQrCodeUriAsync(Session.CurrentUser);
            
        }

        public async Task Test()
        {
            var d = await Utility.InputDialogue("Test Authenticator", "Enter your code here.","Code");
            if(d.Confirmed)
            {
                var x = await _signinManager.TwoFactorAuthenticatorSignInAsync(d.Inputs[0].Value.ToString(), false, false);
            }
        }

        public string QRCode()
        {
            if (AuthenticatorUri == null) { return ""; }
            return QRCodes.GenerateQRCodeBase64DataUrl(AuthenticatorUri);
        }

        public UserManager<DBUser> _userManager
        {
            get { return Session.UserManager; }
        }
        public SignInManager<DBUser> _signinManager
        {
            get { return Session.SignInManager; }
        }

        public Modes Mode { get; set; }
        public enum Modes
        {
            Details,
            Setup,
            Reset,
            Test
        }
        string SharedKey { get; set; }
        public string AuthenticatorUri { get; set; }
        private const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";
        private readonly UrlEncoder _urlEncoder;
        private string FormatKey(string unformattedKey)
        {
            var result = new StringBuilder();
            int currentPosition = 0;
            while (currentPosition + 4 < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition, 4)).Append(" ");
                currentPosition += 4;
            }
            if (currentPosition < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition));
            }

            return result.ToString().ToLowerInvariant();
        }

        public async Task Reset()
        {
            Mode = Modes.Reset;
        }

        public async Task<bool> TestCode(string code)
        {
            var ret = await _userManager.VerifyTwoFactorTokenAsync(Session.CurrentUser, _userManager.Options.Tokens.AuthenticatorTokenProvider, code);
            return ret;
        }

        public async Task Remove()
        {
            await _userManager.ResetAuthenticatorKeyAsync(Session.CurrentUser);
            await LoadSharedKeyAndQrCodeUriAsync(Session.CurrentUser);
            Session.CurrentUser.HasConfirmedAuthenticator = false;
            await _userManager.SetTwoFactorEnabledAsync(Session.CurrentUser, false);
            Session.SaveChanges();
            Mode = Modes.Setup;
        }

        public async Task<bool> ConfirmCode(string code)
        {
            var ret = await _userManager.VerifyTwoFactorTokenAsync(Session.CurrentUser, _userManager.Options.Tokens.AuthenticatorTokenProvider, code);
            if (ret) { 
                Session.CurrentUser.HasConfirmedAuthenticator = true; 
                Session.SaveChanges();
                await _userManager.SetTwoFactorEnabledAsync(Session.CurrentUser, true);
                Mode = Modes.Details;
            }
            return ret;
        }


        private async Task LoadSharedKeyAndQrCodeUriAsync(DBUser user)
        {
            // Load the authenticator key & QR code URI to display on the form
            var unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(unformattedKey))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            SharedKey = FormatKey(unformattedKey);

            var email = await _userManager.GetEmailAsync(user);
            AuthenticatorUri = GenerateQrCodeUri(email, unformattedKey);
        }
        private string GenerateQrCodeUri(string email, string unformattedKey)
        {
            return string.Format(
                AuthenticatorUriFormat,
                _urlEncoder.Encode("MoltenCore.Web"),
                _urlEncoder.Encode(email),
                unformattedKey);
        }
        public override string Title
        {
            get
            {
                return "Authenticator";
                switch (Mode)
                {
                    case Modes.Details:
                        return "Authenticator: Details";
                    case Modes.Setup:
                        return "Authenticator: Setup";
                    case Modes.Reset:
                        return "Authenticator: Disable";
                    case Modes.Test:
                        return "Authenticator: Test";
                }
                return "Authenticator Settings";
            }
        }

        public override async Task<object> AwaitResult()
        {
            await Modal.ShowForResult();
            return null;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Result = null, Success = true };
        }
    }
}
