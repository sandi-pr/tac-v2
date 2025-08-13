using MoltenCore.Attributes;
using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using MoltenCore.Constants.Enums;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "Messaging",
AutoNav = AutoNav.None,
Name = "Chat Room",
Description = "Allows users to share a messaging thread.",
Plural = "Chat Rooms",
        AuditTrail =false,
Icon = "fad fa-comments")]
    public class Room : BaseEntity
    {
        public Room() : base()
        {

        }

        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(20)]
        public string Icon { get; set; }

        [MaxLength(100)]
        public RoomType Type { get; set; }

        public bool HasNew(DBUser user)
        {
            if(Members != null)
            {
                if(Members.Where(w => w.AssignedTo.Id == user.Id).Any())
                {
                    var me = Members.Where(w => w.AssignedTo.Id == user.Id).FirstOrDefault();
                    if(me != null)
                    {
                        return me.LastCheck < LastMessageRecieved;
                    }
                }
            }
            return false;
        }

        public virtual IEnumerable<RoomMember> Members { get; set; }
        public virtual IEnumerable<RoomMessage> Messages { get; set; }
        public DateTime LastMessageRecieved { get; set; }

        [MaxLength(100)]
        public string LastMessage { get; set; }

        public enum RoomType
        {
            Personal,
            Group,
            Channel
        }
    }
}
