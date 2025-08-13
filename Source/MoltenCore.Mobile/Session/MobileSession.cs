using MoltenCore.Mobile.UI.Views;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.DTO.Geo;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO.Mobile.Analytics;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.Data;
using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Network.Hubs;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.UI;
using Newtonsoft.Json;
using Plugin.Media;
using Plugin.PushNotification;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using static Xamarin.Essentials.Permissions;

namespace MoltenCore.Mobile.Session
{
    public static class ExtensionMethods
    {
        public static async Task<object> InvokeAsync(this MethodInfo @this, object obj, params object[] parameters)
        {
            var task = (Task)@this.Invoke(obj, parameters);
            await task.ConfigureAwait(false);
            var resultProperty = task.GetType().GetProperty("Result");
            return resultProperty.GetValue(task);
        }
    }
    public class MobileSession
    {
        public MobileSession()
        {
            
        }
        public static DateTime Launched = DateTime.Now;
        public string Ip { get; set; }
        [JsonIgnore]
        public bool InBackground { get; private set; }
        [JsonIgnore]
        public BasePage CurrentPage { get; private set; }
        public long Launches { get; set; }

        public async Task<CanLoginResponse> GetTenants(string username)
        {
            try
            {
                var client = new AuthenticationClient();
                Log("Grabbing list of available tenants for : " + username);
                var response = await client.CanLogin(new MoltenCore.Data.DTO.Authentication.CanLoginModel() { Username = username });
                Log("Tenants Result : " + response.Success.ToString());
                if (response.Success) { LastUser = username; await Save(); }
                return response;
            }
            catch(Exception e)
            {
                Log("Tenants Result ERROR : " + e.Message);
                return null;
            }
        }

        public long Touches { get; set; }
        public long PageHits { get; set; }
        public long SessionSize { get; set; }
        public DateTime Installed { get; set; } = DateTime.Now;
        public DateTime LastTouch { get; set; } = DateTime.Now;
        public string DeviceId { get; set; } = Guid.NewGuid().ToString();
        public string Username { get; set; }
        public string Password { get; set; }
        public MobileSettings Settings { get; set; } = new MobileSettings();
        public TokenResponse Token { get; set; }
        public string PushNotificationToken { get; set; }
        public DateTime? PushNotificationTokenUpdated { get; set; }
        public LatLng LastKnownLocation { get; set; }

        public class ImageResult
        {
            public string Path { get; set; }
            public bool Success => Path != null;
            public byte[] Bytes()
            {
                return System.IO.File.ReadAllBytes(Path);
            }

            public string ToBase64()
            {
                return Convert.ToBase64String(Bytes());
            }
        }
        public async Task<ImageResult> GetImage(string title, bool allowExisting = true, bool allowCamera = true, bool askToSave = true, bool allowCropping = false, bool backCamera = true, int maxDimension = 1500, int compressionquality = 80)
        {
            await CrossMedia.Current.Initialize();
            var answer = "";
            
            if(allowExisting && allowCamera)
            {
                answer = await CurrentPage.SelectionSheet(title, new string[] { "From Photos", "Use Camera" });
            }
            else
            {
                answer = "Use Camera";
                if(allowExisting)
                {
                    answer = "From Photos";
                }
            }
            
            try
            {
                if (answer == "From Photos")
                {
                    var file = await CrossMedia.Current.PickPhotoAsync(new Plugin.Media.Abstractions.PickMediaOptions
                    {
                        CompressionQuality = compressionquality,
                        RotateImage = true,
                        SaveMetaData = true,
                        MaxWidthHeight = maxDimension,
                        PhotoSize = Plugin.Media.Abstractions.PhotoSize.MaxWidthHeight,
                        ModalPresentationStyle = Plugin.Media.Abstractions.MediaPickerModalPresentationStyle.OverFullScreen
                    });
                    return new ImageResult() { Path = file.Path };
                }
                if (answer == "Use Camera")
                {
                    var album = false;
                    if(askToSave)
                    {
                        var local = await CurrentPage.SelectionSheet("Save a Copy?", new string[] { "Yes", "No" });
                        if (local == "Yes") { album = true; }
                    }
                    var cam = Plugin.Media.Abstractions.CameraDevice.Rear;
                    if (!backCamera) { cam = Plugin.Media.Abstractions.CameraDevice.Front; }
                    var file = await CrossMedia.Current.TakePhotoAsync(new Plugin.Media.Abstractions.StoreCameraMediaOptions
                    {
                        SaveToAlbum = album,
                        CompressionQuality = compressionquality,
                        SaveMetaData = true,
                        MaxWidthHeight = maxDimension,
                        PhotoSize = Plugin.Media.Abstractions.PhotoSize.MaxWidthHeight,
                        DefaultCamera = cam,
                        AllowCropping = allowCropping,
                        ModalPresentationStyle = Plugin.Media.Abstractions.MediaPickerModalPresentationStyle.OverFullScreen
                    });
                    return new ImageResult() { Path = file.Path };
                }
            }
            catch(Exception e) 
            { 
            
            }
            return null;
        }

