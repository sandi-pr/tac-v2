using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Users
{
    public class ChatRoom
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public Guid Id { get; set; }
        public DateTime? LastUpdated { get; set; }
        public DateTime LastMeLastMessageRecievedssage { get; set; }
        public string LastMessage { get; set; }

        public string LastMessageTime => LastMeLastMessageRecievedssage.ToString("HH:mm");

        public User User { get; set; }
    }
}
