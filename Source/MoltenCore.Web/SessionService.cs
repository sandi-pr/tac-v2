using Microsoft.AspNetCore.Http;
using MoltenCore.Data.SQL;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Text;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using MoltenCore.Logic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.DTO;
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Threading;
using System.Security.Principal;
using Newtonsoft.Json;

namespace MoltenCore.Web.Models
{
    public class SessionService : BaseSessionService 
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionService(IServiceProvider serviceProvider) : base(serviceProvider,serviceProvider.GetTypeService<IHostingEnvironment>().ContentRootPath)
        {
            _httpContextAccessor = serviceProvider.GetTypeService<IHttpContextAccessor>();
            if (Settings.Current().Platform.MultiTenantMode)
            {
                Data.TenantId = CurrentUser?.Tenant?.Id ?? default(Guid);
            }
        }


        public override BaseDB NewContext()
        {
            if(true)//(!HasDisposed)
            {
                var contextType = BaseDB.SystemDBContextType;
                var optionsBuilder = new DbContextOptionsBuilder<BaseDB>();
               // optionsBuilder.UseMySql(Settings.Current().ConnectionString()).EnableSensitiveDataLogging();
                var ret =  Activator.CreateInstance(contextType, optionsBuilder.Options) as BaseDB;
                if(Data != null && Data.TenantId != default(Guid))
                {
                    ret.TenantId = Data.TenantId;
                }
                else
                {
                    ret.TenantId = CurrentTenant?.Id ?? default(Guid);
                }
                return ret;
            }
            return null;
        }

        private DBUser _user;
        public override DBUser CurrentUser
        {
            get
            {
                try
                {
                    if (_user != null) { return _user; }
                    if (_httpContextAccessor?.HttpContext == null) { return null; }
                    var username = _httpContextAccessor?.HttpContext.User.Identity.Name;
                    _user = Data.Users.IgnoreQueryFilters().Include(o => o.Tenant).SingleOrDefault(s => s.UserName == username);
                    return _user;
                }
                catch { return null; }
            }
        }

        public string CurrentUsername
        {
            get
            {
                try
                {
                    if (_httpContextAccessor?.HttpContext == null) { return null; }
                    var username = _httpContextAccessor?.HttpContext.User.Identity.Name;
                    return username;
                }
                catch { return null; }
            }
        }



        public void UpdateMobileState(string device, MobileStateInfo state)
        {
            var userid = CurrentUser?.Id;
            var tenantid = CurrentTenant?.Id;

            var found = Data.Set < MobileDevice>().Include(s => s.Tenant).FirstOrDefault(s => s.DeviceId == device);
            if (found == null)
            {
                found = new MobileDevice() { DeviceId = device, Created = DateTime.Now };
                found.Tenant = Data.Set < Tenant>().Single(s => s.Id == CurrentTenant.Id);
                Data.Add(found);
            }
            else
            {
                var all = Data.Set < MobileDevice>().Where(s => s.DeviceId == device).ToList();
                if (all.Count > 1)
                {
                    Data.RemoveRange(all.Skip(1));
                }
            }

            if (true)
            {
                found.ConnectionProfiles = String.Join(",", state.ConnectionProfiles);
                found.DeviceName = state.DeviceName;
            }


            found.DisplayOrientation = state.DisplayOrientation;
            found.DisplayRotation = state.DisplayRotation;
            found.BatteryState = state.BatteryState;
            found.BatteryLevel = state.BatteryLevel;
            found.PowerSource = state.PowerSource;
            found.PushToken = state.PushToken;
            found.PushTokenUpdated = state.PushTokenUpdated;
            if (state.Location != null)
            {
                found.Location = new GeoLocation() { Latitiude = state.Location?.Latitude ?? 0, Longitude = state.Location?.Longitude ?? 0 };
            }
            if (userid != null)
            {
                var user = Data.Users.Include(s => s.Tenant).Single(s => s.Id == userid);
                found.AssignedTo = user;
                found.Tenant = user.Tenant;
                found.Creator = user;
                if (state.Location != null)
                {
                    user.Location = found.Location.Copy();
                    user.LastRequest = DateTime.Now;
                }
            }

            found.LocationTimestamp = state.LocationTimestamp;
            found.NetworkAccess = state.NetworkAccess;
            found.Permissions = String.Join(",", state.Permissions);
            found.LastRequest = DateTime.Now;
            found.CurrentPage = state.CurrentPage;
            found.CurrentTitle = state.CurrentTitle;
            found.AppState = state.AppState;


            SaveChanges();
        }
        public void DeviceRequest(string deviceId)
        {
            var device = Data.Set < MobileDevice>().FirstOrDefault(f => f.DeviceId == deviceId);
            if (device != null) { device.LastRequest = DateTime.Now; }
        }

