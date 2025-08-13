using MoltenCore.Logic.Entities;
using BlazorDownloadFile;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.JSInterop;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using MoltenCore.Web.UI.Components.Modals;
using MoltenCore.Web.UI.ViewModels;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UAParser;
using MoltenCore.Data.DTO;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.DTO.Interactions;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using MoltenCore.Web.UI.ViewModels.ModalStack;
using System.Security.Principal;
using MoltenCore.Web.UI.Components.Core;

namespace MoltenCore.Web.UI.Components
{
    public class BaseUIUtility : ComponentBase, IDisposable
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public static ConcurrentDictionary<string, BaseUIUtility> Instances { get; set; } = new ConcurrentDictionary<string, BaseUIUtility>();
        public BaseUIUtility()
        {
            lock (BaseComponent.locker)
            {
                BaseComponent.ActiveCount++;
            }

            Instances[Id] = this;
        }

        public void ProcessError(Exception ex)
        {

        }
        public void Dispose()
        {
            lock (BaseComponent.locker)
            {
                BaseComponent.ActiveCount--;
            }
            BaseUIUtility o = null;
            Instances.TryRemove(Id, out o);
        }
        public bool MobileDevice { get; set; }
        public BrowserState Browser { get; set; }
        public Action OnBrowserStateChanged { get; set; }
        public ModalStackHost ModalHost { get; set; }
        public class BrowserState
        {
            public string Href { get; set; }
            public string Title { get; set; }
            public BoostrapLayoutSize LayoutSize { get; set; }
            public string UserAgent { get; set; }

            public int WindowWidth { get; set; }
            public int WindowHeight { get; set; }
            public string Browser { get; set; }
            public string Device { get; set; }
            public string OS { get; set; }

            public int Clicks { get; set; }
            public int Scrolls { get; set; }
            public DateTime? LastClick { get; set; }
            public DateTime? LastScroll { get; set; }
            public DateTime? LastMove { get; set; }
            public string Id { get; set; }
        }

