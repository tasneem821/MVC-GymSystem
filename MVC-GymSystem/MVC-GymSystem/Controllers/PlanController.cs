using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Plans;

namespace MVC_GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        //private readonly IPlanReposatiry _planReposatiry;
        //private readonly IMemberShipReposatiry memberShipReposatiry;

        //public PlanController(IPlanReposatiry planReposatiry,IMemberShipReposatiry memberShipReposatiry)
        //{
        //    this._planReposatiry = planReposatiry;
        //    this.memberShipReposatiry = memberShipReposatiry;
        //}
        //private AppDBContext gymDbContext = new();

        public PlanController(IPlanService planService)
        {
            this._planService = planService;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            //var plans = await gymDbContext.Plans.ToListAsync();
            //var plans = _planReposatiry.GetAllAsync();
            //return View(plans);
            var plans = await _planService.GetAllPlansAsync();
            return View(plans);
        }
        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var plan = _planService.GetUpdatedPlansAsync(id, ct);
            if(plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Editted";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        #endregion
        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateViewModel updateView,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updateView);
            var result = await _planService.UpdatePlanAsync(id, updateView, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Edited Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "plan Failed To Update");
                return View(updateView);
            }
        }
        #endregion
        #endregion

        public async Task<IActionResult>ToggleStatus(int id,CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change plan status";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
