using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "Messaging",
AutoNav = AutoNav.None,
Name = "Chat Room Message State",
Description = "Represents the state of a message for a specific user.",
Plural = "Chat Rooms Message States",
            AuditTrail = false,
Icon = "fad fa-comments")]
    public class RoomMessageState : BaseEntity
    {
        public RoomMessageState() : base()
        {

        }      
        
        public virtual RoomMessage Message { get; set; }

        public bool Seen { get; set; }
        public bool Hidden { get; set; }
    }
}