        internal async Task<bool> AttemptToReAuthenticate()
        {
            if(CurrentPage != null)
            {
                if(LastUser != null & LastPassword != null)
                {
                    return await Login(LastUser, LastPassword);
                }
                else if(LastUser != null)
                {
                    var password = await CurrentPage.RequestPassword();
                    return await Login(LastUser, password);
                }
            }
            return false;
        }

        public DateTime? LastLocationUpdate { get; set; }
        public CurrentUser Me { get; set; }
        public async Task<LatLng> GetLocation(bool returnOld = true)
        {
            try
            {
                Log("Attempting to get Location");
                bool has = true;
                var always = await HasPermission(MobilePermissionTypes.LocationAlways);
                var inuse = await HasPermission(MobilePermissionTypes.LocationWhenInUse);
                if(!always && !inuse)
                {
                   has = await RequestPermission(MobilePermissionTypes.LocationWhenInUse);
                }

                if(has)
                {
                    var location = await Geolocation.GetLocationAsync();
                    if(location != null)
                    {
                        LastKnownLocation = new LatLng(location.Latitude, location.Longitude);
                        LastLocationUpdate = DateTime.Now;
                        Log("Location Updated : Lat:" + LastKnownLocation.Latitude + " Lon:" + LastKnownLocation.Longitude);
                        await Save();
                        return LastKnownLocation;
                    }
                }
            }
            catch(Exception e)
            {

            }
            if (returnOld) { return LastKnownLocation; }
            return null;
        }

        public void PushTokenChanged(string token)
        {
            if(token != null)
            {
                PushNotificationToken = token;
                PushNotificationTokenUpdated = DateTime.Now;
            }
        }

        [JsonIgnore]
        public bool HasToken
        {
            get { return Token != null; }
        }

        [JsonIgnore]
        public bool IsLoggedIn
        {
            get { return HasToken && !Token.Expired; }
        }
        [JsonIgnore]
        private bool IsDebugBuild
        {
            get {
            #if DEBUG
                return true;
            #else
               return false;
            #endif
            }
        }

        [JsonIgnore]
        public bool CanLogin
        {
            get { return Username != null && Password != null; }
        }

        public async Task<bool> Login(string username, string password, string tenant = null, bool save = true)
        {
            var client = new AuthenticationClient();
            Log("Attempting Login : " +username);
            var response = await client.Login(new MoltenCore.Data.DTO.Authentication.LoginModel() { Username = username, Password = password, Tenant = tenant });
            Log("Login Result : " + response.Success.ToString());
            if (response.Success) { LastUser = username; LastTennant = tenant;  await Save(); }
            if (save) { LastPassword = password; await Save(); }
            return response.Success;
        }

