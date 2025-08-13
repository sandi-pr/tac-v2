using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MoltenCore.Attributes
{
    public  class Core
    {
        public class Tenant
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
        }
        public class User
        {
            public string Id { get; set; }
            public string Name { get; set; }
        }

        public class Organisation
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
        }


        public class CoreContext
        {
            public string Language { get; set; }
            List<KeyValuePair<string, string>>  _Claims;
            List<KeyValuePair<string, string>> Claims
            {
                get
                {
                    if (_Claims != null) { return _Claims; }
                    if(Thread.CurrentPrincipal != null)
                    {
                        var c = Thread.CurrentPrincipal as ClaimsPrincipal;
                        var x = c.Claims.Select(s => new KeyValuePair<string, string>(s.Type, s.Value)).ToList();
                        _Claims = x;
                        return _Claims;
                    }
                    _Claims = GetUserValues.Invoke();
                    var claims = _Claims.Select(s => new Claim(s.Key, s.Value)).ToList();
                    var identity = new ClaimsIdentity(claims, "TestAuthType");
                    var claimsPrincipal = new ClaimsPrincipal(identity);
                    Thread.CurrentPrincipal = claimsPrincipal;
                    return _Claims;
                }
            }
            public Organisation Organisation
            {
                get
                {
                    var t = Claims.FirstOrDefault(f => f.Key == "Organisation");
                    if (t.Value == null) { return null; }
                    var id = new Guid(t.Value);
                    return new Organisation() { Id = id,/* Name = Claims.FirstOrDefault(f => f.Key == "OrganisationName").Value*/ };
                }
            }

            public Tenant Tenant
            {
                get
                {
                    var t = Claims.FirstOrDefault(f => f.Key == "Tenant");
                    if (t.Value == null) { return null; }
                    var id = new Guid(t.Value);
                    return new Tenant() { Id = id, /*Name = Claims.FirstOrDefault(f => f.Key == "TenantName").Value*/ };
                }
            }

            public User User
            {
                get
                {
                    var t = Claims.FirstOrDefault(f => f.Key == "Id");
                    if (t.Value == null) { return null; }
                    var id = t.Value;
                    return new User() { Id = id, /*Name = Claims.FirstOrDefault(f => f.Key == "Name").Value*/ };
                }
            }
        }

        public static CoreContext Current
        {
            get
            {
                return new CoreContext();
            }
        }

      

        public static Func<List<KeyValuePair<string, string>>> GetUserValues { get; set; } = () => { return new List<KeyValuePair<string, string>>(); };
    }
}