        public async void NotificationClicked(string id)
        {
            var gu = Guid.Parse(id);
            var notification = Session.GetModel(typeof(Notification).Name, gu) as Notification;
            await notification.GetHandler().Click(this.Parent, notification);
        }
        public async void Command(string id)
        {
            if (id == "uploadedDetailsFile" && Parent is DetailsViewComponent)
            {
                (Parent as DetailsViewComponent).ReloadTab();
            }
            if (id.StartsWith("edit-image::::"))
            {
                var split = id.Split(new String[] { "::::" }, StringSplitOptions.None);
                ImageEdited(new Guid(split[1]), split[2]);
            }
            if (id.StartsWith("moved:"))
            {
                var segs = id.Replace("moved:", "").Split(new String[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                DragDropped(segs[0], segs[1], int.Parse(segs[2]));
            }

        }
        public Action<string, string, int> DragDroppedHandler { get; set; }
        public Action<Guid, string> ImageEditHandler { get; set; }

        public void ImageEdited(Guid id, string data)
        {
            if (ImageEditHandler != null)
            {
                ImageEditHandler(id, data);
            }
        }
        public void DragDropped(string itemId, string destId, int index)
        {
            if (DragDroppedHandler != null)
            {
                DragDroppedHandler.Invoke(itemId, destId, index);
            }
        }
        public async void ReportClicked(string id)
        {
            try
            {
                var report = CoreLogic.Reports.ReportDefinitions.FirstOrDefault(f => f.Id == new Guid(id));
                await Parent.ShowLoading("Generating Report..");
                var context = report.ContextGenerator(Session);
                var data = await report.Generator(Session, context);
                await Parent.HideLoading();
                var reportData = await ModalHost.ShowForResult<byte[]>(new ReportModalStackItem(report, context, data, this.Parent));
                if (reportData != null)
                {
                    await this.Parent.DownloadFile(report.Name.Replace(" ", "_") + ".xls", reportData);
                }

            }
            catch { await Parent.Error("Error", "Failed to render report."); }
        }

        public void BrowserStateChanged(string state)
        {
            var parsed = Newtonsoft.Json.JsonConvert.DeserializeObject<BrowserState>(state);
            Session.UpdateUserRequestTime();
            if (parsed != null)
            {
                if (parsed.LastClick.HasValue)
                {
                    parsed.LastClick = parsed.LastClick.Value.ToLocalTime();
                }
                if (parsed.LastScroll.HasValue)
                {
                    parsed.LastScroll = parsed.LastScroll.Value.ToLocalTime();
                }
                if (parsed.LastMove.HasValue)
                {
                    parsed.LastMove = parsed.LastMove.Value.ToLocalTime();
                }
                Browser = parsed;
                var uaParser = Parser.GetDefault();
                var c = uaParser.Parse(Browser.UserAgent);
                Browser.Browser = c.UserAgent.Family;
                Browser.Device = c.Device.Family;
                Browser.OS = c.OS.Family;
                if (OnBrowserStateChanged != null)
                {
                    OnBrowserStateChanged();
                }
                MobileDevice = false;
                if (Browser.LayoutSize == BoostrapLayoutSize.sm) { MobileDevice = true; }
                if (Browser.LayoutSize == BoostrapLayoutSize.xs) { MobileDevice = true; }
            }
        }

        public string ID { get; set; } = Guid.NewGuid().ToString();

        private int RandomEnum(Type type)
        {
            var max = Enum.GetValues(type).Length;
            return MoltenCore.Utility.RandomUtility.Random.Next(0, max);
        }
        [Inject] public IHttpContextAccessor HttpContextAccessor { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
        protected override void OnInitialized()
        {
            base.OnInitialized();
            MobileDevice = false;
            if (HttpContextAccessor.HttpContext.Request.Cookies["layoutSize"] == "sm" || HttpContextAccessor.HttpContext.Request.Cookies["layoutSize"] == "xs")
            {
                MobileDevice = true;
            }
        }

        [Parameter]
        public BaseComponent Parent { get; set; }

        public SessionService Session => Parent.Session;

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
        }
    }
    public class BaseComponent : ComponentBase, IDisposable, IUserInteraction
    {
        public async Task ShowLoading(string text = "")
        {
            await JSRuntime.InvokeVoidAsync("showLoading", text);
        }

        public async Task HideLoading()
        {
            await JSRuntime.InvokeVoidAsync("hideLoading");
        }

        public Timer Timer { get; set; }

        public void StartTimer(double intervalSeconds)
        {
            if (Timer == null)
            {
                Timer = new Timer(TimeTickedInternal, null, TimeSpan.Zero, TimeSpan.FromSeconds(intervalSeconds));
            }
            else
            {
                Timer.Change(TimeSpan.Zero, TimeSpan.FromSeconds(intervalSeconds));
            }
        }

        private void TimeTickedInternal(object state)
        {
            InvokeAsync(async delegate
            {
                await TimerTicked();
            });
        }

        //window.onclick = function(){setTimeout(function(){ alert(window.location.href);}, 500);}
        public T QueryString<T>(string key, T defaultValue)
        {
            T val = defaultValue;
            var success = NavigationManager.TryGetQueryString<T>("tab", out val);
            return val;
        }

        public virtual async Task TimerTicked()
        {

        }

        public void StopTimer()
        {
            Timer?.Change(Timeout.Infinite, 0);
        }
        public static int ActiveCount { get; set; }
        public static object locker = new object();
        public BaseComponent() : base()
        {
            lock (locker)
            {
                ActiveCount++;
            }
        }
        public bool Dispoased;
        public virtual void Dispose()
        {
            var started = DateTime.Now;
            StopTimer();
            Timer = null;
            Dispoased = true;
            Task.Run(async delegate
            {
                await Task.Delay(10000);
                RealJS = null;
                if (_js != null)
                {
                    _js.Component = null;
                    _js = null;
                }
                Session = null;
                NavigationManager = null;
                Utility = null;
                BlazorDownloadFileService = null;
            });

            lock (locker)
            {
                ActiveCount--;
            }
            var ended = DateTime.Now;
            //Trace.WriteLine("Disposing of " + this.GetType().Name + " D:" + (ended - started).TotalSeconds);
        }

        [Inject] public IJSRuntime RealJS { get; set; }
        [Inject] public IHttpContextAccessor HttpContextAccessor { get; set; }

        private AbstractedJavaScriptRuntime _js;
        public AbstractedJavaScriptRuntime JSRuntime
        {
            get
            {
                if (_js != null) { return _js; }
                _js = new AbstractedJavaScriptRuntime() { Component = this };
                return _js;
            }
        }


        public class AbstractedJavaScriptRuntime : IJSRuntime
        {
            public BaseComponent Component { get; set; }
            public async ValueTask<TValue> InvokeAsync<TValue>(string identifier, object[] args)
            {
                TValue result = default(TValue);
                await Component.InvokeAsync(async delegate
                {
                    if (Component?.RealJS != null)
                    {
                        result = await Component.RealJS.InvokeAsync<TValue>(identifier, args);
                    }
                });
                return result;
            }
            public async ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object[] args)
            {
                TValue result = default(TValue);
                await Component.InvokeAsync(async delegate
                {
                    result = await Component.RealJS.InvokeAsync<TValue>(identifier, cancellationToken, args);
                });
                return result;
            }
        }

        [Inject] public SessionService Session { get; set; } = default!;
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IBlazorDownloadFileService BlazorDownloadFileService { get; set; }

        [CascadingParameter] public UIUtilityComponent Utility { get; set; }

        [Parameter]
        public string ControllerViewName { get; set; }

        [Parameter]
        public string ControllerViewGroup { get; set; }

        [Parameter]
        public string ControllerViewId { get; set; }

        public bool HasLoaded { get; set; }
        public bool RequiresSecondaryDrawAfterLoad { get; set; }

        ISessionService IUserInteraction.Session => Session;

        public UserInteractionPlatform Platform => UserInteractionPlatform.Web;

        public async Task OpenUrl(string url, bool newWindow = false)
        {
            await JSRuntime.InvokeVoidAsync("redirect", url);
        }

        protected override void OnAfterRender(bool firstRender)
        {
            var comtype = this.GetType();
            base.OnAfterRender(firstRender);
            if (!HasLoaded)
            {
                HasLoaded = true;
                if (RequiresSecondaryDrawAfterLoad)
                {
                    UpdateUI();
                }
            }
            //var d = new Diagnostics();
        }

        public async Task Redirect(string url)
        {
            await JSRuntime.InvokeVoidAsync("redirect", url);
        }

        public async Task UpdateUI(int delay = 1)
        {
            var started = DateTime.Now;
            if (!Dispoased)
            {
                try
                {
                    StateHasChanged();
                    await Task.Delay(delay);
                    if (JSRuntime == null) { return; }
                    Task.Run(async delegate { await JSRuntime.InvokeVoidAsync("contentChanged", null); });

                }
                catch (Exception e)
                {
                    InvokeAsync(delegate { UpdateUI(delay); });
                }
            }
            var ended = DateTime.Now;
            Trace.WriteLine((Session?.CurrentUser?.DisplayName ?? "Unknown User") + " - Updated UI  of " + this.GetType().Name + " ms:" + ((int)(ended - started).TotalMilliseconds));
        }

        public async Task Lightbox(string src)
        {
            await JSRuntime.InvokeVoidAsync("lightbox", src);
        }

        public async Task LightboxText(string text)
        {
            await JSRuntime.InvokeVoidAsync("lightboxText", text);
        }

        public async Task LightboxMp4(string mp4WebPath)
        {
            await JSRuntime.InvokeVoidAsync("lightboxMp4", mp4WebPath);
        }

        public async Task LightboxMp3(string mp4WebPath)
        {
            await JSRuntime.InvokeVoidAsync("lightboxMp3", mp4WebPath);
        }

        public async Task LightboxHtml(string html)
        {
            await JSRuntime.InvokeVoidAsync("lightboxHtml", html);
        }


        public async Task DownloadFileBase64(string filename, string base64Content, string mime = "application/octet-stream")
        {
            await BlazorDownloadFileService.DownloadFile(filename, base64Content, mime);
        }

        public async Task DownloadFile(string filename, string textContent, string mime = "application/octet-stream")
        {
            await BlazorDownloadFileService.DownloadFileFromText(filename, textContent, mime);
        }

        public async Task DownloadFile(string filename, byte[] data, string mime = "application/octet-stream")
        {
            await BlazorDownloadFileService.DownloadFile(filename, data, mime);
        }

        public async Task DownloadFile(string filename, Stream stream, string mime = "application/octet-stream")
        {
            await BlazorDownloadFileService.DownloadFile(filename, stream, mime);
        }

        public async Task<string> GetHTML()
        {
            return await JSRuntime.InvokeAsync<string>("getHtml");
        }

        public async Task<string> GetScreenshot()
        {
            return await JSRuntime.InvokeAsync<string>("screenshot");
        }

        public async Task<string> GetScreenshotForElement(string id)
        {
            return await JSRuntime.InvokeAsync<string>("screenshotElementWithId", id);
        }

        public async Task DownloadScreenshotForElement(string id, string filename)
        {
            await JSRuntime.InvokeVoidAsync("saveElementScreenshot", id, filename);
        }

        public async Task PrintHtml(string html)
        {
            await JSRuntime.InvokeAsync<bool>("printHtml", new object[] { html });
        }



        public async Task<DialogueResponse> Dialogue(string title, string message, ColorType type, string affirm = "Ok", string cancel = "Cancel")
        {
            var color = ColorType.Danger;
            WebIcon icon = WebIcon.Duotone.ExclamationTriangle;
            if (type == ColorType.Danger)
            {
                icon = WebIcon.Duotone.ExclamationTriangle;
                color = ColorType.Danger;
            }
            if (type == ColorType.Success)
            {
                icon = WebIcon.Duotone.CheckCircle;
                color = ColorType.Success;
            }
            if (type == ColorType.Info)
            {
                icon = WebIcon.Duotone.InfoCircle;
                color = ColorType.Info;
            }
            if (type == ColorType.Dark)
            {
                icon = WebIcon.Duotone.QuestionCircle;
                color = ColorType.Dark;
            }
            if (type == ColorType.Warning)
            {
                icon = WebIcon.Duotone.ExclamationTriangle;
                color = ColorType.Warning;
            }
            var resp = await Utility.IconDialogue(title, message, icon, affirm, cancel, color);
            return resp;
        }


        public async Task Toast(string title, string message, string onclick, string url = null, WebIcon icon = null, string actionTitle = "View Details", int duration = 7000, ColorType color = ColorType.Success)
        {
            if (icon == null) { icon = WebIcon.Duotone.bell; }
            if (message.Length > 120) { message = message.Substring(0, 119) + "..."; }
            await JSRuntime.InvokeAsync<bool>("showToast", new object[] {
                title,
                message,
                url,
                actionTitle,
                 duration,
                 color,
                 icon.CssClass,
                 onclick
            });
        }

        public async Task Sound(string webPath)
        {
            await JSRuntime.InvokeAsync<bool>("playSound", webPath);
        }

        public async Task Sound(Sounds sound)
        {
            var url = "";
            switch (sound)
            {
                case Sounds.MessageAlert:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop1.mp3";
                    break;
                case Sounds.NotificationAlert:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop2.wav";
                    break;
                case Sounds.Pop1:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop1.mp3";
                    break;
                case Sounds.Pop2:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop2.wav";
                    break;
                case Sounds.Pop3:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop3.wav";
                    break;
                case Sounds.Pop4:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop4.wav";
                    break;
                case Sounds.Pop5:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop5.wav";
                    break;
                case Sounds.Pop6:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop6.wav";
                    break;
                case Sounds.Pop7:
                    url = "/_content/MoltenCore.Web.UI/assets/sound/pop7.wav";
                    break;
            }
            await Sound(url);
        }

        public enum Sounds
        {
            MessageAlert,
            NotificationAlert,
            Pop1,
            Pop2,
            Pop3,
            Pop4,
            Pop5,
            Pop6,
            Pop7,
        }

        public async Task Alert(string title, string message, ColorType type)
        {
            var color = ColorType.Warning;
            WebIcon icon = WebIcon.Duotone.ExclamationTriangle;
            if (type == ColorType.Danger)
            {
                icon = WebIcon.Duotone.ExclamationTriangle;
                color = ColorType.Danger;
            }
            if (type == ColorType.Success)
            {
                icon = WebIcon.Duotone.CheckCircle;
                color = ColorType.Success;
            }
            if (type == ColorType.Info)
            {
                icon = WebIcon.Duotone.InfoCircle;
                color = ColorType.Info;
            }
            if (type == ColorType.Dark)
            {
                icon = WebIcon.Duotone.QuestionCircle;
                color = ColorType.Dark;
            }
            if (type == ColorType.Warning)
            {
                icon = WebIcon.Duotone.ExclamationTriangle;
                color = ColorType.Warning;
            }
            await Utility.IconAlert(title, message, icon, "Ok", color);
        }

        public async Task Error(string title, string message)
        {
            await Alert(title, message, ColorType.Danger);
        }

        public async Task<object> CreateEntity(Type type, bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null)
        {
            return await this.Utility.CreateEntity(type, offerRedirect, successAlert, parent);
        }

        public async Task<T> CreateEntity<T>(bool offerRedirect = false, bool successAlert = false, BaseEntity parent = null)
        {
            return await this.Utility.CreateEntity<T>(offerRedirect, successAlert, parent);
        }

        public async Task TwoFactorSettings()
        {
            await this.Utility.TwoFactorSettings();
        }

        public async Task<BaseEntity> EditEntity(BaseEntity model, string fields = null, bool successPopup = true, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.EditEntity(model, fields, successPopup, color, location);
        }

        public async Task<object> Alert(string title, string text, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.Alert(title, text, button, size, color, location);
        }

        public async Task<FileUploadResponse> FileUpload(string title, string text, string allowedExtensions, string button = "Ok", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.UploadFile(title, text, allowedExtensions, button, size, color, location) as FileUploadResponse;
        }

        public async Task EntityDetails(BaseEntity entity, SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            await this.Utility.EntityDetails(entity, size, color, location);
        }

        public async Task<AlertResponse> IconAlert(string title, string text, WebIcon icon, string button = "Ok", ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.IconAlert(title, text, icon, button, color, location);
        }

        public async Task<DialogueResponse> IconDialogue(string title, string text, WebIcon icon, string ok = "Ok", string cancel = "Cancel", ColorType color = ColorType.Dark)
        {
            return await this.Utility.IconDialogue(title, text, icon, ok, cancel, color);
        }

        public async Task<DBUser> CreateUser()
        {
            return await this.Utility.CreateUser();
        }

        public async Task<DialogueResponse> Dialogue(string title, string text, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.Dialogue(title, text, ok, cancel, size, color, location);
        }

        public async Task<bool> DeleteEntity(BaseEntity entity)
        {
            return await this.Utility.DeleteEntity(entity);
        }

        public async Task<object> EntityListing(Type type, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.EntityListing(type, color, location);
        }

        public async Task<object> EntityListing(Type type, BaseEntity parent, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.EntityListing(type, parent, color, location);
        }

        public async Task<object> ImageEditor(ImageAttachment image)
        {
            return await this.Utility.ImageEditor(image);
        }

        public async Task<InputDialogueResponse> InputDialogue(string title, string text, string inputName, InputDialogueInputType type = InputDialogueInputType.Text, string placeholder = null, string defaultvalue = null, string ok = "Ok", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.InputDialogue(title, text, inputName, type, placeholder, defaultvalue, ok, cancel, size, color, location);
        }

        public async Task<InputDialogueResponse> InputDialogue(InputDialogueModel model)
        {
            return await this.Utility.InputDialogue(model);
        }

        public async Task<SelectionSheetResponse> SelectionSheet(string title, List<ListItem> buttons, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center, SelectionSheetDisplayMode mode = SelectionSheetDisplayMode.List)
        {
            return await this.Utility.SelectionSheet(title, buttons, cancel, size, color, location, mode);
        }

        public async Task<ImagePickerResponse> ImagePicker(string title, List<ImagePickerItem> images, int maxImages = 1, string confirm = "Done", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.ImagePicker(title, images, maxImages, confirm, cancel, size, color, location);
        }

        public async Task<UserPickerResponse> UserPicker(string title, List<DBUser> users, string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await this.Utility.UserPicker(title, users, cancel, size, color, location);
        }

        public async Task UserInfo(DBUser user)
        {
            await this.Utility.UserInfo(user);
        }

        public async Task<WizardResponse> Wizard(WizardModel wizard)
        {
            return await this.Utility.Wizard(wizard);
        }


        public async Task<bool> EntityActionStarted(Guid id)
        {
            return true;
        }

        public async Task<bool> EntityActionEnded(Guid id)
        {
            return true;
        }

        public async Task<ScanDialogueResult> Scan(ScanDialogueModel model)
        {
            return await this.Utility.Scan(model);
        }

        public async Task<ScanDialogueResult> Scan(string title, string message, string cancel = "Cancel")
        {
            return await Scan(new ScanDialogueModel() { Title = title, Text = message, Cancel = cancel });
        }

        public async Task<RequestImageResponse> RequestImage(string title, string message, bool fromCamera = true, bool fromfile = true, string ok = "Confirm", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await RequestImage(new RequestImageModel() { Cancel = cancel, Ok = ok, Size = size, Color = color, Location = location, Title = title, Text = message, AllowCamera = fromCamera, AllowSavedImage = fromfile });
        }

        public async Task<RequestImageResponse> RequestImage(RequestImageModel model)
        {
            return await this.Utility.RequestImage(model);
        }

        public async Task<RequestSignatureResponse> RequestSignature(RequestSignatureModel model)
        {
            return await this.Utility.RequestSignature(model);
        }

        public async Task<RequestSignatureResponse> RequestSignature(string title, string message, string ok = "Sign", string cancel = "Cancel", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center)
        {
            return await RequestSignature(new RequestSignatureModel() { Cancel = cancel, Ok = ok, Size = size, Color = color, Location = location, Title = title, Text = message });
        }

        public async Task EntityPhotos(string id, string type)
        {
            await Utility.ModalHost.ShowForResult<object>(new PhotosModalStackItem(id, type));
        }

        public async Task EntityPeople(string id, string type)
        {
            await Utility.ModalHost.ShowForResult<object>(new PeopleModalStackItem(id, type));
        }

        public async Task EntityAttachments(string id, string type)
        {
            await Utility.ModalHost.ShowForResult<object>(new AttachmentsModalStackItem(id, type));
        }

        public async Task EntityComments(string id, string type)
        {
            var ret = await Utility.ModalHost.ShowForResult<bool>(new CommentsModalStackItem(id, type));
            if (ret)
            {
                await EntityDetails(Session.GetModel(type, new Guid(id)));
            }
        }

        public async Task EntityNotes(string id, string type)
        {
            await Utility.ModalHost.ShowForResult<ModalConfirmResult>(new NotesModalStackItem(id, type));
        }
        public async Task TableModal(TableModalModel model)
        {
             await Utility.ModalHost.ShowForResult<object>(new TableModalStackItem(model));
        }

        public async Task TableModal(string title, string text,List<TableModalColumn> columns, List<Dictionary<string, string>> rows,string ok = "Ok",string cancel = "Close", SizeType size = SizeType.Default,ColorType color = ColorType.Dark,LocationType location = LocationType.Center)
        {
            var model = new TableModalModel
            {
                Title = title,
                Text = text,
                Columns = columns,
                Rows = rows,
                Cancel = cancel,
                Size = size,
                Color = color,
                Location = location
            };

            await Utility.ModalHost.ShowForResult<object>(new TableModalStackItem(model));
        }
    }
}
