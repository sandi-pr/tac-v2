using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Mobile.Network
{
    public class HubClientBase
    {
        public bool IsConnected
        {
            get
            {
                if (Hub?.State == HubConnectionState.Connected) { return true; }
                return false;
            }
        }

        public async Task<bool> Invoke(string name, int timeoutSeconds, params object[] vars)
        {
            try
            {
                var started = DateTime.Now;
                while (!IsConnected)
                {
                    ConnectIfNotAlready();
                    await Task.Delay(1);
                    if (started.AddSeconds(timeoutSeconds) < DateTime.Now) { return false; }
                }

                await Hub.InvokeCoreAsync(name, vars);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task ConnectIfNotAlready()
        {
            if (Hub.State != HubConnectionState.Connecting || Hub.State != HubConnectionState.Reconnecting)
            {
                await Connect();
            }
        }

        public async Task<T> Invoke<T>(string name, int timeoutSeconds, params object[] vars)
        {
            try
            {
                var started = DateTime.Now;
                while (!IsConnected)
                {
                    ConnectIfNotAlready();
                    await Task.Delay(1);
                    if (started.AddSeconds(timeoutSeconds) < DateTime.Now) { return default(T); }
                }

                return await Hub.InvokeCoreAsync<T>(name, vars);
            }
            catch (Exception e)
            {
                return default(T);
            }
        }
        public string Path { get; set; }
        public HubClientBase(string path)
        {
            MobileSession.ApiUrlChanged += MobileSession_ApiUrlChanged;
            Path = path;
            //Setup();
        }

        private void MobileSession_ApiUrlChanged(object sender, EventArgs e)
        {
            ReSetup();
        }

        public async Task ReSetup()
        {
            await Destroy();
            await Connect();
        }

        public async Task Destroy()
        {
            if (Hub != null)
            {
                await Hub.StopAsync();
                await Hub.DisposeAsync();
                Hub = null;
            }
        }

        public virtual void SetupRecievers()
        {

        }

        public async Task Setup()
        {
            await Destroy();
            var address = MobileSession.ApiUrl + Path + "?device=" + (MobileSession.Current.DeviceId ?? "NONE");
            Hub = new HubConnectionBuilder().WithUrl(address, (x) => {
                x.AccessTokenProvider = () => Task.FromResult((MobileSession.Current.Token?.Token ?? ""));
            }).AddNewtonsoftJsonProtocol(s => { 
            
            }).WithAutomaticReconnect().Build();
            Hub.Closed += HubConnection_Closed;
            Hub.On<string>("Error", (x) => { Error(x); });
            Hub.Reconnected += HubConnection_Reconnected;
            Hub.Reconnecting += HubConnection_Reconnecting;
            
            SetupRecievers();
            /*
            Hub.On("Auth", async delegate {
                await Invoke("Auth", 5, "thepsyion@me.com", "Skunk0202!", "123456");
            });*/
        }

        public async Task<string> Who()
        {
            return await Invoke<string>("Who", 5);
        }

        public void Error(string message)
        {
            
        }

        public virtual async Task HubConnection_Reconnecting(Exception arg)
        {

        }

        public virtual async Task HubConnection_Reconnected(string arg)
        {

        }

        public virtual async Task HubConnection_Closed(Exception arg)
        {

        }

        public HubConnection Hub { get; set; }
        public bool Connecting = false;
        public async Task Connect()
        {
            if (!Connecting)
            {
                Connecting = true;
                try
                {
                    if(Hub == null)
                    {
                        await Setup();
                    }
                    if(Hub.State == HubConnectionState.Disconnected)
                    {
                        await Hub.StartAsync();
                    }
                }
                catch(Exception e)
                {
                }
                Connecting = false;
            }
        }
        public async Task Disconnect()
        {
            await Hub.StopAsync();
        }
    }
}
