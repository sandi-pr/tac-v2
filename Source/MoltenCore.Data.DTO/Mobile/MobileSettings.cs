using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class MobileSettings
    {
        public int NetworkTimeout { get; set; } = 60;

        public bool SendRealtimeEvents { get; set; } = true;
        public bool SendPageAppearedEvent { get; set; } = true;
        public bool SendPageDisappearedEvent { get; set; } = true;
        public bool SendPageSessionCompleted { get; set; } = true;
        public bool SendPageTouchevent { get; set; } = true;
        public bool SendAppLaunchEvent { get; set; } = true;
        public bool SendAppSleepEvent { get; set; } = true;
        public bool SendAppSessionEvent { get; set; } = true;


        public bool SendUserLocation { get; set; }


        public bool SendKeepAlive { get; set; } = true;
        public int KeepAliveSeconds { get; set; } = 120;

        public bool SavePassword { get; set; } = true;


        public bool EnableLogging { get; set; } = true;
        public bool EnableRemoteLogging { get; set; } = false;


        public int LoopIntervalSeconds { get;  set; } = 30;
        public string UserAgent { get; set; } = "Molten Core App";
    }
}
