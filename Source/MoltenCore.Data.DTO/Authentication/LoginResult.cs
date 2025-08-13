using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Authentication
{
    public class LoginResult
    {
        public bool Success { get; set; }
        public Exception Error { get; set; }
    }
}
