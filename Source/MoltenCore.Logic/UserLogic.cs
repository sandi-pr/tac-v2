using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants.Enums;
using MoltenCore.Data;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Utility;
using MoltenCore.Utility.Communication;
using MoltenCore.Web.UI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public static class UserLogicExtensions
    {
        private static UserLogic Cache { get; set; }
        public static UserLogic Logic(this DBUser user)
        {
            if (Cache !=  null) { return Cache; }
            var logicTypes = BaseDB.AllTypes.Where(w => typeof(UserLogic).IsAssignableFrom(w));
            Type t = null;
            if (logicTypes.Count() == 1) 
            { 
                t = logicTypes.First(); 
            }
            else
            {
                t = logicTypes.Where(w => w != typeof(UserLogic)).Last();
            }
            Cache = Activator.CreateInstance(t) as UserLogic;
            return Cache;
        }
    }
    public class UserLogic
    {
        public UserLogic()
        {
            InternalInit();
            Init();
            Email = new EmailTemplates() { Logic = this }; 
        }

        private void InternalInit()
        {

            //Admin Actions
            //-----------------------------------------------------------------------------------------
            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Enable Account", WebIcon.Duotone.SkullCrossbones, async (ui, user) => {
                (user as DBUser).Disabled = true;
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), false, true, false, "Marks the users account as enabled.", (session, user) => {
                return (user as DBUser).Disabled;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Disable Account", WebIcon.Duotone.SkullCrossbones, async (ui, user) => {
                (user as DBUser).Disabled = false;
                ui.Session.SaveChanges();
                    return new EntityActionResult(true);
                }), false, true, false, "Marks the users account as disabled.", (session, user) => {
                return !(user as DBUser).Disabled;
            });


            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Validate Email", WebIcon.Duotone.At, async (ui, user) => {
                (user as DBUser).EmailConfirmed = true;
                ui.Session.SaveChanges();
                    return new EntityActionResult(true);
                }), false, true, false, "Marks the users email address as valid.", (session, user) => {
                return !(user as DBUser).EmailConfirmed;
            });
            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Invalidate Email", WebIcon.Duotone.At, async (ui, user) => {
                (user as DBUser).EmailConfirmed = false;
                ui.Session.SaveChanges();
                    return new EntityActionResult(true);
                }), false, true, false, "Marks the users email address as invalid.",(session, user) => {
                return (user as DBUser).EmailConfirmed;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Send Email", WebIcon.Duotone.MailBulk, async (ui, user) => {
                    var model = new InputDialogueModel("Send Email", "", "Send") { };
                    model.Inputs.Add(new InputDialogueModel.Input("Subject", InputDialogueInputType.Text));
                    model.Inputs.Add(new InputDialogueModel.Input("Message", InputDialogueInputType.MultilineText));
                    var send = await ui.InputDialogue(model);
                    if (send.Confirmed)
                    {
                        var sub = send.GetValue<string>(0);
                        var mes = send.GetValue<string>(1);
                        var sent = await (user as DBUser).Logic().SendEmail(new Guid[] { new Guid((user as DBUser).Id) }, ui.Session, (user as DBUser), CommunicationLog.Types.Custom, mes, sub);
                        if (sent)
                        {
                            ui.Toast("Email Sent!", null, null);
                        }
                        else
                        {
                            ui.Toast("Email Failed!", null, null);
                        }
                    }
                    return new EntityActionResult(true);
                }), false, true, false, "Allows the  current user to compose and send an email to the user.", (session, user) => {
                return (user as DBUser).EmailConfirmed;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Send SMS", WebIcon.Duotone.SMS, async (ui, user) => {
                    var model = new InputDialogueModel("Send SMS", "", "Send") { };
                    model.Inputs.Add(new InputDialogueModel.Input("Message", InputDialogueInputType.MultilineText));
                    var send = await ui.InputDialogue(model);
                    if (send.Confirmed)
                    {
                        var mes = send.GetValue<string>(0);
                        var sent = (user as DBUser).Logic().SendSMS(null, ui.Session, (user as DBUser), CommunicationLog.Types.Custom, mes);
                        if (sent)
                        {
                            ui.Toast("SMS Sent!", null, null);
                        }
                        else
                        {
                            ui.Toast("SMS Failed!", null, null);
                        }
                    }
                    return new EntityActionResult(true);
                }), false, true, false, "Allows the  current user to compose and send an SMS to the user", (session, user) => {
                return (user as DBUser).PhoneNumberConfirmed;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Impersonate", WebIcon.Duotone.UserSecret, (ui, user) => {
                return "/core/view/admin/impersonate/" + (user as DBUser).Id;
            }), false, true, false, "Allows the  current user to act as the selected user");

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Set Password", WebIcon.Duotone.key, async (ui, u) => {
                var user = u as DBUser;
                var result = await ui.InputDialogue("New Password", "Please enter a new password for  for " + user.DisplayName + ".", "Password", InputDialogueInputType.Password);
                if (result.Confirmed)
                {
                    var token = await ui.Session.UserManager.GeneratePasswordResetTokenAsync(user);
                    var changed = await ui.Session.UserManager.ResetPasswordAsync(user, token, result.GetValue<string>(0));
                    if (changed.Succeeded)
                    {
                        await ui.Alert("Success!", "The password has been set.", ColorType.Success);
                    }
                    else
                    {
                        await ui.Alert("Failed!", "Unable to set password, please ensure it meets the minimum password complexity requirements and try again.", ColorType.Danger);
                    }
                }
                return new EntityActionResult();
            }), false, true, false, "Allows the  current user to act as the selected user");

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Resend Welcome Email", WebIcon.Duotone.DoorOpen, async (ui, u) => {
                var user = u as DBUser;
                var logic = await user.Logic().Email.WelcomeEmail(ui.Session, user);
                return new EntityActionResult();
            }), false, true, false, "Resends the welcome email, containg a link to reset the users password.");

            /*
            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Notify", WebIcon.Duotone.unLock, async (ui, user) => {
                var u = (user as DBUser);
                var msgI = await ui.InputDialogue("The message", "The message to send.", "Message");
                if(msgI.Confirmed)
                {
                    var urlI = await ui.InputDialogue("The URL", "The url to send them to.", "Message");
                    if(urlI.Confirmed)
                    {
                        await u.Logic().Notify(null, ui.Session, u, msgI.Inputs.First().GetValue<string>(), urlI.Inputs.First().GetValue<string>(), u, true);
                    }
                }
               
                return new EntityActionResult(true);
            }), false, true, false, "Send a test notification to the selected user.", (session, user) => {
                return true;
            });*/


            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Disable 2FA", WebIcon.Duotone.unLock, async (ui, user) => {
                (user as DBUser).TwoFactorEnabled = false;
                ui.Session.SaveChanges();
                        return new EntityActionResult(true);
                    }), false, true, false, "Disable two-factor authentication for the selected user.", (session, user) => {
                return (user as DBUser).EmailConfirmed || (user as DBUser).PhoneNumberConfirmed;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Enable 2FA", WebIcon.Duotone.Lock, async (ui, user) => {
                (user as DBUser).TwoFactorEnabled = true;
                ui.Session.SaveChanges();
                        return new EntityActionResult(true);
                    }), false, true, false, "Enable two-factor authentication for the selected user.", (session, user) => {
                return (user as DBUser).EmailConfirmed || (user as DBUser).PhoneNumberConfirmed;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Validate Phone", WebIcon.Duotone.Phone, async (ui, user) => {
                (user as DBUser).PhoneNumberConfirmed = true;
                ui.Session.SaveChanges();
                    return new EntityActionResult(true);
                }), false, true, false, "Marks the users phone number as valid.", (session, user) => {
                return !(user as DBUser).PhoneNumberConfirmed;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Invalidate Phone", WebIcon.Duotone.Phone, async (ui, user) => {
                (user as DBUser).PhoneNumberConfirmed = false;
                ui.Session.SaveChanges();
                    return new EntityActionResult(true);
                }), false, true, false, "Marks the users phone number as invalid.", (session, user) => {
                return (user as DBUser).PhoneNumberConfirmed;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Enable Lockout", WebIcon.Duotone.Lock, async (ui, user) => {
                (user as DBUser).LockoutEnabled = true;
                ui.Session.SaveChanges();
                    return new EntityActionResult(true);
                }), false, true, false, "Enables the lockout feature for the selected users account.", (session, user) => {
                return !(user as DBUser).LockoutEnabled;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Disable Lockout", WebIcon.Duotone.Lock, async (ui, user) => {
                (user as DBUser).LockoutEnabled = false;
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), false, true, false, "Disables the lockout feature for the selected users account.", (session, user) => {
                return (user as DBUser).LockoutEnabled;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Unlock Account", WebIcon.Duotone.unLock, async (ui, user) => {
                (user as DBUser).LockoutEnd = DateTime.Now.AddDays(-1);
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), false, true, false, "Marks the account as unlocked.",(session, user) => {
                return ((user as DBUser).LockoutEnd.HasValue && (user as DBUser).LockoutEnd.Value > DateTime.Now);
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Reset Password", WebIcon.Duotone.key, async (ui, u) => {
                var user = u as DBUser;
                var token = await ui.Session.UserManager.GeneratePasswordResetTokenAsync(user);
                var password = SecurityUtility.GenerateRandomPassword(12, 8);
                var reset = await ui.Session.UserManager.ResetPasswordAsync(user, token, password);
                await user.Logic().SendEmail(null, ui.Session, user, CommunicationLog.Types.Security, "Your password has been been changed to " + password, "New Password");
                return new EntityActionResult();
            }), false, true, false, "Resets the users password to a randomly generated password and notifies them via email.");

            //Profile Actions
            //-----------------------------------------------------------------------------------------
            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Change Cover", WebIcon.Duotone.PaintRoller, async (ui, user) => {

                return new EntityActionResult();
            }), false, false, true,"Allows the user to change their cover style.", (x, y) => {
                if (x.CurrentUser == y)
                {
                    return true;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Settings", WebIcon.Duotone.UserCog, (session, instance) => {
                return "/core/view/user/settings";
            }), false, false, true, "Allows the user to access their account settings.",(x, y) => {
                if (x.CurrentUser == y)
                {
                    return true;
                }
                return false;
            });

            CoreLogic.TypeActions.RegisterUserAction(new CoreLogic.TypeActions.EntityInstanceAction("Chat", WebIcon.Duotone.comments, (session, instance) => {
                return "/core/view/user/messaging?user=" + (instance as DBUser).Id;
            }), false, false, true,"Allows a user to initiate a chat session with the selected user." ,(x, y) => {
                if (x.CurrentUser != y)
                {
                    return true;
                }
                return false;
            });
        }
        public virtual void Init()
        {

        }

        public virtual string CreateFormFields(ISessionService session, DBUser user)
        {
            var ret = "FirstName,LastName,Email,PhoneNumber,Org,Department,JobTitle,Tenant,CoverStyle,Avatar,Bio";
            if(session.IsAdmin)
            {
                return "FirstName,LastName,Email,Tenant,PhoneNumber,Org,JobTitle,SendWelcomeEmail";
            }
            return "FirstName,LastName,Email,PhoneNumber,JobTitle,Org,SendWelcomeEmail";
        }

        public virtual string EditFormFields(ISessionService session, DBUser user)
        {
            var ret = "FirstName,LastName,Email,PhoneNumber,EmailNotifications,SMSNotifications,Organisation,JobTitle,Department,CoverStyle,Avatar,Bio";
            if (session.IsAdmin)
            {
                return "FirstName,LastName,Email,Tenant,PhoneNumber,JobTitle,EmailNotifications,Org,Manager";
            }
            return "FirstName,LastName,Email,PhoneNumber,JobTitle,EmailNotifications,Org";
        }

        public virtual string EditMeFormFields(ISessionService session, DBUser user)
        {
            var ret = "FirstName,LastName,Email,PhoneNumber,EmailNotifications,SMSNotifications,Organisation,JobTitle,Department,CoverStyle,Avatar,Bio";
            if (session.IsAdmin)
            {
                return "FirstName,LastName,Email,Tenant,PhoneNumber,JobTitle,EmailNotifications";
            }
            return "FirstName,LastName,Email,PhoneNumber,JobTitle,EmailNotifications";
        }

        public virtual string ProfileUrl(ISessionService session, DBUser user)
        {
            return "/core/view/user/profile/" + user?.Id;
        }

        public virtual async Task<bool> SendEmail(IEnumerable<Guid> connectedEntities, ISessionService session, DBUser user, CommunicationLog.Types type, string message, string subject, bool wrapInTemplate = true, string title = null)
        {
            var msg = message;
            if (wrapInTemplate)
            {
                msg = EmailLogic.DefaultTemplate(session, user.Tenant).Replace("[message]", message);
            }
            msg = msg.Replace("[title]", title ?? subject);
            var log = new CommunicationLog()
            {
                Message = msg,
                Type = type,
                Subject = subject,
                AssignedTo = user,
                Creator = user,
                To = user.Email,
                Method = CommunicationMethods.Email
            };
            log.SetModelIds(connectedEntities);
            session.Data.Set<CommunicationLog>().Add(log);
            session.SaveChanges();
            try
            {
                var provider = EmailLogic.MailSender(session, user?.Tenant);
                var response = await provider.SendMail(user.Email, subject, msg);
                if (response.Success) { log.Success = true; session.SaveChanges(); }
                return response.Success;
            }
            catch (Exception e)
            {
                log.Error = e.Message;
                session.SaveChanges();
                return false;
            }
        }
        public virtual async Task<bool> SendEmailWithFiles(IEnumerable<Guid> connectedEntities, ISessionService session, DBUser user, CommunicationLog.Types type, string message, string subject, List<MailAttachment> files, bool wrapInTemplate = true, string title = null)
        {
            var msg = message;
            if (wrapInTemplate)
            {
                msg = EmailLogic.DefaultTemplate(session, user.Tenant).Replace("[message]", message);
            }
            msg = msg.Replace("[title]", title ?? subject);
            var log = new CommunicationLog()
            {
                Message = msg,
                Type = type,
                Subject = subject,
                AssignedTo = user,
                Creator = user,
                To = user.Email,
                Method = CommunicationMethods.Email
            };
            log.SetModelIds(connectedEntities);
            session.Data.Set<CommunicationLog>().Add(log);
            session.SaveChanges();
            try
            {
                var provider = EmailLogic.MailSender(session, user?.Tenant);
                var response = await provider.SendMailWithAttatchments(user.Email, subject, msg, files);
                if (response.Success) { log.Success = true; session.SaveChanges(); }
                return response.Success;
            }
            catch (Exception e)
            {
                log.Error = e.Message;
                session.SaveChanges();
                return false;
            }
        }
        public EmailTemplates Email { get; set; }
        public class EmailTemplates
        {
            public UserLogic Logic { get; set; }
            public async Task<bool> TwoFactorCode(ISessionService session, DBUser user, string code)
            {
                session.Data.Entry(user).Navigation(nameof(user.Tenant)).Load();
                var msg = EmailLogic.DefaultTemplate(session, user.Tenant).Replace("[message]",
                    "Your 2FA code: " + code);
                return await Logic.SendEmail(null,session, user, CommunicationLog.Types.Security,msg, "2FA Code", false);
            }

            public async Task<bool> PasswordChanged(ISessionService session, DBUser user)
            {
                var msg = EmailLogic.DefaultTemplate(session, user.Tenant).Replace("[message]",
               "Your password has been changed successfully, if this was not done by you then please contact your system administrator ASAP.");
                return await Logic.SendEmail(null, session, user, CommunicationLog.Types.Security, msg, "Password Changed", false);
            }

            public async Task<bool> PasswordReset(ISessionService session, DBUser user, string url)
            {
                var msg = EmailLogic.LinkTemplate(session, user.Tenant, url, "Reset Password", Constants.Enums.ColorType.Success).Replace("[message]",
                    "A password reset has been requested on your account, click the link below reset your password now. If this request was not made by you then please ignore this email.");
                return await Logic.SendEmail(null, session, user, CommunicationLog.Types.Security, msg, "Forgotten Password", false);
            }

            public async Task<bool> ConfirmEmail(ISessionService session, DBUser user, string url)
            {
                var msg = EmailLogic.LinkTemplate(session, user.Tenant, url, "Confirm Email", Constants.Enums.ColorType.Success).Replace("[message]",
                "We need to confirm that your email address is valid and that you have access to it, click the link below to complete the confirmation.");
                return await Logic.SendEmail(null, session, user, CommunicationLog.Types.Account, msg, "Confirm Your Email Address", false);
            }

            public async Task<bool> Welcome(ISessionService session, DBUser user)
            {
                var msg = EmailLogic.DefaultTemplate(session, user.Tenant).Replace("[message]", "Welcome Message");
                return await Logic.SendEmail(null, session, user, CommunicationLog.Types.Account, msg, "Welcome to " + Settings.Current().Platform.Name, false);
            }

            public async Task<bool> AccountLocked(ISessionService session, DBUser user, string ip)
            {
                var msg = EmailLogic.DefaultTemplate(session, user.Tenant).Replace("[message]",
                "Your account has been locked due to multiple failed login attempts from IP address [" + ip + "], you should contact your system administrator.");
                return await Logic.SendEmail(null, session, user, CommunicationLog.Types.Security, msg, "Account Locked", false);
            }

            public async Task<bool> WelcomeEmail(ISessionService session, DBUser user)
            {
                var code = await session.UserManager.GeneratePasswordResetTokenAsync(user);

                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

               
                var url = Settings.Current().Platform.RootUrl + "/identity/Account/ResetPassword?code=" + code + "&type=Create";
                var msg = EmailLogic.LinkTemplate(session, user.Tenant, url, "Set Password").Replace("[message]",
                "An account has been setup for you, use your email address at the link below to set your new password.");
                return await Logic.SendEmail(null, session, user, CommunicationLog.Types.Security, msg, "New Account", false);
            }

            public async Task<bool> NewLogin(ISessionService session, DBUser user, string ip, string method)
            {
                var msg = EmailLogic.DefaultTemplate(session, user.Tenant).Replace("[message]",
                "Somebody using your account details has sucessfully logged in from IP [" + ip + "] using " + method + ". If this was not authorised then you should consider changing your password and contacting your system administrator.");
                return await Logic.SendEmail(null, session,user,CommunicationLog.Types.Security, msg, "Account Login", false);
            }
        }

        public virtual bool SendSMS(IEnumerable<Guid> connectedEntities, ISessionService session, DBUser user, CommunicationLog.Types type, string message)
        {
            if (connectedEntities == null) { connectedEntities = new List<Guid>(); }
            var log = new CommunicationLog()
            {
                Message = message,
                Type = type,
                Subject = "None",
                AssignedTo = user,
                Creator = user,
                To = user.PhoneNumber,
                Method = CommunicationMethods.SMS
            };
            log.SetModelIds(connectedEntities);
            session.Data.Set<CommunicationLog>().Add(log);
            session.SaveChanges();
            try
            {
                var comms = Settings.Current().Comms;
                var provider = new SMSProvider(comms.TwilioSID, comms.TwilioToken, comms.TwilioNumber);
                var response = provider.Send(message, user.PhoneNumber);
                if(response.Error != null)
                {
                    log.Error = response.Error.Message;
                    session.SaveChanges();
                }
                return response.Success;
            }
            catch(Exception e)
            {
                log.Error = e.Message;
                session.SaveChanges();
                return false;
            }
        }

        public virtual async Task<bool> SendPush(IEnumerable<Guid> connectedEntities, ISessionService session, DBUser user, CommunicationLog.Types type, MobileDevice device, string message, string subject, object body = null)
        {
            if (connectedEntities == null) { connectedEntities = new List<Guid>(); }
            var json = "null";
            try
            {
                if(body != null)
                {
                    json = JsonConvert.SerializeObject(body, Formatting.Indented);
                }
            }
            catch(Exception e)
            {
                json = e.Message;
            }
            var log = new CommunicationLog()
            {
                Message = message,
                Type = type,
                JsonData  = json,
                Subject = subject,
                AssignedTo = user,
                Creator = user,
                To = device.DevicePlatform + " - #" + device.Ref,
                Method = CommunicationMethods.Push
            };
            log.SetModelIds(connectedEntities);
            session.Data.Set<CommunicationLog>().Add(log);
            session.SaveChanges();

            try
            {
                var comms = Settings.Current().Comms;
                var app = session.Data.Set < MobileApp>().SingleOrDefault(s => s.XamarinApp == device.XamarinApp);
                if(app != null)
                {
                    if(device.DevicePlatform == "Android")
                    {
                        var provider = PushProvider.GetAndroidProvider(app.XamarinApp, app.Id, app.FirebaseCloudMessagingKey, app.FirebaseCloudMessagingClientId, app.GoogledBundle);
                        var response = await provider.Send(device.PushToken, message, subject, body);
                        log.Success = response.Success;
                        session.SaveChanges();
                        return response.Success;
                    }
                    else
                    {
                        var provider = PushProvider.GetAppleProvider(app.XamarinApp, app.Id, app.Certificate.FilePath, app.CertificatePassword, app.NotificationsMode == MobileApp.AppleNotificationsMode.Sandbox);
                        var response = await provider.Send(device.PushToken, message, subject, body);
                        log.Success = response.Success;
                        session.SaveChanges();
                        return response.Success;
                    }
                }
                throw (new Exception("App not found"));
            }
            catch (Exception e)
            {
                log.Error = e.Message;
                session.SaveChanges();
                return false;
            }
        }
        /*
        public virtual async Task Notify(IEnumerable<Guid> connectedEntities, ISessionService session, DBUser user, string message, string url, DBUser fromuser, bool save)
        {
            var notification = new Notification() { Message = message, AssignedTo = user, Url = url, AvatarUserId = new Guid(fromuser.Id) };
            session.Data.Set < Notification>().Add(notification);
            if (save) { await session.SaveChangesAsync(); }
            if (user.EmailNotifications)
            {
                await SendEmail(connectedEntities, session, user, CommunicationLog.Types.Notification, message, "You have a new notification");
            }
            if (user.SMSNotifications)
            {
                SendSMS(connectedEntities, session, user, CommunicationLog.Types.Notification, Settings.Current().Platform.Name +" Notification: " + message + " " + Settings.Current().Platform.RootUrl);
            }
            
            if(session.Data.Set <MobileDevice>().Count(w => w.AssignedTo.Id == user.Id && w.PushToken != null) > 0)
            {
                var devices = session.Data.Set <MobileDevice>().Where(w => w.AssignedTo.Id == user.Id && w.PushToken != null).ToList();
                foreach(var d in devices)
                {
                    await SendPush(connectedEntities, session, user, CommunicationLog.Types.Notification,d, message, "Notification", null);
                }
            }
        }*/

        public virtual IQueryable<Notification> Notifications(ISessionService session, DBUser user)
        {
            return session.Data.Set < Notification>().Where(w => w.AssignedTo.Id == user.Id).Include(s => s.Creator).Include(s => s.AssignedTo);
        }

        public virtual IQueryable<Notification> NewNotifications(ISessionService session, DBUser user)
        {
            return session.Data.Set<Notification>().Where(w => w.AssignedTo.Id == user.Id && !w.Seen).Include(s => s.Creator).Include(s => s.AssignedTo);
        }
        public virtual IQueryable<Notification> NewNotifications(BaseDB ctx, DBUser user)
        {
            return ctx.Set<Notification>().Where(w => w.AssignedTo.Id == user.Id  && !w.Seen).Include(s => s.Creator).Include(s => s.AssignedTo);
        }

        public virtual void NotificationsSeen(BaseDB ctx, DBUser user)
        {
            foreach(var n in ctx.Set<Notification>().Where(w => w.AssignedTo.Id == user.Id && !w.Seen))
            {
                n.Seen = true;                
            }
            ctx.PushChanges();
        }

        public virtual void NotificationsSeenById(BaseDB ctx, int Ref)
        {
            foreach (var n in ctx.Set<Notification>().Where(w => w.Ref == Ref && !w.Seen))
            {
                n.Seen = true;
            }
            ctx.PushChanges();
        }

        public virtual int NewNotificationsCount(BaseDB ctx, DBUser user)
        {
            return ctx.Set<Notification>().Count(w => w.AssignedTo.Id == user.Id && !w.Seen);
        }

        public virtual IQueryable<Notification> RecentNotifications(ISessionService session, DBUser user, int count)
        {
            return session.Data.Set<Notification>().Where(w => w.AssignedTo.Id == user.Id).Include(s => s.Creator).Include(s => s.AssignedTo).OrderByDescending(o => o.Created).Take(count);
        }

        public virtual IQueryable<Notification> RecentNotifications(BaseDB ctx, DBUser user, int count)
        {
            //Trace.WriteLine($"[DEBUG] Current User ID: {user.Id}");

            //var allNotificationsTest2 = ctx.Set<Notification>().Where(w => w.AssignedTo.Id == "90265f0a - 8474 - 45c7 - 854b - 5fba4c43f0dc").Include(n => n.AssignedTo);
            //Trace.WriteLine($"[DEBUG] Total notifications Test 2 (IgnoreQueryFilters): {allNotificationsTest2.Count()}");

            //var allNotificationsTest = ctx.Set<Notification>().Where(w => w.AssignedTo.Id == user.Id).Include(n => n.AssignedTo);
            //Trace.WriteLine($"[DEBUG] Total notifications Test (IgnoreQueryFilters): {allNotificationsTest.Count()}");

            //foreach (var notif in allNotificationsTest)
            //{
            //    Trace.WriteLine($"[DEBUG] Notification Test ID: {notif.Id}, AssignedTo: {notif.AssignedTo?.Id}, Created: {notif.Created}");
            //}

            var allNotifications = ctx.Set<Notification>().IgnoreQueryFilters().Include(n => n.AssignedTo);
            //Trace.WriteLine($"[DEBUG] Total notifications (IgnoreQueryFilters): {allNotifications.Count()}");

            //foreach (var notif in allNotifications)
            //{
            //    Trace.WriteLine($"[DEBUG] Notification ID: {notif.Id}, AssignedTo: {notif.AssignedTo?.Id}, Created: {notif.Created}");
            //}

            var filteredNotifications = ctx.Set<Notification>()
                .IgnoreQueryFilters()
                .Where(w => w.AssignedTo != null && w.AssignedTo.Id == user.Id)
                .Include(s => s.Creator)
                .Include(s => s.AssignedTo)
                .OrderByDescending(o => o.Created)
                .Take(count);

            //Trace.WriteLine($"[DEBUG] Filtered notifications count: {filteredNotifications.Count()}");

            return filteredNotifications;
        }

        public virtual IQueryable<AuditLog> Logs(ISessionService session, DBUser user)
        {
            return session.Data.Set < AuditLog>().Where(w => w.Creator.Id == user.Id);
        }

        public virtual IQueryable<Like> Likes(ISessionService session, DBUser user)
        {
            return session.Data.Set < Like>().Where(w => w.Creator.Id == user.Id);
        }

        public virtual IQueryable<Comment> Comments(ISessionService session, DBUser user)
        {
            return session.Data.Set < Comment>().Where(w => w.Creator.Id == user.Id);
        }

        public virtual IQueryable<Attachment> Attachments(ISessionService session, DBUser user)
        {
            return session.Data.Set < Attachment>().Where(w => w.Creator.Id == user.Id);
        }

        public virtual IQueryable<Bookmark> Bookmarks(ISessionService session, DBUser user)
        {
            return session.Data.Set < Bookmark>().Where(w => w.Creator.Id == user.Id);
        }

        public virtual IQueryable<Rating> Ratings(ISessionService session, DBUser user)
        {
            return session.Data.Set < Rating>().Where(w => w.Creator.Id == user.Id);
        }
      
        public virtual void BeforeCreate(ISessionService session, DBUser user)
        {
        }


        public virtual void AfterCreate(ISessionService session, DBUser user)
        {
            if(user.SendWelcomeEmail)
            {
                var done = false;
                Task.Run(async delegate {
                    try
                    {
                        await Email.WelcomeEmail(session, user);
                    }
                    catch { }
                    done = true;                
                });

                while(!done)
                {
                    Thread.Sleep(50);
                }
            }
        }

        public virtual void OnSave(ISessionService session, DBUser user)
        {
            
        }

        public virtual void OnDelete(ISessionService session, DBUser user)
        {
            Trace.WriteLine($"[DEBUG NEW] UserLogic.OnDelete called for user: {user.Id}");
        }        

        public virtual List<CoreLogic.TypeActions.EntityInstanceAction> Actions(ISessionService session, DBUser user, ActionLocations location)
        {
            var actions = new List<CoreLogic.TypeActions.EntityInstanceAction>();
            if(location == ActionLocations.Settings)
            {
                foreach (var action in CoreLogic.TypeActions.UserSettingsActions())
                {
                    if (action.ShouldShow(session, user))
                    {
                        actions.Add(action.Action);
                    }
                }
            }
            if (location == ActionLocations.Profile)
            {

                foreach (var action in CoreLogic.TypeActions.UserProfileActions())
                {
                    if (action.ShouldShow(session, user))
                    {
                        actions.Add(action.Action);
                    }
                }
            }
            if (location == ActionLocations.Admin)
            {

                foreach (var action in CoreLogic.TypeActions.UserAdminActions())
                {
                    if (action.ShouldShow(session, user))
                    {
                        actions.Add(action.Action);
                    }
                }
            }
            return actions;
        }

        public enum ActionLocations
        {
            Settings,
            Admin,
            Profile
        }
    }
}
