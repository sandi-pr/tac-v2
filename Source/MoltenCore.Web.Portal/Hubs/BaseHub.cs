using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MoltenCore.Data.DTO.Security;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.Portal.Hubs
{
    public class BaseHub : Hub
    {


        public ISessionService Session { get; set; }
        public BaseHub(ISessionService session)
        {
            Session = session;
        }

        public override Task OnConnectedAsync()
        {
            CoreInit.Init(Session).Wait();
            HubManager.Connections[Context.ConnectionId] = new ConnectedHub()
            {
                IsAuthenticated = Session.IsAuthenticated,
                Email = Session.CurrentUser?.Email,
                UserId = Session.CurrentUser?.Id,
                Id = Context.ConnectionId,
                Hub = this.GetType().Name,
                Connected = DateTime.Now,
                HubType = this.GetType(),
                DeviceId = Context.GetHttpContext().Request.Query["device"],
                Ip = Context.GetHttpContext().Connection.RemoteIpAddress.ToString()
            };
            return base.OnConnectedAsync();
        }

        public ConnectedHub Me()
        {
            return HubManager.Connections[Context.ConnectionId];
        }

        public async Task Error(string message)
        {
            await Clients.Caller.SendAsync("Error", message);
        }

        public IClientProxy ClientsForUserWithEmail(string email)
        {
            var ids = HubManager.Connections.ToList().Where(w => w.Value.Email == email && w.Value.Hub == this.GetType().Name).Select(s => s.Key).ToList();
            return Clients.Clients(ids);
        }

        public IClientProxy ClientsForUserWithId(string id)
        {
            var ids = HubManager.Connections.ToList().Where(w => w.Value.UserId == id && w.Value.Hub == this.GetType().Name).Select(s => s.Key).ToList();
            return Clients.Clients(ids);
        }

        public IClientProxy ClientsForUser(DBUser user)
        {
            var ids = HubManager.Connections.ToList().Where(w => w.Value.UserId == user.Id && w.Value.Hub == this.GetType().Name).Select(s => s.Key).ToList();
            return Clients.Clients(ids);
        }

        public IClientProxy ClientForDevice(string deviceid)
        {
            try
            {
                var id = HubManager.Connections.FirstOrDefault(w => w.Value.DeviceId == deviceid && w.Value.Hub == this.GetType().Name).Key;
                if (id == null) { return null; }
                return Clients.Client(id);
            }
            catch
            {
                return null;
            }
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            ConnectedHub outter = null;
            HubManager.Connections[Context.ConnectionId] = null;
            HubManager.Connections.Remove(Context.ConnectionId, out outter);
            return base.OnDisconnectedAsync(exception);
        }

        public async Task<string> Who()
        {
            return Session.CurrentUser?.DisplayName;
            //  var me = HubConnections[Context.ConnectionId];
            // return me;
        }
    }

    public static class BaseHubExtensions
    {
        public static async Task<T> SendForResponse<T, HT>(this IHubContext<HT> hub, string deviceId, string name, object model, int timeoutSeconds = 15) where HT : BaseHub
        {
            var id = Guid.NewGuid();
            var expires = DateTime.Now.AddSeconds(timeoutSeconds);
            var complete = false;
            T ret = default(T);
            var device = hub.Connection(deviceId);
            device.Await(id, (x) => {
                try
                {
                    if (typeof(T) == typeof(string))
                    {
                        if (x != null)
                        {
                            if (x.GetType() != typeof(string))
                            {
                                try
                                {
                                    ret = (T)((object)JsonConvert.SerializeObject(x));

                                }
                                catch { }
                            }
                        }
                    }
                    else
                    {
                        ret = (T)x;
                    }
                }
                catch(Exception e)
                {

                }
                complete = true;
            });
            await hub.ClientForDevice(deviceId).SendAsync(name, id, model);
            while (!complete)
            {
                await Task.Delay(1);
                if (expires < DateTime.Now) { break; }
            }
            return ret;
        }
        public static async Task<T> GetResponse<T, HT>(this IHubContext<HT> hub, string deviceId, string name, int timeoutSeconds = 15) where HT : BaseHub
        {
            var id = Guid.NewGuid();
            var expires = DateTime.Now.AddSeconds(timeoutSeconds);
            var complete = false;
            T ret = default(T);
            var device = hub.Connection(deviceId);
            device.Await(id, (x) => {
                ret = (T)x;
                complete = true;
            });
            await hub.ClientForDevice(deviceId).SendAsync(name, id);
            while (!complete)
            {
                await Task.Delay(1);
                if (expires < DateTime.Now) { break; }
            }
            return ret;
        }
        public static IClientProxy ClientsForUserWithEmail<T>(this IHubContext<T> hub, string email) where T : BaseHub
        {
            var hubName = hub.GetType().GetGenericArguments()[0].Name;
            var ids = HubManager.Connections.ToList().Where(w => w.Value.Email == email && w.Value.Hub == hubName).Select(s => s.Key).ToList();
            return hub.Clients.Clients(ids);
        }

        public static IClientProxy ClientsForUserWithId<T>(this IHubContext<T> hub, string id) where T : BaseHub
        {
            var hubName = hub.GetType().GetGenericArguments()[0].Name;
            var ids = HubManager.Connections.ToList().Where(w => w.Value.UserId == id && w.Value.Hub == hubName).Select(s => s.Key).ToList();
            var all = hub.Clients.Clients(ids);
            return hub.Clients.Clients(ids);
        }

        public static IClientProxy ClientsForUser<T>(this IHubContext<T> hub, DBUser user) where T : BaseHub
        {
            var hubName = hub.GetType().GetGenericArguments()[0].Name;
            var ids = HubManager.Connections.ToList().Where(w => w.Value.UserId == user.Id && w.Value.Hub == hubName).Select(s => s.Key).ToList();
            return hub.Clients.Clients(ids);
        }

        public static IClientProxy ClientForDevice<T>(this IHubContext<T> hub, string deviceid) where T : BaseHub
        {
            try
            {
                var hubName = hub.GetType().GetGenericArguments()[0].Name;
                var id = HubManager.Connections.FirstOrDefault(w => w.Value.DeviceId == deviceid && w.Value.Hub == hubName).Key;
                if (id == null) { return null; }
                return hub.Clients.Client(id);
            }
            catch
            {
                return null;
            }
        }

        public static ConnectedHub Connection<T>(this IHubContext<T> hub, string device) where T : BaseHub
        {
            try
            {
                return HubManager.Connections.FirstOrDefault(s => s.Value?.DeviceId == device).Value;
            }
            catch
            {
                return null;
            }
        }
    }
}
