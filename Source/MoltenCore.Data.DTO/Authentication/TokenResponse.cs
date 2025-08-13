using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Authentication
{
    public class TokenResponse
    {
        public string Token { get; set; }
        public DateTime Expires { get; set; }

        public bool Expired => Expires < DateTime.Now;
    }

    public class CanLoginResponse
    {
        public List<Tenant> Tenants { get; set; } = new List<Tenant>();
        public bool Success { get; set; }
        public class Tenant
        {
            public string Name { get; set; }
            public string Id { get; set; }
        }
    }
}
