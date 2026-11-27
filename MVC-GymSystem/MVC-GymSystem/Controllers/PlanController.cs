using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Reposatries.Interfaces;

namespace MVC_GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanReposatiry _planReposatiry;

        public PlanController(IPlanReposatiry planReposatiry)
        {
            this._planReposatiry = planReposatiry;
        }
        //private AppDBContext gymDbContext = new();
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            //var plans = await gymDbContext.Plans.ToListAsync();
            return View(_planReposatiry);
        }

    }
}
