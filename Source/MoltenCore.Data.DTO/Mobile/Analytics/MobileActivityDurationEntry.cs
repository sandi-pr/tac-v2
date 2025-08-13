using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile.Analytics
{
    
    public class MobileActivityDurationEntry
    {
        public TimeSpan Duration { get; set; }
        public DateTime Date { get; set; }
        public int Touches { get; set; }
        public enum Types
        {
            AppSession,
            PageSession
        }
    }
}
