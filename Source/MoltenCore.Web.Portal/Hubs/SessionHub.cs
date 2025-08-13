using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Geo;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.Portal.Hubs
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class SessionHub : BaseHub
    {
        public static IHubContext<SessionHub> Hub { get; set; }
        public SessionHub(ISessionService session) : base(session)
        {
            if (Hub == null)
            {
                Hub = Session.GetHub<SessionHub>();
            }
        }

        public async Task Alert(Guid id, AlertResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task GetState(Guid id, MobileStateInfo model)
        {
            var device = Me().DeviceId;
            ((SessionService)Session).UpdateMobileState(device, model);
            Me().Returned(id, model);
        }

        public async Task GetDeviceInfo(Guid id, MobileDeviceInfo model)
        {
            ((SessionService)Session).UpdateDevice(model);
            Me().Returned(id, model);
        }

        public async Task GetAppInfo(Guid id, MobileAppInfo model)
        {
            var device = Me().DeviceId;
            ((SessionService)Session).UpdateApp(device, model);
            Me().Returned(id, model);
        }

        public async Task GetLocation(Guid id, LatLng model)
        {
            Me().Returned(id, model);
        }


        public async Task Dialogue(Guid id, DialogueResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task Toast(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task OpenUrl(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task InputDialogue(Guid id, InputDialogueResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task SelectionSheet(Guid id, SelectionSheetResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task PushNavigation(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task PopNavigation(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task UpdateSettings(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task Logout(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task Screenshot(Guid id, byte[] model)
        {
            Me().Returned(id, model);
        }

        public async Task Login(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task Scan(Guid id, ScanDialogueResult model)
        {
            Me().Returned(id, model);
        }

        public async Task RequestSignature(Guid id, RequestSignatureResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task EntityActionEnded(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task EntityActionStarted(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task RequestImage(Guid id, RequestImageResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task ImagePicker(Guid id, ImagePickerResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task ClearLog(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task RequestLog(Guid id, string model)
        {
            Me().Returned(id, model);
        }

        public async Task RequestPermission(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task KillApp(Guid id, bool model)
        {
            Me().Returned(id, model);
        }

        public async Task RequestPhoto(Guid id, RequestPhotoResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task GetFile(Guid id, GetFileResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task SaveFile(Guid id, SaveFileResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task GetFolder(Guid id, GetFolderResponse model)
        {
            Me().Returned(id, model);
        }

        public async Task<bool> PerformEntityAction(EntityAction model)
        {
            var session = CoreHost.Services.BuildServiceProvider().GetService<ISessionService>();
            return await MobileActionLogic.ProcessEntityAction(session, Me(), model);
        }
    }

    public static class SessionHubExtensions
    {
        public static async Task<string> SendMessage(this IHubContext<SessionHub> hub, string name, string deviceId, object payload, int timeoutSeconds = 15)
        {
            var ret = await hub.SendForResponse<string, SessionHub>(deviceId, name, payload, timeoutSeconds);
            return ret;
        }

        public static async Task<AlertResponse> Alert(this IHubContext<SessionHub> hub, string deviceId, AlertModel alert, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<AlertResponse,SessionHub>(deviceId, "Alert", alert, timeoutSeconds);
        }
        public static async Task<MobileStateInfo> GetState(this IHubContext<SessionHub> hub, string deviceId, int timeoutSeconds = 15)
        {
            return await hub.GetResponse<MobileStateInfo, SessionHub>(deviceId, "GetState", timeoutSeconds);
        }

        public static async Task<MobileDeviceInfo> GetDeviceInfo(this IHubContext<SessionHub> hub, string deviceId, int timeoutSeconds = 15)
        {
            return await hub.GetResponse<MobileDeviceInfo, SessionHub>(deviceId, "GetDeviceInfo", timeoutSeconds);
        }

        public static async Task<MobileAppInfo> GetAppInfo(this IHubContext<SessionHub> hub, string deviceId, int timeoutSeconds = 15)
        {
            return await hub.GetResponse<MobileAppInfo, SessionHub>(deviceId, "GetAppInfo", timeoutSeconds);
        }

        public static async Task<LatLng> GetLocation(this IHubContext<SessionHub> hub, string deviceId, int timeoutSeconds = 15)
        {
            return await hub.GetResponse<LatLng, SessionHub>(deviceId, "GetLocation", timeoutSeconds);
        }


        public static async Task<DialogueResponse> Dialogue(this IHubContext<SessionHub> hub, string deviceId, DialogueModel dialogue, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<DialogueResponse, SessionHub>(deviceId, "Dialogue", dialogue, timeoutSeconds);
        }

        public static async Task<bool> Toast(this IHubContext<SessionHub> hub, string deviceId, ToastModel toast, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "Toast", toast, timeoutSeconds);
        }

        public static async Task<bool> OpenUrl(this IHubContext<SessionHub> hub, string deviceId, OpenUrlModel openUrl, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "OpenUrl", openUrl, timeoutSeconds);
        }

        public static async Task<InputDialogueResponse> InputDialogue(this IHubContext<SessionHub> hub, string deviceId, InputDialogueModel inputDialogue, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<InputDialogueResponse, SessionHub>(deviceId, "InputDialogue", inputDialogue, timeoutSeconds);
        }

        public static async Task<SelectionSheetResponse> SelectionSheet(this IHubContext<SessionHub> hub, string deviceId, SelectionSheetModel selectionSheet, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<SelectionSheetResponse, SessionHub>(deviceId, "SelectionSheet", selectionSheet, timeoutSeconds);
        }

        public static async Task<bool> PushNavigation(this IHubContext<SessionHub> hub, string deviceId, PushNavigationModel push, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "PushNavigation", push, timeoutSeconds);
        }

        public static async Task<bool> PopNavigation(this IHubContext<SessionHub> hub, string deviceId, PopNavigationModel pop, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "PopNavigation", pop, timeoutSeconds);
        }

        public static async Task<bool> UpdateSettings(this IHubContext<SessionHub> hub, string deviceId, MobileSettings settings, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "UpdateSettings", settings, timeoutSeconds);
        }

        public static async Task<bool> Logout(this IHubContext<SessionHub> hub, string deviceId, int timeoutSeconds = 15)
        {
            return await hub.GetResponse<bool, SessionHub>(deviceId, "Logout", timeoutSeconds);
        }

        public static async Task<byte[]> Screenshot(this IHubContext<SessionHub> hub, string deviceId, ScreenshotModel screenshot, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<byte[], SessionHub>(deviceId, "Screenshot", screenshot, timeoutSeconds);
        }

        public static async Task<bool> Login(this IHubContext<SessionHub> hub, string deviceId, LoginModel login, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "Login", login, timeoutSeconds);
        }

        public static async Task<bool> ClearLog(this IHubContext<SessionHub> hub, string deviceId, int timeoutSeconds = 15)
        {
            return await hub.GetResponse<bool, SessionHub>(deviceId, "ClearLog", timeoutSeconds);
        }

        public static async Task<string> RequestLog(this IHubContext<SessionHub> hub, string deviceId, RequestLogModel requestLog, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<string, SessionHub>(deviceId, "RequestLog", requestLog, timeoutSeconds);
        }

        public static async Task<bool> RequestPermission(this IHubContext<SessionHub> hub, string deviceId, RequestPermissionModel requestPermission, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "RequestPermission", requestPermission, timeoutSeconds);
        }

        public static async Task<bool> KillApp(this IHubContext<SessionHub> hub, string deviceId, KillAppModel kill, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<bool, SessionHub>(deviceId, "KillApp", kill, timeoutSeconds);
        }

        public static async Task<RequestPhotoResponse> RequestPhoto(this IHubContext<SessionHub> hub, string deviceId, RequestPhotoModel requestPhoto, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<RequestPhotoResponse, SessionHub>(deviceId, "RequestPhoto", requestPhoto, timeoutSeconds);
        }

        public static async Task<GetFileResponse> GetFile(this IHubContext<SessionHub> hub, string deviceId, GetFileModel getFile, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<GetFileResponse, SessionHub>(deviceId, "GetFile", getFile, timeoutSeconds);
        }

        public static async Task<SaveFileResponse> SaveFile(this IHubContext<SessionHub> hub, string deviceId, SaveFileModel saveFile, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<SaveFileResponse, SessionHub>(deviceId, "SaveFile", saveFile, timeoutSeconds);
        }

        public static async Task<GetFolderResponse> GetFolder(this IHubContext<SessionHub> hub, string deviceId, GetFolderModel getFolder, int timeoutSeconds = 15)
        {
            return await hub.SendForResponse<GetFolderResponse, SessionHub>(deviceId, "GetFolder", getFolder, timeoutSeconds);
        }
    }
}
