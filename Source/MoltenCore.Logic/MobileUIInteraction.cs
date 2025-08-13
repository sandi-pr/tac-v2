using MoltenCore.Constants.Enums;
using MoltenCore.Data;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Security;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class MobileUIInteraction  : IUserInteraction
    {

        public ISessionService Session { get; set; }
        public ConnectedHub Hub { get; set; }
        public UserInteractionPlatform Platform => UserInteractionPlatform.Mobile;

        public MobileUIInteraction(ISessionService session, ConnectedHub hub)
        {
            Session = session;
            Hub = hub;
        }

        public async Task ShowLoading(string text = "") { }

        public async Task HideLoading() { }

        public async Task<string> GetScreenshot()
        {
            var shot = await MobileActionLogic.Screenshot(Hub, new ScreenshotModel() { Quality = ScreenshotModel.Qualities.Original });
            return shot;
        }

        public async Task Lightbox(string src)
        {
            
        }

        public async Task LightboxText(string text)
        {
            
        }

        public async Task LightboxMp4(string mp4WebPath)
        {
            
        }

        public async Task LightboxMp3(string mp4WebPath)
        {
            
        }

        public async Task LightboxHtml(string html)
        {
            
        }

        public async Task Toast(string title, string message, string click, string url = null, WebIcon icon = null, string actionTitle = "View Details", int duration = 7000, ColorType color = ColorType.Success)
        {
            await MobileActionLogic.Toast(Hub, new ToastModel() { Title = title, Message = message, ButtonUrl = url, ButtonText = actionTitle, TimerSeconds = duration  });
        }
        public async Task Alert(string title, string message, ColorType type)
        {
            var ret = await MobileActionLogic.Alert(Hub, new AlertModel(title, message, "Ok"));
        }

        public async Task OpenUrl(string url, bool newWindow = false)
        {
            await MobileActionLogic.OpenUrl(Hub, new OpenUrlModel() { Url = url, UseWebView = !newWindow });
        }

        public T QueryString<T>(string key, T defaultValue)
        {
            return default(T);
        }

        public async Task Error(string title, string message)
        {
            var ret = await MobileActionLogic.Alert(Hub, new AlertModel(title, message, "Ok"));
        }

        public async Task<FileUploadResponse> FileUpload(string title, string text, string allowedExtensions, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return null;
        }

        public async Task DownloadFileBase64(string filename, string base64Content, string mime = "application/octet-stream")
        {
            
        }

        public async Task DownloadFile(string filename, string textContent, string mime = "application/octet-stream")
        {
            
        }

        public async Task DownloadFile(string filename, byte[] data, string mime = "application/octet-stream")
        {
            
        }

        public async Task DownloadFile(string filename, Stream stream, string mime = "application/octet-stream")
        {
            
        }

        public async Task<object> CreateEntity(Type type, bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null)
        {
            return null;
        }

        public async Task<T> CreateEntity<T>(bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null)
        {
            return default(T);
        }

        public async Task<BaseEntity> EditEntity(BaseEntity model, string fields = null, bool successPopup = true, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return null;
        }

        public async Task<object> Alert(string title, string text, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            var ret = await MobileActionLogic.Alert(Hub, new AlertModel(title, text, button));
            return ret;
        }

        public async Task<AlertResponse> IconAlert(string title, string text, WebIcon icon, string button = "Ok", ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            var ret = await MobileActionLogic.Alert(Hub, new AlertModel(title, text, button));
            return ret;
        }

        public async Task<DialogueResponse> IconDialogue(string title, string text, WebIcon icon, string ok = "Ok", string cancel = "Cancel", ColorType color = ColorType.Dark)
        {
            return null;
        }

        public async Task<DialogueResponse> Dialogue(string title, string message, ColorType type, string affirm = "Ok", string cancel = "Cancel")
        {
            var ret = await MobileActionLogic.Dialogue(Hub, new DialogueModel() { Title = title, Text = message, Cancel = cancel, Ok = affirm });
            return ret;
        }

        public async Task<DBUser> CreateUser()
        {
            return null;
        }

        public async Task<DialogueResponse> Dialogue(string title, string text, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            var ret = await MobileActionLogic.Dialogue(Hub, new DialogueModel() { Title = title, Text = text, Cancel = cancel, Ok = ok });
            return ret;
        }

        public async Task<bool> DeleteEntity(BaseEntity entity)
        {
            return false;
        }

        public async Task<object> EntityListing(Type type, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return null;
        }

        public async Task<InputDialogueResponse> InputDialogue(string title, string text, string inputName, InputDialogueInputType type = InputDialogueInputType.Text, string placeholder = null, string defaultvalue = null, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            var ret = await MobileActionLogic.InputDialogue(Hub, new InputDialogueModel(title,text,inputName,type,placeholder,defaultvalue,ok,cancel));
            return ret;
        }

        public async Task<InputDialogueResponse> InputDialogue(InputDialogueModel model)
        {
            var ret = await MobileActionLogic.InputDialogue(Hub, model);
            return ret;
        }

        public async Task<SelectionSheetResponse> SelectionSheet(string title, List<ListItem> buttons, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center, SelectionSheetDisplayMode mode = SelectionSheetDisplayMode.List)
        {
            var newbuttons = new List<ListItem>();
            foreach(var button in buttons)
            {
                newbuttons.Add(new ListItem(button.Title, buttons.IndexOf(button), button.Icon));
            }
            var ret = await MobileActionLogic.SelectionSheet(Hub, new SelectionSheetModel() { Buttons = newbuttons, Title = title, Cancel = cancel });
            if(ret.Confirmed)
            {
                ret.Item = buttons[ret.SelectedIndex];
            }
            return ret;
        }

        public async Task<UserPickerResponse> UserPicker(string title, List<DBUser> users, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return null;
        }

        public async Task UserInfo(DBUser user)
        {
            
        }

        public async Task<WizardResponse> Wizard(WizardModel wizard)
        {
            return null;
        }

        public async Task UpdateUI(int delay)
        {
            
        }

        public async Task EntityDetails(BaseEntity entity, SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            
        }

        public async Task<ImagePickerResponse> ImagePicker(string title, List<ImagePickerItem> images, int maxImages = 1, string confirm = "Done", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            foreach(var image in images)
            {
                if(image.ImageUrl.StartsWith("/"))
                {
                    image.ImageUrl = Settings.Current().Platform.RootUrl + image.ImageUrl;
                }
            }
            var ret = await MobileActionLogic.ImagePicker(Hub, new ImagePickerModel() { Images = images, MaxSelections = maxImages, Cancel = cancel, Confirm = confirm });
            return ret;
        }

        public async Task<ScanDialogueResult> Scan(ScanDialogueModel model)
        {
            var ret = await MobileActionLogic.Scan(Hub, model);
            return ret;
        }

        public async Task<ScanDialogueResult> Scan(string title, string message, string cancel = "Cancel")
        {
            var ret = await MobileActionLogic.Scan(Hub, new ScanDialogueModel(title, message, cancel));
            return ret;
        }

        public async Task<bool> EntityActionStarted(Guid id)
        {
            var ret = await MobileActionLogic.EntityActionStarted(Hub, id);
            return ret;
        }

        public async Task<bool> EntityActionEnded(Guid id)
        {
            var ret = await MobileActionLogic.EntityActionEnded(Hub, id);
            return ret;
        }

        public async Task<RequestImageResponse> RequestImage(string title, string message, bool fromCamera = true, bool fromfile = true, string ok = "Confirm", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            var ret = await MobileActionLogic.RequestImage(Hub, new RequestImageModel() { Cancel = cancel, Size = size, Ok = ok, Color = color, Location = location, Title = title, Text = message });
            return ret;
        }

        public async Task<RequestImageResponse> RequestImage(RequestImageModel model)
        {
            var ret = await MobileActionLogic.RequestImage(Hub, model);
            return ret;
        }

        public async Task<RequestSignatureResponse> RequestSignature(RequestSignatureModel model)
        {
            var ret = await MobileActionLogic.RequestSignature(Hub, model);
            return ret;
        }

        public async Task<RequestSignatureResponse> RequestSignature(string title, string message, string ok = "Sign", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await RequestSignature(new RequestSignatureModel() { Title = title, Text = message, Ok = ok, Cancel = cancel, Size = size, Color = color, Location = location });
        }

        public Task TwoFactorSettings()
        {
            throw new NotImplementedException();
        }

        public Task EntityPhotos(string id, string type)
        {
            throw new NotImplementedException();
        }

        public Task EntityPeople(string id, string type)
        {
            throw new NotImplementedException();
        }

        public Task EntityAttachments(string id, string type)
        {
            throw new NotImplementedException();
        }

        public Task EntityComments(string id, string type)
        {
            throw new NotImplementedException();
        }

        public Task EntityNotes(string id, string type)
        {
            throw new NotImplementedException();
        }

        public Task<object> EntityListing(Type type, BaseEntity parent, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            throw new NotImplementedException();
        }

        public Task<object> ImageEditor(ImageAttachment image)
        {
            throw new NotImplementedException();
        }

        public Task TableModal(TableModalModel model)
        {
            throw new NotImplementedException();
        }

        public Task TableModal(string title, string text, List<TableModalColumn> columns, List<Dictionary<string, string>> rows, string ok = "Ok", string cancel = "Close", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            throw new NotImplementedException();
        }
    }
}