        public void UpdateDevice(MobileDeviceInfo device)
        {
            Trace.WriteLine("Update Device " + device.DeviceId);
            var userid = CurrentUser?.Id;
            var tenantid = CurrentTenant?.Id;
                Task.Run(delegate
                {
            using (var ctx = NewContext())
            {
                    try
                    {
                        if (device == null) { Trace.WriteLine("NULL Device " + device.DeviceId); }
                        var found = ctx.Set<MobileDevice>().Include(s => s.Tenant).FirstOrDefault(s => s.DeviceId == device.DeviceId);
                        if (found == null)
                        {
                            found = new MobileDevice() { DeviceId = device.DeviceId , Created = DateTime.Now};
                            found.Tenant = ctx.Set < Tenant>().Single(s => s.Id == CurrentTenant.Id);
                            ctx.Set < MobileDevice>().Add(found);
                        }
                        else
                        {
                            var all = ctx.Set < MobileDevice>().Where(s => s.DeviceId == device.DeviceId).ToList();
                            if (all.Count > 1)
                            {
                                ctx.Set < MobileDevice>().RemoveRange(all.Skip(1));
                            }
                        }

                        if (true)
                        {
                            found.DeviceIdiom = device.DeviceIdiom;
                            found.DeviceManufacturer = device.DeviceManufacturer;
                            found.DevicePlatform = device.DevicePlatform;
                            found.DeviceType = device.DeviceType;
                            found.DisplayDensity = device.DisplayDensity;
                            found.DisplayHeight = device.DisplayHeight;
                            found.DisplayWidth = device.DisplayWidth;
                            found.DeviceId = device.DeviceId;
                            found.OSVersion = device.OSVersion;
                        }
                        if (userid != null)
                        {
                            var user = ctx.Users.Include(s => s.Tenant).Single(s => s.Id == userid);
                            found.AssignedTo = user;
                            found.Tenant = user.Tenant;
                            found.Creator = user;
                        }

                        found.DeviceModel = MobileDevice.GetIOSDeviceName(device.DeviceModel);
                        found.LastRequest = DateTime.Now;

                        ctx.PushChanges();
                    }
                    catch (Exception e)
                    {
                        Trace.WriteLine("Update Device Failed " + e.Message + " " + e.StackTrace);
                    }
            }
                });
        }
        public void UpdateApp(string device, MobileAppInfo app)
        {
            Trace.WriteLine("Update App " + app.XamarinApp);
            var userid = CurrentUser?.Id;
            var tenantid = CurrentTenant?.Id;
            Task.Run(delegate
            {
                try
                {
                    using (var ctx = NewContext())
                    {
                        var found = ctx.Set<MobileDevice>().Include(s => s.Tenant).FirstOrDefault(s => s.DeviceId == device);
                        if (found == null)
                        {
                            found = new MobileDevice() { DeviceId = device, Created = DateTime.Now };
                            found.Tenant = ctx.Set < Tenant>().Single(s => s.Id == CurrentTenant.Id);
                            ctx.Add(found);
                        }
                        else
                        {
                            var all = ctx.Set < MobileDevice>().Where(s => s.DeviceId == device).ToList();
                            if (all.Count > 1)
                            {
                                ctx.RemoveRange(all.Skip(1));
                            }
                        }
                        found.LastUpdated = DateTime.Now;
                        if (true)
                        {
                            found.AppBuild = app.AppBuild;
                            found.AppPackage = app.AppPackage;
                            found.AppVersion = app.AppVersion;
                            found.BuildHistory = String.Join(",", app.BuildHistory);
                            found.DebugBuild = app.DebugBuild;
                            found.Installed = app.Installed;
                            found.XamarinApp = app.XamarinApp;
                            found.IsFirstLaunchForCurrentBuild = app.IsFirstLaunchForCurrentBuild;
                            found.IsFirstLaunchForCurrentVersion = app.IsFirstLaunchForCurrentVersion;
                            found.Launched = app.Launched;
                        }

                        if (userid != null)
                        {
                            var user = ctx.Users.Include(s => s.Tenant).Single(s => s.Id == userid);
                            found.AssignedTo = user;
                            found.Tenant = user.Tenant;
                            found.Creator = user;
                        }

                        found.LastRequest = DateTime.Now;


                        var mobileApp = ctx.Set < MobileApp>().FirstOrDefault(s => s.XamarinApp == app.XamarinApp);
                        if (mobileApp == null)
                        {
                            mobileApp = new MobileApp();
                            mobileApp.XamarinApp = app.XamarinApp;
                            mobileApp.Name = app.XamarinApp;
                            if(CurrentTenant != null)
                            {
                                mobileApp.Tenant = ctx.Set < Tenant>().IgnoreQueryFilters().Single(s => s.Id == CurrentTenant.Id);
                            }                                
                            ctx.Add(mobileApp);
                        }
                        else
                        {
                            var all = ctx.Set < MobileApp>().Where(s => s.XamarinApp == app.XamarinApp).ToList();
                            if (all.Count > 1)
                            {
                                ctx.RemoveRange(all.Skip(1));
                            }
                        }

                        ctx.PushChanges();
                    }
                }
                catch (Exception e)
                {
                    Trace.WriteLine("Update App Crash: " + e.Message);
                }
            });
        }

