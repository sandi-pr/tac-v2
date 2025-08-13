using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MoltenCore.Data.DTO.Authentication;
using MoltenCore.Data.SQL;
using MoltenCore.Web.Models;

namespace MoltenCore.Web.Portal.Controllers.Api
{
    [ApiController]
    [Route("/api/[controller]/[action]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class PrivateController : BaseApiController
    {
        private ILogger<PrivateController> _logger;

        public PrivateController(SessionService session, ILogger<PrivateController> logger) : base(session,logger)
        {
            
        }

        [HttpGet]
        public async Task<string> Thing()
        {
            return "FUCKUSALL";
        }
    }
}
