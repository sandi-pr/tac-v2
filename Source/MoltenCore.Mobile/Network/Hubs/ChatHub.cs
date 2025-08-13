using MoltenCore.Data.DTO.Users;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Mobile.Session;

namespace MoltenCore.Mobile.Network.Hubs
{
    public class ChatHub : HubClientBase
    {
        private static ChatHub _Current;
        public static ChatHub Current
        {
            get
            {
                if (_Current != null) { return _Current; }
                _Current = new ChatHub();
                _Current.Setup();
                return _Current;
            }
        }
        public int Timeout = 6;
        public ChatHub() : base("/hubs/chat")
        { 

        }

        public override void SetupRecievers()
        {
            Hub.On<string,ChatMessage>("MessageRecieved", (roomid, message) => {
                OnMessageRecieved(new Events.MessageRecievedArgs() { Message = message, Thread = roomid });
            });
        }

        public class Events
        {
            public class MessageRecievedArgs : EventArgs
            {
                public string Thread { get; set; }
                public ChatMessage Message { get; set; }
            }
        }

        public event EventHandler<Events.MessageRecievedArgs> MessageRecieved;

        protected virtual void OnMessageRecieved(Events.MessageRecievedArgs e)
        {
            EventHandler<Events.MessageRecievedArgs> handler = MessageRecieved;
            handler?.Invoke(this, e);
        }

        public async Task<bool> SendMessage(string id, string message)
        {
            return await Invoke<bool>("SendMessage",Timeout, id, message);
        }

        public async Task<bool> Typing(string room)
        {
            return await Invoke<bool>("Typing", Timeout, room);
        }

        public async Task<List<ChatRoom>> Rooms()
        {
            return await Invoke<List<ChatRoom>>("Rooms", Timeout);
        }

        public async Task<ChatRoom> Room(string id)
        {
            return await Invoke<ChatRoom>("Room", Timeout, id);
        }

        public async Task<List<ChatMessage>> MessagesBefore(string id, DateTime date, int limit = 30)
        {
            return await Invoke<List<ChatMessage>>("MessagesBefore", Timeout,id, date, limit);
        }

        public async Task<List<ChatMessage>> MessagesAfter(string id, DateTime date, int limit = 30)
        {
            return await Invoke<List<ChatMessage>>("MessagesAfter", Timeout,id, date, limit);
        }
    }
}