        private Type PermissionFromEnum(MobilePermissionTypes type)
        {
            switch (type)
            {
                case MobilePermissionTypes.StorageWrite:
                    return typeof(Permissions.StorageWrite);
                case MobilePermissionTypes.StorageRead:
                    return typeof(Permissions.StorageRead);
                case MobilePermissionTypes.Speech:
                    return typeof(Permissions.Speech);
                case MobilePermissionTypes.Sms:
                    return typeof(Permissions.Sms);
                case MobilePermissionTypes.Sensors:
                    return typeof(Permissions.Sensors);
                case MobilePermissionTypes.Reminders:
                    return typeof(Permissions.Reminders);
                case MobilePermissionTypes.Photos:
                    return typeof(Permissions.Photos);
                case MobilePermissionTypes.Phone:
                    return typeof(Permissions.Phone);
                case MobilePermissionTypes.NetworkState:
                    return typeof(Permissions.NetworkState);
                case MobilePermissionTypes.Microphone:
                    return typeof(Permissions.Microphone);
                case MobilePermissionTypes.Media:
                    return typeof(Permissions.Media);
                case MobilePermissionTypes.Maps:
                    return typeof(Permissions.Maps);
                case MobilePermissionTypes.LocationAlways:
                    return typeof(Permissions.LocationAlways);
                case MobilePermissionTypes.LocationWhenInUse:
                    return typeof(Permissions.LocationWhenInUse);
                case MobilePermissionTypes.LaunchApp:
                    return typeof(Permissions.LaunchApp);
                case MobilePermissionTypes.Flashlight:
                    return typeof(Permissions.Flashlight);
                case MobilePermissionTypes.ContactsWrite:
                    return typeof(Permissions.ContactsWrite);
                case MobilePermissionTypes.ContactsRead:
                    return typeof(Permissions.ContactsRead);
                case MobilePermissionTypes.Camera:
                    return typeof(Permissions.Camera);
                case MobilePermissionTypes.CalendarWrite:
                    return typeof(Permissions.CalendarWrite);
                case MobilePermissionTypes.CalendarRead:
                    return typeof(Permissions.CalendarRead);
                case MobilePermissionTypes.Battery:
                    return typeof(Permissions.Battery);
                case MobilePermissionTypes.Vibrate:
                    return typeof(Permissions.Vibrate);
            }
            return null;
        }

        private List<MobilePermissionTypes> _perms;
        public async Task<List<MobilePermissionTypes>> Permissions()
        {
            if (_perms != null) { return _perms; }
            var ret = new List<MobilePermissionTypes>();
            foreach(var item in Enum.GetValues(typeof(MobilePermissionTypes)))
            {
                var a = await HasPermission((MobilePermissionTypes)item);
                if(a)
                {
                    ret.Add((MobilePermissionTypes)item);
                }
            }
            _perms = ret;
            return ret;
        }
        public async Task<bool> HasPermission(MobilePermissionTypes permission)
        {
            try
            {
                Log("Checking Permission : " + permission.ToString());
                var pType = PermissionFromEnum(permission);
                var check = typeof(Permissions).GetMethod("CheckStatusAsync");
                check = check.MakeGenericMethod(new Type[] { pType });
                var result = await check.InvokeAsync(null, null);
                var ret = ((PermissionStatus)result) == PermissionStatus.Granted;
                Log("Permission : " + permission.ToString() + " == TRUE");
                return ret;

            }
            catch (Exception e)
            {
                Log("Crashed Checking Permission : " + permission.ToString() + " : " + e.Message);
                var x = "";
            }
            Log("Permission : " + permission.ToString() + " == FALSE");
            return false;
        }

        public void Log(string message)
        {
            if (!Settings.EnableLogging) { return; }
            var prefix = "";
            if(IsLoggedIn)
            {
                prefix = Username + " > ";
            }
            MobileLogger.Log(prefix + message);
            if(Settings.EnableRemoteLogging)
            {
                var cl = new SessionClient();
                cl.Log(message);
            }
        }

        public async Task<bool> RequestPermission(MobilePermissionTypes permission)
        {
            try
            {
                Log("Request Permission : " + permission.ToString());
                var pType = PermissionFromEnum(permission);
                var check = typeof(Permissions).GetMethod("RequestAsync");
                check = check.MakeGenericMethod(new Type[] { pType });
                var result = await check.InvokeAsync(null, null);
                _perms = null;
                return ((PermissionStatus)result) == PermissionStatus.Granted;

            }
            catch (Exception e)
            {
                var x = "";
            }
            _perms = null;
            return false;
        }


        public async Task<bool> RefreshToken()
        {
            if(CanLogin)
            {
                Log("Refreshing Token");
            }
            return false;
        }

