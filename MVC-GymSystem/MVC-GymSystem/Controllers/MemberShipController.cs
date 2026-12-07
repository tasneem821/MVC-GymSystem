using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_GymSystem.Services.Classes;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.MemberShip;

namespace MVC_GymSystem.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }

        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
=> View(await memberShipService.GetAllMembershipsAsync(ct));
        #endregion
        #region Create
        [HttpGet]
        public async Task<IActionResult>Create (int? id,CancellationToken ct)
        {
            await populateDropDownAsync(ct);
            return View(new CreateMemberShipViewModel { MemberId = id ?? 0, StartDate = DateTime.Today });
        }

        [HttpPost]
        public async Task<IActionResult>Create(CreateMemberShipViewModel model,CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await memberShipService.CreateMembershipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "MemberShip Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Can not Create This MemberShip");

            }
            await populateDropDownAsync(ct);
            return View(model);
        }
        #endregion

        #region Delete
        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId,CancellationToken ct)
        {
            var result = await memberShipService.CancelMemberShipAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership is Cancelled";
            }
            else
            {
                TempData["ErrorMessage"] = "Membership can not be cancelled";

            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Helper
        private async Task populateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await memberShipService.GetMemberSelectListViewsAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await memberShipService.GetPlanSelectListViewsAsync(ct), "Id", "Name");
        }
        #endregion
    }
}
