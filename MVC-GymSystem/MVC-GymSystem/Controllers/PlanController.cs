using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.ViewModels;

namespace MVC_GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanReposatiry _planReposatiry;
        private readonly IMemberShipReposatiry memberShipReposatiry;

        public PlanController(IPlanReposatiry planReposatiry,IMemberShipReposatiry memberShipReposatiry)
        {
            this._planReposatiry = planReposatiry;
            this.memberShipReposatiry = memberShipReposatiry;
        }
        //private AppDBContext gymDbContext = new();
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            //var plans = await gymDbContext.Plans.ToListAsync();
            //var plans = _planReposatiry.GetAllAsync();
            //return View(plans);
            var plans =await _planReposatiry.GetAllAsync();
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                Name = p.Name
            });
            return View(planViewModels);
        }
        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var plan = await _planReposatiry.GetPlanByIdAsync(id, ct);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            var HasMemberShipAsync = await memberShipReposatiry.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }

            var PlanViewModel = new UpdateViewModel()
            {
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                PlanName = plan.Name
            };
            return View(PlanViewModel);
        
        }
        #endregion
        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateViewModel updateView,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updateView);
            var plan = await _planReposatiry.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            var HasMemberShipAsync = await memberShipReposatiry.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            plan.Description = updateView.Description;
            plan.Price = updateView.Price;
            plan.DurationDays = updateView.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planReposatiry.UpdatedAsync(ct) > 0;
            if (result)
            {
                TempData["SucessMessage"] = "Plan Updated Sucessfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed to Updated");
                return View(updateView);
            }
        }
        #endregion
        #endregion
    }
}
