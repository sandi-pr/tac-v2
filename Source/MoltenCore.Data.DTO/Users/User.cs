using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Users
{
    public class User
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName => (FirstName ?? "") + " " + (LastName ?? "");
        public string Initials { get; set; }

        public string UserColor { get; set; }
        public string Cover { get; set; }
        public string Avatar { get; set; }
        public string Id { get; set; }
    }
}
