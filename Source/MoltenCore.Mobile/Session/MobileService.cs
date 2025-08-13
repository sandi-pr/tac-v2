using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Network.Hubs;
using MoltenCore.Mobile.Network.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MoltenCore.Mobile.Session
{
    public class MobileService
    {
        private Timer _timer;
        private static MobileService _current;
        public static MobileService Current
        {
            get
            {
                if (_current != null) { return _current; }
                _current = new MobileService();
                return _current;
            }
        }
        public DateTime? LastKeepAlive { get; set; }
        public Task StartAsync()
        {
            CurrentInterval = MobileSession.Current.Settings.LoopIntervalSeconds;
            MobileSession.Current.Log("Started Mobile Service");
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(MobileSession.Current.Settings.LoopIntervalSeconds));
            return Task.CompletedTask;
        }
        private int Loop  = 0;
        public int CurrentInterval { get; set; }
        
        public void DoWork(object state)
        {
            Loop++;
            MobileSession.Current.Log("Mobile Service Loop:" + Loop);
            if (!SessionHub.Current.IsConnected) 
            { 
                SessionHub.Current.Connect().Wait(); 
            }
            else
            {
                SessionHub.Current.UpdateServer();

            }
            MobileSession.Current.Log("Mobile Service running Scheduled Tasks");
            foreach (var task in MobileScheduledTask.Tasks.Where(w => w.ShouldRun))
            {
                task.Run();
            }

            if(MobileSession.Current.Settings.SendKeepAlive)
            {
                if(!LastKeepAlive.HasValue || LastKeepAlive < DateTime.Now.AddSeconds(MobileSession.Current.Settings.KeepAliveSeconds))
                {
                    var sClient = new SessionClient();
                    sClient.KeepAlive();
                }
            }

            if (CurrentInterval != MobileSession.Current.Settings.LoopIntervalSeconds)
            {
                UpdateInterval();
            }
        }

        public void UpdateInterval()
        {
            _timer?.Change(Timeout.Infinite, 0);
            StartAsync();
        }


        public Task StopAsync()
        {
            MobileSession.Current.Log("Stopped Mobile Service");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }
    }
}