        public override void SetSessionUser(DBUser user)
        {
            _user = user;
            base.SetSessionUser(user);
        }
        public override async Task SyncClaims(DBUser user)
        {
            var claims = await UserManager.GetClaimsAsync(user);
            var dic = new Dictionary<string, string>();
            dic.Add("Tenant", user.Tenant?.Id.ToString());
            dic.Add("Id", user.Id);
            dic.Add("Organisation", user.Org?.Id.ToString());

            foreach (var item in dic)
            {
                var match = claims.FirstOrDefault(f => f.Type == item.Key);
                if (match == null && item.Value != null)
                {
                    await UserManager.AddClaimAsync(user, new System.Security.Claims.Claim(item.Key, item.Value));
                }
                else
                {
                    if(match != null)
                    {
                        if (match.Value != item.Value && item.Value != null)
                        {
                            await UserManager.RemoveClaimAsync(user, match);
                            await UserManager.AddClaimAsync(user, new System.Security.Claims.Claim(item.Key, item.Value));
                        }
                        if (item.Value == null)
                        {
                            await UserManager.RemoveClaimAsync(user, match);
                        }
                    }
                }
            }
        }
        public void UpdateUserRequestTime()
        {
            Trace.WriteLine(CurrentUser.DisplayName + " Update User Request Time");
            var id = CurrentUser.Id;
            Task.Run(delegate {
                using(  var ctx = NewContext())
                {
                    var user = ctx.Users.IgnoreQueryFilters().SingleOrDefault(s => s.Id == id);
                    user.LastRequest = DateTime.Now;
                    ctx.PushChanges();
                    ctx.Database.CloseConnection();
                }              
            });
        }
    }
}
