using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "Messaging",
AutoNav = AutoNav.None,
Name = "Chat Room Member",
Description = "Represents a users permissions to see a given chat rooms thread.",
Plural = "Chat Rooms Members",
            AuditTrail = false,
Icon = "fad fa-comments")]
    public class RoomMember : BaseEntity
    {
        public RoomMember() : base()
        {
            LastKeystroke = DateTime.Now.AddYears(-100);
            LastCheck = DateTime.Now.AddYears(-100);
            LastMessage = DateTime.Now.AddYears(-100);
        }      
        
        public virtual Room Room { get; set; }
        public DateTime LastKeystroke { get; set; }
        public DateTime LastCheck { get; set; }
        public DateTime LastMessage { get; set; }

        public bool IsTyping
        {
            get
            {
                return LastKeystroke > DateTime.Now.AddSeconds(-2);
            }
        }
    }
}