        MobileDeviceInfo _device;
        public MobileDeviceInfo DeviceInfo()
        {
            if (_device != null) { return _device; }
            if (MockPlatform)
            {
                return new MobileDeviceInfo()
                {
                    DeviceId = MobileSession.Current.DeviceId,
                    DeviceIdiom = "Desktop",
                    DeviceManufacturer = "Molten Mouse",
                    DeviceModel = "PC",
                    DevicePlatform = "Windows",
                    DeviceType = "PC",
                    DisplayDensity = "255",
                    DisplayHeight = "1024",
                    DisplayWidth = "1024",
                    OSVersion = "10"
                };
            }
            _device = new MobileDeviceInfo()
            {
                DisplayDensity = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo.Density.ToString(),
                DisplayHeight = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo.Height.ToString(),
                DisplayWidth = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo.Width.ToString(),

                DevicePlatform = Xamarin.Essentials.DeviceInfo.Platform.ToString(),
                DeviceIdiom = Xamarin.Essentials.DeviceInfo.Idiom.ToString(),
                DeviceType = Xamarin.Essentials.DeviceInfo.DeviceType.ToString(),
                DeviceManufacturer = Xamarin.Essentials.DeviceInfo.Manufacturer ?? "Unknown",
                DeviceModel = Xamarin.Essentials.DeviceInfo.Model ?? "Unknown",
                OSVersion = Xamarin.Essentials.DeviceInfo.VersionString.ToString(),
                DeviceId = MobileSession.Current.DeviceId
            };
            return _device;
        }

        public bool MockPlatform
        {
            get
            {
                return (Xamarin.Essentials.DeviceInfo.Platform == Xamarin.Essentials.DevicePlatform.Unknown);
            }
        }

        MobileAppInfo _app;
        public MobileAppInfo AppInfo()
        {
            if (_app != null) { return _app; }
            if (MockPlatform)
            {
                return new MobileAppInfo()
                {
                    AppBuild = "1000",
                    AppPackage = Process.GetCurrentProcess().ProcessName,
                    AppVersion = "1.0",
                    BuildHistory = new List<string>(),
                    DebugBuild = IsDebugBuild,
                    Installed = Installed,
                    Launched = Launched,
                    VersionHistory = new List<string>(),
                    IsFirstLaunchForCurrentBuild = false,
                    IsFirstLaunchForCurrentVersion = false,
                    XamarinApp = Process.GetCurrentProcess().ProcessName,
                    IsFirstLaunchEver = false
                };
            }
            _app = new MobileAppInfo()
            {
                AppVersion = Xamarin.Essentials.AppInfo.VersionString,
                AppBuild = Xamarin.Essentials.AppInfo.BuildString,
                AppPackage = Xamarin.Essentials.AppInfo.PackageName,
                XamarinApp = AppName,
                DebugBuild = IsDebugBuild,
                BuildHistory = Xamarin.Essentials.VersionTracking.BuildHistory.ToList(),
                VersionHistory = Xamarin.Essentials.VersionTracking.VersionHistory.ToList(),
                IsFirstLaunchEver = Xamarin.Essentials.VersionTracking.IsFirstLaunchEver,
                IsFirstLaunchForCurrentBuild = Xamarin.Essentials.VersionTracking.IsFirstLaunchForCurrentBuild,
                IsFirstLaunchForCurrentVersion = Xamarin.Essentials.VersionTracking.IsFirstLaunchForCurrentVersion,
                Installed = Installed,
                Launched = Launched
            };
            return _app;
        }

        public static class Interactions
        {
            public static async Task<AlertResponse> Alert(AlertModel model)
            {
                await MobileSession.Current.CurrentPage?.Alert(model.Title, model.Text, model.Button);
                return new AlertResponse(true);
            }

            internal static async Task<bool> ClearLog()
            {
                MobileLogger.ClearLog();
                return true;
            }

            internal static async Task<DialogueResponse> Dialogue(DialogueModel model)
            {
                var result = false;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    result = await BasePage.CurrentPage.Dialogue(model.Title, model.Text, model.Ok, model.Cancel);
                });
                return new DialogueResponse(result);
            }

