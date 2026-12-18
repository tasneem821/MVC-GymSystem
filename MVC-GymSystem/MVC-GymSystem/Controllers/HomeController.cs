using Microsoft.AspNetCore.Mvc;
using MVC_GymSystem.Models;
using MVC_GymSystem.Services.Interfaces;
using System.Diagnostics;

namespace MVC_GymSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticsServices analyticsServices;

        public HomeController(ILogger<HomeController> logger,IAnalyticsServices analyticsServices)
        {
            _logger = logger;
            this.analyticsServices = analyticsServices;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var data =await analyticsServices.GetData(ct);
            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
