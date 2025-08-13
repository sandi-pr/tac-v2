using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "Messaging",
AutoNav = AutoNav.None,
Name = "Chat Room Message",
Description = "Represents a single message in a chat room.",
Plural = "Chat Rooms Messages",
            AuditTrail = false,
Icon = "fad fa-comments")]
    public class RoomMessage : BaseEntity
    {
        public RoomMessage() : base()
        {

        }      
        
        public virtual Room Room { get; set; }
        [MaxLength(8000)]
        public string Message { get; set; }

        public UploadedFile File { get; set; }
    }
}
