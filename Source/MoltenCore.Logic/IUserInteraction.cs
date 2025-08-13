using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public interface IUserInteraction
    {
        ISessionService Session { get; }
        UserInteractionPlatform Platform { get; }
        Task ShowLoading(string text = "");
        Task HideLoading();
        Task<string> GetScreenshot();
        Task Lightbox(string src);

        Task EntityPhotos(string id, string type);
        Task EntityPeople(string id, string type);
        Task EntityAttachments(string id, string type);
        Task EntityComments(string id, string type);
        Task EntityNotes(string id, string type);

        Task<object> ImageEditor(ImageAttachment image);

        Task LightboxText(string text);
        Task LightboxMp4(string mp4WebPath);
        Task LightboxMp3(string mp4WebPath);
        Task LightboxHtml(string html);
        Task TwoFactorSettings();
        Task Toast(string title, string message, string click, string url = null, WebIcon icon = null, string actionTitle = "View Details", int duration = 7000, ColorType color = ColorType.Success);
        Task Alert(string title, string message, ColorType type);
        Task OpenUrl(string url, bool newWindow = false);
        T QueryString<T>(string key, T defaultValue);
        Task Error(string title, string message);
        Task<FileUploadResponse> FileUpload(string title, string text, string allowedExtensions, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task DownloadFileBase64(string filename, string base64Content, string mime = "application/octet-stream");
        Task DownloadFile(string filename, string textContent, string mime = "application/octet-stream");
        Task DownloadFile(string filename, byte[] data, string mime = "application/octet-stream");
        Task DownloadFile(string filename, Stream stream, string mime = "application/octet-stream");
        Task<object> CreateEntity(Type type, bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null);
        Task<T> CreateEntity<T>(bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null);
        Task<BaseEntity> EditEntity(BaseEntity model, string fields = null, bool successPopup = true, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<object> Alert(string title, string text, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<AlertResponse> IconAlert(string title, string text, WebIcon icon, string button = "Ok", ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<DialogueResponse> IconDialogue(string title, string text, WebIcon icon, string ok = "Ok", string cancel = "Cancel", ColorType color = ColorType.Dark);
        Task<DialogueResponse> Dialogue(string title, string message, ColorType type, string affirm = "Ok", string cancel = "Cancel");
        Task<DBUser> CreateUser();
        Task<DialogueResponse> Dialogue(string title, string text, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<bool> DeleteEntity(BaseEntity entity);
        Task<object> EntityListing(Type type, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<object> EntityListing(Type type, BaseEntity parent, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<InputDialogueResponse> InputDialogue(string title, string text, string inputName, InputDialogueInputType type = InputDialogueInputType.Text, string placeholder = null, string defaultvalue = null, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<InputDialogueResponse> InputDialogue(InputDialogueModel model);
        Task<SelectionSheetResponse> SelectionSheet(string title, List<ListItem> buttons, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center, SelectionSheetDisplayMode mode = SelectionSheetDisplayMode.List);
        Task<ImagePickerResponse> ImagePicker(string title, List<ImagePickerItem> images, int maxImages = 1, string confirm = "Done", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<UserPickerResponse> UserPicker(string title, List<DBUser> users, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task UserInfo(DBUser user);
        Task<WizardResponse> Wizard(WizardModel wizard);
        Task<ScanDialogueResult> Scan(ScanDialogueModel model);
        Task<ScanDialogueResult> Scan(string title, string message, string cancel = "Cancel");
        Task UpdateUI(int delay);
        Task EntityDetails(BaseEntity entity, SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<bool> EntityActionStarted(Guid id);
        Task<bool> EntityActionEnded(Guid id);
        Task<RequestImageResponse> RequestImage(string title, string message, bool fromCamera = true, bool fromfile = true, string ok = "Confirm", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task<RequestImageResponse> RequestImage(RequestImageModel model);
        Task<RequestSignatureResponse> RequestSignature(RequestSignatureModel model);
        Task<RequestSignatureResponse> RequestSignature(string title, string message,  string ok = "Sign", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
        Task TableModal(TableModalModel model);
        Task TableModal(string title, string text, List<TableModalColumn> columns, List<Dictionary<string, string>> rows, string ok = "Ok", string cancel = "Close", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center);
    }

    public enum UserInteractionPlatform
    {
        Web,
        Mobile,
        Desktop
    }
}
