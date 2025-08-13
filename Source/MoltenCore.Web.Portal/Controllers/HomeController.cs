using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoltenCore.Data;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Web.Models;
using static MoltenCore.Logic.CoreLogic;

namespace MoltenCore.Web.Controllers
{
    public class HomeController : BaseController
    {
        public static List<Func<HomeController, ActionResult>> DefaultPathHooks = new List<Func<HomeController, ActionResult>>();
        private readonly ILogger<HomeController> _logger;
        public HomeController(ILogger<HomeController> logger, SessionService session) : base (session)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            foreach(var handler in DefaultPathHooks)
            {
                var result = handler(this);
                if(result != null)
                {
                    return result;
                }
            }
            return Redirect("/core/view/user/home");
        }

        public async Task<ActionResult> SheduledTasks(string id)
        {
            if(id == Settings.Current().Security.EncryptionKey)
            {
                await CoreService.Current.PerformTasks(Session);
                return Json(true);
            }
            return Json(false);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

}