            internal static async Task<GetFileResponse> GetFile(GetFileModel model)
            {
                try
                {
                    if (System.IO.File.Exists(model.Path))
                    {
                        var bytes = System.IO.File.ReadAllBytes(model.Path);
                        return new GetFileResponse() { Content = bytes };
                    }
                    else
                    {
                        return new GetFileResponse() { Content = new byte[] { } };
                    }
                }
                catch(Exception e)
                {
                    return new GetFileResponse() { Error = e };
                }
            }

            internal static async Task<SaveFileResponse> SaveFile(SaveFileModel model)
            {
                try
                {
                    System.IO.Directory.CreateDirectory(model.Directory);
                    System.IO.File.WriteAllBytes(model.Directory + model.Filename, model.Content);
                    return new SaveFileResponse() { Success = true };
                }
                catch(Exception e)
                {
                    return new SaveFileResponse() { Error = e };
                }
            }

            internal static async Task<GetFolderResponse> GetFolder(GetFolderModel model)
            {
                try
                {
                    var files = System.IO.Directory.EnumerateFiles(model.Path ?? Xamarin.Essentials.FileSystem.AppDataDirectory);
                    var folders = System.IO.Directory.EnumerateDirectories(model.Path ?? Xamarin.Essentials.FileSystem.AppDataDirectory);
                    var ret = new MobileFileSystemEntry();
                    ret.Path = Xamarin.Essentials.FileSystem.AppDataDirectory;
                    ret.Folder = true;
                    foreach (var item in files)
                    {
                        var info = new System.IO.FileInfo(item);
                        ret.Contents.Add(new MobileFileSystemEntry() { Path = item, Created = info.CreationTime, Updated = info.LastWriteTime, Accessed = info.LastAccessTime, SizeKB = info.Length });
                    }
                    foreach (var item in folders)
                    {
                        var info = new System.IO.DirectoryInfo(item);
                        ret.Contents.Add(new MobileFileSystemEntry() { Path = item, Created = info.CreationTime, Updated = info.LastWriteTime, Accessed = info.LastAccessTime, Folder = true });
                    }
                    return new GetFolderResponse() {  Contents  = ret};
                }
                catch (Exception e)             
                {
                    return new GetFolderResponse() { Error = e };
                }
            }

