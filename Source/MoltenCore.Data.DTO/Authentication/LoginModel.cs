using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MoltenCore.Data.DTO.Authentication
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Email is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        public string Tenant { get; set; }
    }

    public class CanLoginModel
    {
        [Required(ErrorMessage = "Email is required")]
        public string Username { get; set; }
    }
}
