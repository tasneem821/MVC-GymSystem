using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;

namespace MVC_GymSystem.Controllers
{
    public class PlanController : Controller
    {
        //private AppDBContext gymDbContext = new();
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            //var plans = await gymDbContext.Plans.ToListAsync();
            return View(plans);
        }

    }
}
