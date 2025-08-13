using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.Portal.Hubs
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ChatHub : BaseHub
    {
        public static class ChatHubInit
        {
           static  IServiceCollection Services;
            public static void  Init(IServiceCollection services)
            {
                Services = services;
                ChatLogic.MessageSent += ChatLogic_MessageSent;
            }

            private static void ChatLogic_MessageSent(object sender, ChatLogic.MessageSentEventArgs e)
            {
                Task.Run(async delegate
                {
                    var session = Services.BuildServiceProvider().GetService<SessionService>();
                    var logic = new ChatLogic(null, session);
                    var members = logic.RoomMembers(new Guid(e.Thread)).Select(s => s.AssignedTo.Id);
                    foreach (var user in members)
                    {
                        await Hub.NotifyUserOfMessage(e.Message, e.Thread, user);
                    }
                });
            }
        }
        public static IHubContext<ChatHub> Hub { get; set; }
        public ChatHub(ISessionService session) : base(session)
        {
            if(Hub == null)
            {
                Hub = Session.GetHub<ChatHub>();
            }
        }

        public async Task<bool> SendMessage(string id, string message)
        {
            try
            {
                var logic = new ChatLogic(Session.CurrentUser, Session);
                var room = logic.GetRoom(new Guid(id));
                var sent = logic.Send(message, room);
                /*
                var members = logic.RoomMembers(new Guid(id)).Select(s => s.Owner.Id);
                foreach(var user in members)
                {
                   await  Hub.NotifyUserOfMessage(sent, id, user);
                }*/
                return true;

            }
            catch (Exception e)
            {
                await Error(e.Message + "--" + (e.StackTrace ?? ""));
                return false;
            }
        }

        public async Task<bool> Typing(string room)
        {
            try
            {
                var messaging = new ChatLogic(Session.CurrentUser, Session);
                messaging.Typing(messaging.GetRoom(new Guid(room)));
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }


        public async Task<List<ChatRoom>> Rooms()
        {
            try
            {
                var messaging = new ChatLogic(Session.CurrentUser, Session);
                return messaging.Rooms().Include(s => s.Members).ThenInclude(o => o.AssignedTo).ToList().Select(s => s.ToModel(Session.CurrentUser)).ToList();

            }
            catch (Exception e)
            {
                await Error(e.Message + "-" + (e.StackTrace ?? ""));
                return new List<ChatRoom>();
            }
        }

        public async Task<ChatRoom> Room(string id)
        {
            try
            {
                var messaging = new ChatLogic(Session.CurrentUser, Session);
                return messaging.GetRoom(new Guid(id)).ToModel(Session.CurrentUser);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public async Task<List<ChatMessage>> MessagesBefore(string id, int before, int limit = 30)
        {

            try
            {
                var messaging = new ChatLogic(Session.CurrentUser, Session);
                var messages = messaging.MessagesBefore(new Guid(id), before).OrderBy(o => o.Created).Take(limit);
                return messages.ToList().Select(s => s.ToModel()).ToList();
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public async Task<List<ChatMessage>> MessagesAfter(string id, int after, int limit = 30)
        {

            try
            {
                var messaging = new ChatLogic(Session.CurrentUser, Session);
                var messages = messaging.MessagesAfter(new Guid(id), after).OrderByDescending(o => o.Created).Take(limit);
                return messages.ToList().Select(s => s.ToModel()).ToList();
            }
            catch (Exception e)
            {
                return null;
            }
        }
    }

    public static class ChatHubExtensions
    {
        public static async Task NotifyUserOfMessage(this IHubContext<ChatHub> hub, RoomMessage message,string room,  string userid)
        {
            await hub.ClientsForUserWithId(userid).SendAsync("MessageRecieved", room, message.ToModel());
        }
    }
}
