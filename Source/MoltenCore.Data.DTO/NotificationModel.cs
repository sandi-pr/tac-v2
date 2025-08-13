using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class NotificationModel
    {
        public string AvatarUrl { get; set; }
        public string AvatarInitials { get; set; }
        public string AvatarColor { get; set; }

        public string Title { get; set; }
        public string Text { get; set; }
        public DateTime Created { get; set; }

        public string Handler { get; set; }
        public string IconClass { get; set; }
        public string IconColorClass { get; set; }

        public bool Seen { get; set; }
        public bool Important { get; set; }
    }
}
