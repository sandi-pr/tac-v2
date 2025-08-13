using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile.Analytics
{
    public class AppEvent
    {
        public string DeviceId { get; set; }
        public AppEvent(string deviceid) { DeviceId = deviceid; }
    }
}
