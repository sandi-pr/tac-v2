using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Net.Http.Headers;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Web.Portal.Hubs;
using MoltenCore.Logic;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Web.UI;

namespace MoltenCore.Web.Portal
{
    public static class MobileDeviceLogicExtenisons
    {
        public static MobileDeviceLogic DeviceLogic(this MobileDevice device, DBUser user, ISessionService session)
        {
            return new MobileDeviceLogic(device, user, session);
        }
    }
    public class MobileDeviceLogic : BaseLogic
    {
        public static void Init()
        {
            CoreLogic.TypeActions.RegisterInstanceAction(typeof(MobileDevice),
             new CoreLogic.TypeActions.EntityInstanceAction("Alert", WebIcon.Duotone.SensorAlert, async (ui, instance) => {
                 var ret = await (instance as MobileDevice).DeviceLogic(ui.Session.CurrentUser, ui.Session).Alert("test","test", "ok");
                 return new EntityActionResult(true);
             }), "", (session, y) => {
                 return true;
             });

            MobileActionLogic.HubClientProvider = (id) =>
            {
                return HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).FirstOrDefault(f => f.Value.DeviceId == id).Value;
            };

            MobileActionLogic.HubMessageSender = async (name,device,payload,timeout) =>
            {
                return await SessionHub.Hub.SendMessage(name, device,payload,timeout);
            };
        }
        MobileDevice Device { get; set; }
        public MobileDeviceLogic(MobileDevice device, DBUser user, ISessionService session) : base(user, session) { Device = device; }


        public async Task<AlertResponse> Alert(string title, string message, string button, int timeoutSeconds = 60)
        {
            var con = HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).FirstOrDefault(f => f.Value.DeviceId == Device.DeviceId);
            if (con.Key != null)
            {
                var action = new AlertModel(title, message, button);
                return await SessionHub.Hub.Alert(con.Value.Id, action);
            }
            return null;
        }
        public async Task<AlertResponse> Alert(AlertModel model, int timeoutSeconds = 60)
        {
            var con = HubManager.Connections.Where(w => w.Value?.HubType == typeof(SessionHub)).FirstOrDefault(f => f.Value.DeviceId == Device.Id.ToString());
            if (con.Key != null)
            {
                await SessionHub.Hub.Alert(con.Value.Id, model);
            }
            return null;
        }


        /*  
           public async Task<MobileActionContext> Dialogue(string title, string message, string yes, string no, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.Dialogue.Create(title, message, yes, no);
               return  await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> InputDialogue(string title, string message, string yes, string no, int timeoutSeconds = 60, string placeholder = null, string initialValue = null, Actions.InputDialogue.Keyboards keyboard = Actions.InputDialogue.Keyboards.Default, int maxLength = -1)
           {
               var action = MobileAction.Actions.InputDialogue.Create(title, message, yes, no, "placeholder", Actions.InputDialogue.Keyboards.Chat, "initial", 10);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> SelectionSheet(string title, string cancel, List<string> buttons, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.InputDialogue.SelectionSheet.Create(title, buttons, cancel);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> PopNavigation(bool root, bool modal, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.PopNavigation.Create(root, modal);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> PushNavigation(string page, bool modal, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.PushNavigation.Create(page, modal);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> OpenUrl(string url, bool ask, bool useWebView, string title, string message, string yes, string no, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.OpenUrl.Create(url, ask, useWebView, title, message, yes, no);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }


           public async Task<MobileActionContext> UpdateSettings(MobileSettings settings, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.UpdateSettings.Create(settings);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> Logout(bool warn = true, string title = "Logged Out", string message = "You have been logged out.", string button = "Ok", int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.Logout.Create(warn, title, message, button);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> KillApp(bool warn = false, string title = "App Closing", string message = "The app is about to close.", string button = "Ok", int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.KillApp.Create(warn, title, message, button);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> Login(string username, string password, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.Login.Create(username, password);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> Screenshot(Actions.Screenshot.Qualities quality, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.Screenshot.Create(quality);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> ClearLog(int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.ClearLog.Create();
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> RequestLog(bool clearAfter = false, int maxlines = -1, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.RequestLog.Create(clearAfter, maxlines);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> RequestPermission(MobilePermissionTypes perm, bool ask, string title, string message, string yes, string no, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.RequestPermission.Create(perm, ask, title, message, yes, no);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> GetDataFolderFile(string path, int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.GetDataFolderFile.Create(path);
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }

           public async Task<MobileActionContext> GetDataFolderListing( int timeoutSeconds = 60)
           {
               var action = MobileAction.Actions.GetDataFolderListing.Create();
               return await CoreLogic.MobileActions.SendAsync(Device, action, timeoutSeconds);
           }*/
    }
}
