using Microsoft.IdentityModel.Tokens;
using MoltenCore.Data;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.SQL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class SecurityLogic : BaseLogic
    {
        public SecurityLogic(DBUser user, ISessionService service) : base(user, service) { }

        public DBUser ConvertJwttokentoUser(string token)
        {
            var mySecret = Settings.Current().Security.JWTSecret;
            var mySecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(mySecret));

            var myIssuer = Settings.Current().Security.JWTValidIssuer;
            var myAudience = Settings.Current().Security.JWTValidAudience;

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = myIssuer,
                    ValidAudience = myAudience,
                    IssuerSigningKey = mySecurityKey
                }, out SecurityToken validatedToken);
            }
            catch
            {
                return null;
            }
            var user = GetClaim(token, ClaimTypes.Name);
            return Data.SafeUsers.SingleOrDefault(s => s.Email == user);
        }

        private string GetClaim(string token, string claimType)
        {

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

            var stringClaimValue = securityToken.Claims.First(claim => claim.Type == claimType).Value;
            return stringClaimValue;
        }
    }
}
