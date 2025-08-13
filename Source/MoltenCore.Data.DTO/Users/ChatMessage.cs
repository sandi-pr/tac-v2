using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Users
{
    public class ChatMessage
    {
        public string Message { get; set; }
        public DateTime Created { get; set; }
        public User Creator { get; set; }
        public Guid Id { get; set; }
    }
}
