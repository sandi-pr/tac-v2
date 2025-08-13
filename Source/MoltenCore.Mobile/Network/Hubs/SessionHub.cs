using MoltenCore.Data.DTO.Users;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Mobile.Session;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO;

namespace MoltenCore.Mobile.Network.Hubs
{
    public class SessionHub : HubClientBase
    {
        private static SessionHub _Current;
        public static SessionHub Current
        {
            get
            {
                if (_Current != null) { return _Current; }
                _Current = new SessionHub();
                //_Current.Setup();
                return _Current;
            }
        }
        public int Timeout = 6;
        public SessionHub() : base("/hubs/session")
        {

        }

        private async Task<T> ExecuteOnUIThreadForResult<T>(Func<Task<T>> task, int timeoutSeconds = 999)
        {
            var expired = DateTime.Now.AddSeconds(timeoutSeconds);
            bool finished = false;
            T ret = default(T);

            Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate {
                ret = await task();
                finished = true;
            });

            while (!finished)
            {
                await Task.Delay(1);
                if (expired < DateTime.Now) { break; }
            }

            return ret;
        }
        internal async Task UpdateServer()
        {
            if(LastSentState < DateTime.Now.AddSeconds(-5))
            {
                await UpdateState();
            }
            if (LastSentApp < DateTime.Now.AddMinutes(-1))
            {
                await UpdateApp();
                LastSentApp = DateTime.Now;
            }
            if (LastSentDevice < DateTime.Now.AddMinutes(-1))
            {
                await UpdateDevice();
                LastSentDevice = DateTime.Now;
            }
            if (MobileSession.Current.Settings.SendUserLocation)
            {
                if (LastLocationcheck < DateTime.Now.AddSeconds(-30))
                {
                    Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async () => {
                        var always = await MobileSession.Current.HasPermission(MobilePermissionTypes.LocationAlways);
                        var inuse = await MobileSession.Current.HasPermission(MobilePermissionTypes.LocationWhenInUse);
                        if(always || inuse)
                        {
                            await MobileSession.Current.GetLocation(false);
                        }
                        else
                        {
                            await MobileSession.Current.RequestPermission(MobilePermissionTypes.LocationAlways);
                            LastLocationcheck = DateTime.Now.AddDays(-1);
                        }
                    });
                    LastLocationcheck = DateTime.Now;
                }
            }
        }
        DateTime LastLocationcheck = DateTime.Now.AddDays(-1);
        DateTime LastSentState = DateTime.Now.AddDays(-1);
        public async Task UpdateState()
        {
            var state = await ExecuteOnUIThreadForResult<MobileStateInfo>(async () => {
                return MobileSession.Current.StateInfo();
            });
            var val = await Invoke("GetState", 15, Guid.NewGuid(), state);
        }

        DateTime LastSentApp = DateTime.Now.AddDays(-1);
        public async Task UpdateApp()
        {
            var app = await ExecuteOnUIThreadForResult<MobileAppInfo>(async () => {
                return MobileSession.Current.AppInfo();
            });
            var val3 = await Invoke("GetAppInfo", 15, Guid.NewGuid(), app);
        }
        DateTime LastSentDevice = DateTime.Now.AddDays(-1);
        public async Task UpdateDevice()
        {
            var info = await ExecuteOnUIThreadForResult<MobileDeviceInfo>(async () => {
                return MobileSession.Current.DeviceInfo();
            });
            var val2 = await Invoke("GetDeviceInfo", 15, Guid.NewGuid(), info);
        }

        public override void SetupRecievers()
        {
            Hub.On<Guid>("GetState", async (id) => {
                var response = await ExecuteOnUIThreadForResult<MobileStateInfo>(async () => {
                    return MobileSession.Current.StateInfo();
                });
                try
                {
                    await Invoke("GetState", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid>("GetDeviceInfo", async (id) => {
                var response = await ExecuteOnUIThreadForResult<MobileDeviceInfo>(async () => {
                    return MobileSession.Current.DeviceInfo();
                });
                try
                {
                    await Invoke("GetDeviceInfo", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid>("GetAppInfo", async (id) => {
                var response = await ExecuteOnUIThreadForResult<MobileAppInfo>(async () => {
                    return MobileSession.Current.AppInfo();
                });
                try
                {
                    await Invoke("GetAppInfo", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, AlertModel>("Alert", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<AlertResponse>(async () => {
                    return await MobileSession.Interactions.Alert(model);
                });
                try
                {
                    await Invoke("Alert", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, DialogueModel>("Dialogue", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<DialogueResponse>(async () => {
                    return await MobileSession.Interactions.Dialogue(model);
                });
                try
                {
                    await Invoke("Dialogue", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, ToastModel>("Toast", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.Toast(model);
                });
                try
                {
                    await Invoke("Toast", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, OpenUrlModel>("OpenUrl", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.OpenUrl(model);
                });
                try
                {
                    await Invoke("OpenUrl", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, InputDialogueModel>("InputDialogue", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<InputDialogueResponse>(async () => {
                    return await MobileSession.Interactions.InputDialogue(model);
                });
                try
                {
                    await Invoke("InputDialogue", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, SelectionSheetModel>("SelectionSheet", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<SelectionSheetResponse>(async () => {
                    return await MobileSession.Interactions.SelectionSheet(model);
                });
                try
                {
                    await Invoke("SelectionSheet", 999, id, response);
                }
                catch { }
            });


            Hub.On<Guid, ScanDialogueModel>("Scan", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<ScanDialogueResult>(async () => {
                    return await MobileSession.Interactions.Scan(model);
                });
                try
                {
                    await Invoke("Scan", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, RequestSignatureModel>("RequestSignature", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<RequestSignatureResponse>(async () => {
                    return await MobileSession.Interactions.RequestSignature(model);
                });
                try
                {
                    await Invoke("RequestSignature", 999, id, response);
                }
                catch { }
            });


            Hub.On<Guid, RequestImageModel>("RequestImage", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<RequestImageResponse>(async () => {
                    return await MobileSession.Interactions.RequestImage(model);
                });
                try
                {
                    await Invoke("RequestImage", 999, id, response);
                }
                catch { }
            });


            Hub.On<Guid, Guid>("EntityActionEnded", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.EntityActionEnded(model);
                });
                try
                {
                    await Invoke("EntityActionEnded", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, Guid>("EntityActionStarted", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.EntityActionStarted(model);
                });
                try
                {
                    await Invoke("EntityActionStarted", 15, id, response);
                }
                catch { }
            });



            Hub.On<Guid, ImagePickerModel>("ImagePicker", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<ImagePickerResponse>(async () => {
                    return await MobileSession.Interactions.ImagePicker(model);
                });
                try
                {
                    await Invoke("ImagePicker", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, PushNavigationModel>("PushNavigation", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.PushNavigation(model);
                });
                try
                {
                    await Invoke("PushNavigation", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, PopNavigationModel>("PopNavigation", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.PopNavigation(model);
                });
                try
                {
                    await Invoke("PopNavigation", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, MobileSettings>("UpdateSettings", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.UpdateSettings(model);
                });
                try
                {
                    await Invoke("UpdateSettings", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid>("Logout", async (id) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.Logout();
                });
                try
                {
                    await Invoke("Logout", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, ScreenshotModel>("Screenshot", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<byte[]>(async () => {
                    return await MobileSession.Interactions.Screenshot(model);
                });
                try
                {
                    await Invoke("Screenshot", 60, id, response);
                }
                catch { }
            });

            Hub.On<Guid, LoginModel>("Login", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.Login(model);
                });
                try
                {
                    await Invoke("Login", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, LoginModel>("ClearLog", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.ClearLog();
                });
                try
                {
                    await Invoke("ClearLog", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, RequestLogModel>("RequestLog", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<string>(async () => {
                    return await MobileSession.Interactions.RequestLog(model);
                });
                try
                {
                    await Invoke("RequestLog", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, RequestPermissionModel>("RequestPermission", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.RequestPermission(model);
                });
                try
                {
                    await Invoke("RequestPermission", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, KillAppModel>("KillApp", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.KillApp(model);
                });
                try
                {
                    await Invoke("KillApp", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid, RequestPhotoModel>("RequestPhoto", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<bool>(async () => {
                    return await MobileSession.Interactions.RequestPhoto(model);
                });
                try
                {
                    await Invoke("RequestPhoto", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, GetFileModel>("GetFile", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<GetFileResponse>(async () => {
                    return await MobileSession.Interactions.GetFile(model);
                });
                try
                {
                    await Invoke("GetFile", 999, id, response);
                }
                catch { }
            });

            Hub.On<Guid, GetFolderModel>("GetFolder", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<GetFolderResponse>(async () => {
                    return await MobileSession.Interactions.GetFolder(model);
                });
                try
                {
                    await Invoke("GetFolder", 60, id, response);
                }
                catch { }
            });

            Hub.On<Guid, SaveFileModel>("SaveFile", async (id, model) => {
                var response = await ExecuteOnUIThreadForResult<SaveFileResponse>(async () => {
                    return await MobileSession.Interactions.SaveFile(model);
                });
                try
                {
                    await Invoke("SaveFile", 15, id, response);
                }
                catch { }
            });

            Hub.On<Guid>("GetLocation", async (id) => {
                try
                {
                    var response = await MobileSession.Current.GetLocation(true);
                    await Invoke("GetLocation", 30, id, response);
                }
                catch { }
            });
        }
    }
}