            internal static async Task<InputDialogueResponse> InputDialogue(InputDialogueModel model)
            {
                InputDialogueResponse result = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    result = await BasePage.CurrentPage.InputDialogue(model);
                });
                return result ?? new InputDialogueResponse(false);
            }

            internal static async Task<bool> KillApp(KillAppModel model)
            {
                if (model.Warn)
                {
                    await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                    {
                        if (BasePage.CurrentPage != null)
                        {
                            await BasePage.CurrentPage.Alert(model.Title, model.Message, model.Button);
                        }
                    });
                }
                Task.Run(async delegate {
                    await Task.Delay(2000);
                    System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
                });
                return true;
            }

            internal static async Task<bool> Login(MoltenCore.Data.DTO.Interactions.LoginModel model)
            {
                var login = await MobileSession.Current.Login(model.Username, model.Password);
                return login;
            }

            internal static async Task<bool> Logout()
            {
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    await BasePage.CurrentPage.Alert("Logged Out", "You are being logged out.", "Ok");
                    await MobileSession.Current.Logout();
                });
                return true;
            }

            internal static async Task<bool> OpenUrl(OpenUrlModel model)
            {
                var result = false;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    if (model.Ask)
                    {
                        result = await BasePage.CurrentPage.Dialogue(model.Title, model.Message, model.Accept, model.Reject);
                        if (result)
                        {
                            result = await GoToUrl(model.Url);
                        }
                    }
                    else if (model.Tell)
                    {
                        await BasePage.CurrentPage.Alert(model.Title, model.Message, model.Accept);
                        result = await GoToUrl(model.Url);
                    }
                    else
                    {
                        result = await GoToUrl(model.Url);
                    }
                });
                return result;
            }

            public static async Task<bool> GoToUrl(string url)
            {

                if(url.ToLower().Contains("/core/") && url.ToLower().Contains("/details/"))
                {
                    var id = url.Split('/').Last().Split('?').First();
                    var type = url.Split(new string[] { "/core/" }, StringSplitOptions.None).Last().Split(new string[] { "/details/" }, StringSplitOptions.None).First();
                    await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                    {
                        var page = new DetailsPage(id, type);
                        var done = await page.Populate();
                        if (Current.CurrentPage is CommandPickerPage) { await BasePage.CurrentPage.Navigation.PopModalAsync(); }
                        await BasePage.CurrentPage.Navigation.PushAsync(page);
                    });
                }
                else
                {
                    await Xamarin.Essentials.Browser.OpenAsync(url);
                }
                return true;
            }

            internal static async Task<bool> PopNavigation(PopNavigationModel model)
            {
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    if (model.Modal)
                    {
                        await BasePage.CurrentPage.Navigation.PopModalAsync();
                    }
                    else
                    {
                        if (model.ToRoot)
                        {
                            await BasePage.CurrentPage.Navigation.PopToRootAsync();
                        }
                        else
                        {
                            await BasePage.CurrentPage.Navigation.PopAsync();
                        }
                    }
                });
                return true;
            }

            internal static async Task<bool> PushNavigation(PushNavigationModel model)
            {
                var ret = false;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    var type = Type.GetType(model.PageType);
                    if (type != null)
                    {
                        var instance = Activator.CreateInstance(type);
                        if (!model.Modal)
                        {
                            await BasePage.CurrentPage.Navigation.PushAsync(instance as Page);
                        }
                        else
                        {
                            await BasePage.CurrentPage.Navigation.PushModalAsync(instance as Page);
                        }
                        ret = true;
                    }
                });
                return ret;
            }

            internal static async Task<string> RequestLog(RequestLogModel model)
            {
                var log = MobileLogger.ReadLog().Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (model.MaxLines != -1 && model.MaxLines > log.Count)
                {
                    var count = log.Count;
                    var diff = count - model.MaxLines;
                    log = log.Skip(diff).ToList();
                }
                if (model.ClearAfter)
                {
                    MobileLogger.ClearLog();
                }
                return String.Join(Environment.NewLine,log);
            }

            internal static async Task<bool> RequestPermission(RequestPermissionModel model)
            {
                bool should = true;
                if (model.Ask)
                {
                    if (BasePage.CurrentPage != null)
                    {
                        should = await BasePage.CurrentPage.Dialogue(model.Title, model.Message, model.Confirm, model.Cancel);
                    }
                }
                var permission = await MobileSession.Current.RequestPermission(model.Permission);
                return permission;
            }

            internal static async Task<bool> RequestPhoto(RequestPhotoModel model)
            {
                return false;
            }

            internal static async Task<byte[]> Screenshot(ScreenshotModel model)
            {
                var screenService = DependencyService.Get<IScreenshotManager>();
                if (screenService != null)
                {
                    var shot = await screenService.CaptureAsync();
                    return shot;
                }
                else
                {
                    return new byte[] { };
                }
            }

            internal static async Task<SelectionSheetResponse> SelectionSheet(SelectionSheetModel model)
            {
                string ret = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    if(model.Buttons.Count < 10)
                    {
                        ret = await BasePage.CurrentPage.SelectionSheet(model.Title, model.Buttons.Select(s => s.Title).ToArray(), model.Cancel);
                    }
                    else
                    {
                        ret = await BasePage.CurrentPage.SelectionSheet(model);
                    }

                });
                var match = model.Buttons.FirstOrDefault(s => s.Title == ret);
                return new SelectionSheetResponse() { Confirmed = ret != null, Item = match, SelectedIndex = model.Buttons.IndexOf(match) };
            }

            internal static async Task<ScanDialogueResult> Scan(ScanDialogueModel model)
            {
                string ret = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    ret = await BasePage.CurrentPage.Scan(model.Title, model.Text, model.Cancel);
                });
                return new ScanDialogueResult(ret, ret != null);
            }

            internal static async Task<RequestSignatureResponse> RequestSignature(RequestSignatureModel model)
            {
                RequestSignatureResponse ret = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    ret = await BasePage.CurrentPage.RequestSignature(model);
                });
                return ret;
            }

            internal static async Task<RequestImageResponse> RequestImage(RequestImageModel model)
            {
                RequestImageResponse ret = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    ret = await BasePage.CurrentPage.RequestImage(model);
                });
                return ret;
            }

            internal static async Task<bool> EntityActionStarted(Guid id)
            {
                bool? ret = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    ret = await BasePage.CurrentPage.EntityActionStarted(id);
                });
                return ret.Value;
            }

            internal static async Task<bool> EntityActionEnded(Guid id)
            {
                bool? ret = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    ret = await BasePage.CurrentPage.EntityActionEnded(id);
                });
                return ret.Value;
            }

            internal static async Task<ImagePickerResponse> ImagePicker(ImagePickerModel model)
            {
                ImagePickerResponse ret = null;
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    ret = await BasePage.CurrentPage.ImagePicker(model);
                });
                return ret;
            }

            internal static async Task<bool> Toast(ToastModel model)
            {
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                {
                    await BasePage.CurrentPage.ShowToast(model.Message, null, model.ButtonText, model.Title, true, model.TimerSeconds * 1000);
                });
                return true;
            }

            internal static async Task<bool> UpdateSettings(MobileSettings model)
            {
                if (model == null) { return false; }
                MobileSession.Current.Settings = model;
                await MobileSession.Current.Save();
                return true;
            }


        }

        public MobileStateInfo StateInfo()
        {
            if(PushNotificationToken != CrossPushNotification.Current.Token)
            {
                PushNotificationToken = CrossPushNotification.Current.Token;
                PushNotificationTokenUpdated = DateTime.Now;
                Save();
            }
            var state = "Foreground";
            if (InBackground) { state = "Background"; }
            if (MockPlatform) 
            {
                return new MobileStateInfo()
                {
                    AppState = "Console",
                    PushToken = PushNotificationToken,
                    BatteryLevel = 100,
                    BatteryState = "Charging",
                    ConnectionProfiles = new List<string>() { "LAN" },
                    LastTouch = DateTime.Now,
                    PowerSource = "AC",
                    Permissions = new List<MobilePermissionTypes>()
                };
            }
            var info = new MobileStateInfo()
            {
                DisplayOrientation = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo.Orientation.ToString(),
                DisplayRotation = Xamarin.Essentials.DeviceDisplay.MainDisplayInfo.Rotation.ToString(),
                DeviceName = Xamarin.Essentials.DeviceInfo.Name ?? "Unknown",
                Location = LastKnownLocation,
                LocationTimestamp = LastLocationUpdate,
                Permissions = Permissions().Result,
                ConnectionProfiles = Xamarin.Essentials.Connectivity.ConnectionProfiles.Select(s => s.ToString()),
                NetworkAccess = Xamarin.Essentials.Connectivity.NetworkAccess.ToString(),
                AppState = state,
                PushToken = PushNotificationToken,
                PushTokenUpdated = PushNotificationTokenUpdated,
                CurrentPage = CurrentPage?.GetType().FullName,
                CurrentTitle = CurrentPage?.Title,
                LastTouch = LastTouch,
                SessionSize = SessionSize,                 
            };

            try { info.BatteryLevel = (Xamarin.Essentials.Battery.ChargeLevel * 100); } catch { }
            try { info.BatteryState = Xamarin.Essentials.Battery.State.ToString(); } catch { }
            try { info.PowerSource = Xamarin.Essentials.Battery.PowerSource.ToString(); } catch { }
            return info;
        }

        private static MobileSession _current;
        public static MobileSession Current
        {
            get
            {
                if (_current != null) { return _current; }
                

                try
                {
                    var load = Task.Run(() => MobileStorage.SecureLoadData<MobileSession>("session", new MobileSession())).Result;
                    _current = load;
                    AppDomain.CurrentDomain.UnhandledException += (sender, args) => {
                        System.Exception ex = (System.Exception)args.ExceptionObject;
                        Current.Log("Error message:" + ex.Message + ">>>>  Trace:" + ex.StackTrace + ">>>>>  Source:" + ex.Source);
                    };
                    _current.Log("Session Initialized");
                }
                catch
                {
                    _current = new MobileSession();
                    _current.Log("Session Failed to Load from State");
                    _current.Log("Session Initialized");
                }
                if (!_current.MockPlatform)
                {
                    Xamarin.Essentials.VersionTracking.Track();
                }
                return _current;                
            }
        }

        public async Task StartHub()
        {
            //await SessionHub.Current.Connect();
            await MobileService.Current.StartAsync();
        }

        public async Task Logout()
        {
            Log("Logged Out");
            Token = null;
            Password = null;
            await Save();
        }

        public async Task Save()
        {
            Log("Session Saved");
            await MobileStorage.SecureStoreData("session", this);
        }

        public AnalyticsClient Analytics = new AnalyticsClient();
        public void CompletedPageSession(BasePage page, TimeSpan duration, int touches)
        {
            PageHits++;
            Log("Viewed page " + page.GetType().Name + " for " + duration.ToString() + " with " +touches + " touch events.");
            Analytics.CompletedPageSession();
        }

        public void CompletedAppSession(TimeSpan duration, int touches)
        {
            Log("App was open for " + duration.ToString() + " with " + touches + " touch events.");
            Analytics.CompletedAppSession();
        }

        public void OnResume()
        {
            InBackground = false;
            Log("App Resumed");
            MobileService.Current.StartAsync();
            Analytics.AppWakeUp();
        }

        public void OnTouch(BasePage page)
        {
            BaseApp.Touches++;
            Touches++;
            LastTouch = DateTime.Now;
            Log("Screen Touched Page : " + page.GetType().FullName);
            Analytics.PageTouch(new PageEvent(page.Title, page.GetType().FullName, MobileSession.Current.DeviceId));
        }

        public void OnSleep()
        {
            InBackground = true;
            Log("App Went To Sleep");
            MobileService.Current.StopAsync();
            Analytics.AppSleep();
        }

        public void OnStart()
        {
            Launches++;
            InBackground = false;
            Log("App Lanunched");
            MobileService.Current.StartAsync();
            Analytics.AppLaunched();
        }

        internal void OnPageAppearing(BasePage page)
        {
            CurrentPage = page;
            Log("Page Appearing : " + page.GetType().Name);
            Analytics.PageAppeared(new PageEvent(page.Title, page.GetType().FullName, MobileSession.Current.DeviceId));
        }

        internal void OnPageDisappearing(BasePage page)
        {
            Log("Page Disappearing : " + page.GetType().Name);
            Analytics.PageDisappeared(new PageEvent(page.Title, page.GetType().FullName, MobileSession.Current.DeviceId));
        }


        private static string apiurl;
        public static string ApiUrl
        {
            get { return apiurl; }
            set { apiurl = value; OnApiUrlChanged(); }
        }

        public string LastUser { get; set; }
        public string LastPassword { get; set; }
        public string LastTennant { get; set; }

        public static event EventHandler ApiUrlChanged;

        public static void OnApiUrlChanged()
        {
            var handler = ApiUrlChanged;
            handler?.Invoke(null, new EventArgs());
        }

        public static string AppName { get;  set; }
        public DateTime Created { get;  set; }

        public void UpdateTheme(MobileTheme theme)
        {
            Theme = theme;
            BindTheme();
            Save();
        }

        internal void Init()
        {
            if(Theme != null)
            {
                BindTheme();
            }
        }

        private void BindTheme()
        {
            foreach (var prop in Theme.GetType().GetProperties().Where(w => w.PropertyType == typeof(string)))
            {
                var target = typeof(ShellTheme.Colors).GetProperty(prop.Name.Replace("Color", ""));
                if (target != null)
                {
                    target.SetValue(null, prop.GetValue(Theme));
                }
            }
        }

        public void NotificationRecieved(IDictionary<string, object> data)
        {
            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(delegate { 
                CurrentPage?.Alert("push!","Push");
            });            
        }

        public static void Clear()
        {
            MobileSession.Current.LastUser = null;
            MobileSession.Current.LastTennant = null;
            MobileSession.Current.LastPassword = null;
            MobileSession.Current.Token = null;
            MobileSession.Current.Save();
        }

        public MobileTheme Theme { get; set; }
    }
}
