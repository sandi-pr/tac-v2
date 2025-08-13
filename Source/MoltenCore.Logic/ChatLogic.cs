using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class ChatLogic : BaseLogic
    {
        public static event EventHandler<MessageSentEventArgs> MessageSent;
        protected virtual void OnMessageSent(MessageSentEventArgs e)
        {
            var handler = MessageSent;
            handler?.Invoke(this, e);
        }

        public class MessageSentEventArgs
        {
            public string Thread { get; set; }
            public RoomMessage Message { get; set; }
        }
   
        public ChatLogic(DBUser user, ISessionService session) : base(user, session) { }

        public IQueryable<Room> Rooms()
        {
            return Data.Set<Room>().Include(s => s.Members).ThenInclude(s => s.AssignedTo).Where(w => w.Members.Where(x => x.AssignedTo.Id == User.Id).Any());
        }

        public IQueryable<Room> Rooms(string search)
        {
            if (!String.IsNullOrEmpty(search)) {
                return Data.Set < Room>().Include(o => o.Members).Where(w => w.Members.Where(x => x.AssignedTo.Id == User.Id).Any()).Where(w => w.Name.Contains(search) || w.Members.Where(w => w.AssignedTo.FirstName.Contains(search) || w.AssignedTo.LastName.Contains(search) || w.AssignedTo.Email.Contains(search) || w.AssignedTo.PhoneNumber.Contains(search)).Any());
            }
            return Data.Set < Room>().Where(w => w.Members.Where(x => x.AssignedTo.Id == User.Id).Any());
        }
        public IQueryable<RoomMessage> MessagesBefore(Guid id, int beforeRef, int amount = 30)
        {
            return Data.Set < RoomMessage>().Where(w => w.Room.Id == id && w.Ref < beforeRef).Include(s => s.Creator).OrderByDescending(o => o.Ref).Take(amount).OrderBy(o => o.Ref);
        }
        public IQueryable<RoomMessage> MessagesAfter(Guid id, int afterRef, int amount = 30)
        {
            return Data.Set < RoomMessage>().Where(w => w.Room.Id == id && w.Ref > afterRef).Include(s => s.Creator).OrderByDescending(o => o.Ref).Take(amount).OrderBy(o => o.Ref);
        }

        public IQueryable<RoomMessage> RecentMessages(Guid id, int count)
        {
            return Data.Set<RoomMessage>().Where(w => w.Room.Id == id).OrderByDescending(o => o.Created).Take(count);
        }


        public Room GetRoom(Guid id)
        {
            return Data.Set<Room>().Include(s => s.Members).ThenInclude(o => o.AssignedTo).SingleOrDefault(w => w.Id == id);
        }

        public IQueryable<RoomMember> RoomMembers(Guid id)
        {
            return Data.Set<RoomMember>().Where(w => w.Room.Id == id);
        }


        public void Typing(Room room)
        {
            Typing(room.Id);
        }

        public void Typing(Guid room)
        {
            Task.Run(delegate
            {
                using (var db = Session.NewContext())
                {
                    var member = db.Set<RoomMember>().IgnoreQueryFilters().Single(s => s.Room.Id == room && s.AssignedTo.Id == User.Id);
                    member.LastKeystroke = DateTime.Now;
                    db.PushChanges();
                    db.Database.CloseConnection();
                }
            });
        }

        public void CheckedMessages(Room room)
        {
            CheckedMessages(room.Id);
        }
        public void CheckedMessages(Guid room)
        {
            Task.Run(delegate
            {
                using (var db = Session.NewContext())
                {
                    var member = db.Set<RoomMember>().IgnoreQueryFilters().Single(s => s.Room.Id == room && s.AssignedTo.Id == User.Id);
                    member.LastCheck = DateTime.Now;
                    db.PushChanges();
                    db.Database.CloseConnection();
                }
            });
        }
        public RoomState MemberStatus(Room room, DBUser user)
        {
            return MemberStatus(room.Id, user.Id);
        }

        public RoomState MemberStatus(Guid room, string userid)
        {
            using(var db = Session.NewContext())
            {
                var user = db.Users.Single(s => s.Id == userid);
                var status = db.Set<RoomMember>().SingleOrDefault(s => s.Room.Id == room && s.AssignedTo.Id == userid);
                db.Database.CloseConnection();
                var statusMessage = "";
                if (status != null)
                {
                    if (status.IsTyping)
                    {
                        statusMessage = "Typing..";
                    }
                    else if (user.IsOnline)
                    {
                        statusMessage = "Online";
                    }
                    else if (user.IsRecentlyOnline)
                    {
                        statusMessage = "Recently Online";
                    }
                    else if (user.LastRequest.HasValue)
                    {
                        statusMessage = "Last seen " + user.LastRequest.Value.ToString("dd/MM/yyyy HH:mm");
                    }
                    else
                    {
                        statusMessage = "Offline";
                    }
                }
                return new RoomState() {  LastOthercheck = status.LastCheck, Status= statusMessage };
            }
        }


        public Room NewRoom(string userid, bool save = true)
        {
            var user = Data.SafeUsers.Single(s => s.Id == userid);
            var room = new Room() { Type = Room.RoomType.Personal, LastMessageRecieved = DateTime.Now };
            var them = new RoomMember() { AssignedTo = user, Room = room };
            var me = new RoomMember() { AssignedTo = User, Room = room };

            Data.Add(room);
            Data.Add(them);
            Data.Add(me);
            if (save)
            {
                Session.SaveChanges();
            }
            return room;
        }
        public RoomMessage Send(string message, Room room, string filePath = null, string filename = null)
        {
            return Send(message, room.Id, filePath, filename);
        }
        public RoomMessage Send(string message, Guid roomid, string filePath = null, string filename = null)
        {
            using(var db = Session.NewContext())
            {
                var room = db.Set<Room>().Include(s => s.Tenant).Single(s => s.Id == roomid);
                var user = db.Users.Single(s => s.Id == User.Id);
                var newMessage = new RoomMessage() { Message = message, Room = room, Tenant = room.Tenant, Creator = user, Created = DateTime.Now, File = new Data.SQL.Entities.Owned.UploadedFile() };
                db.Set<RoomMessage>().Add(newMessage);

                if (filePath != null) { newMessage.File.WriteFile(filePath, filename, Session.WebUploadPath, newMessage.GetType().GetProperty(nameof(newMessage.File))); }

                room.LastMessage = new String(message?.Take(99).ToArray());
                room.LastMessageRecieved = DateTime.Now;
                db.PushChanges();

                OnMessageSent(new MessageSentEventArgs() { Message = newMessage, Thread = room.Id.ToString()});
                db.Database.CloseConnection();
                return newMessage;
            }
        }
    }
}
