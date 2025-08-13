using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Authentication
{
    public class RegisterModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
    }
}
