using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile.Analytics
{
    public class PageEvent
    {
        public PageEvent() { }
        public string Title { get; set; }
        public string Type { get; set; }
        public string DeviceId { get; set; }
        public PageEvent( string title, string type, string deviceid)
        {
            Type = type;
            Title = title;
            DeviceId = deviceid;
        }

        public override string ToString()
        {
            return Title + "/" + Type;
        }
    }
}
