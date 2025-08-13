using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Users
{
    public class Notification
    {
        public bool Seen { get; set; }
        public string Message { get; set; }
        public string Url { get; set; }
        public bool Clicked { get; set; }
        public string Color { get; set; }
        public Guid AvatarUserId { get; set; }
    }
}
