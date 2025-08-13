using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Logic;
using MoltenCore.TestPortal.Data;
using MoltenCore.Web.Controllers;
using MoltenCore.Web.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MoltenCore.TestPortal
{
    public class GuestController : BaseController
    {
        public GuestController(SessionService session) : base(session)
        {
        }

        public async Task<IActionResult> Index()
        {
            var t = Session.Data.Set<TestChild>().Include(s => s.Tenant).Include(s => s.Creator).FirstOrDefault();
            Session.Data.TenantId = t.Tenant.Id;

           var c = await  t.Logic(Session).Comment("derp", Session.Data.Users.ToList().First(), null, null, null);

            return View();
        }
    }
}
