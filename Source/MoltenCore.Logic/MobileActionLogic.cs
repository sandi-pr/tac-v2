using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Data.DTO.Security;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class MobileActionLogic
    {
        public static Func<string, ConnectedHub> HubClientProvider { get; set; }
        public static Func<string,string,object,int, Task<string>> HubMessageSender { get; set; }

        public static ConnectedHub GetHubFromDeviceID(string id)
        {
            if(HubClientProvider != null)
            {
                return HubClientProvider(id);
            }
            return null;
        }

        public static async Task<string> SendForResponse(ConnectedHub client, string name, object payload, int timeout = 15)
        {
            if (HubMessageSender != null)
            {
                return await HubMessageSender(name, client.DeviceId, payload, timeout);
            }
            return null;
        }

        public static async Task<bool> ProcessEntityAction(ISessionService session, ConnectedHub connectedHub, EntityAction action)
        {
            if(action.Id == null)
            {
                var type = BaseDB.GetDBTypeFromName(action.Type);
                var actions = CoreLogic.TypeActions.TypeLevelActions(type);
                var match = actions.FirstOrDefault(s => s.Action.Name(session, null) == action.Name);
                if (match != null)
                {
                    var isAvailable = match.ShouldShow(session, null);
                    if (isAvailable)
                    {
                        TriggerEntityAction(session, connectedHub, match.Action, null);
                        return true;
                    }
                }
            }
            else
            {
                var model = session.GetModel(action.Type, action.Id);
                if(model != null)
                {
                    var logic = model.GetBaseEntityLogic();
                    var actions = logic.Actions(session, model);
                    var match = actions.FirstOrDefault(s => s.Name(session, model) == action.Name);
                    if(match != null)
                    {
                        var isAvailable = CoreLogic.TypeActions.GetEntry(model.GetType()).InstanceActions.FirstOrDefault(f => f.Action.Name == match.Name).ShouldShow(session, model);
                        if(isAvailable)
                        {
                            TriggerEntityAction(session, connectedHub, match, model);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static async Task<bool> TriggerEntityAction(ISessionService session, ConnectedHub connectedHub, CoreLogic.TypeActions.EntityInstanceAction action, BaseEntity model)
        {
            var ui = new MobileUIInteraction(session, connectedHub);
            Task.Run(async () => {
                var id = Guid.NewGuid();
                await ui.EntityActionStarted(id);
                try
                {
                    var result = await action.Action(ui, model);
                }
                catch(Exception e) 
                {
                }
                await ui.EntityActionEnded(id);
            });
            return true;
        }

        public static async Task<AlertResponse> Alert(ConnectedHub client, AlertModel alert, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "Alert", alert, timeoutSeconds);
            return JsonConvert.DeserializeObject<AlertResponse>(ret);
        }

        public static async Task<DialogueResponse> Dialogue(ConnectedHub client, DialogueModel alert, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "Dialogue", alert, timeoutSeconds);
            return JsonConvert.DeserializeObject<DialogueResponse>(ret);
        }

        public static async Task<InputDialogueResponse> InputDialogue(ConnectedHub client, InputDialogueModel alert, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "InputDialogue", alert, timeoutSeconds);
            return JsonConvert.DeserializeObject<InputDialogueResponse>(ret);
        }

        public static async Task Toast(ConnectedHub client, ToastModel toastModel, int timeoutSeconds = 15)
        {
            var ret = await SendForResponse(client, "Toast", toastModel, timeoutSeconds);
        }

        public static async Task OpenUrl(ConnectedHub client, OpenUrlModel openUrlModel, int timeoutSeconds = 15)
        {
            var ret = await SendForResponse(client, "OpenUrl", openUrlModel, timeoutSeconds);
        }

        public static async Task<SelectionSheetResponse> SelectionSheet(ConnectedHub client, SelectionSheetModel selectionSheetModel, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "SelectionSheet", selectionSheetModel, timeoutSeconds);
            return JsonConvert.DeserializeObject<SelectionSheetResponse>(ret);
        }

        public static async Task<string> Screenshot(ConnectedHub client, ScreenshotModel model, int timeoutSeconds = 15)
        {
            var ret = await SendForResponse(client, "Screenshot", model, timeoutSeconds);
            return ret;
        }

        public static async Task<ScanDialogueResult> Scan(ConnectedHub client, ScanDialogueModel model, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "Scan", model, timeoutSeconds);
            return JsonConvert.DeserializeObject<ScanDialogueResult>(ret);
        }

        public static async Task<ImagePickerResponse> ImagePicker(ConnectedHub client, ImagePickerModel model, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "ImagePicker", model, timeoutSeconds);
            return JsonConvert.DeserializeObject<ImagePickerResponse>(ret);
        }

        public static async Task<RequestImageResponse> RequestImage(ConnectedHub client, RequestImageModel model, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "RequestImage", model, timeoutSeconds);
            return JsonConvert.DeserializeObject<RequestImageResponse>(ret);
        }

        public static async Task<RequestSignatureResponse> RequestSignature(ConnectedHub client, RequestSignatureModel model, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "RequestSignature", model, timeoutSeconds);
            return JsonConvert.DeserializeObject<RequestSignatureResponse>(ret);
        }

        public static async Task<bool> EntityActionStarted(ConnectedHub client, Guid id, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "EntityActionStarted", id, timeoutSeconds);
            return JsonConvert.DeserializeObject<bool>(ret);
        }

        public static async Task<bool> EntityActionEnded(ConnectedHub client, Guid id, int timeoutSeconds = 999)
        {
            var ret = await SendForResponse(client, "EntityActionEnded", id, timeoutSeconds);
            return JsonConvert.DeserializeObject<bool>(ret);
        }
    }
}
