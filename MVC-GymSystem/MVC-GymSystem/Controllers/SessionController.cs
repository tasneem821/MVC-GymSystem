using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Sessions;

namespace MVC_GymSystem.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _sessionService.GetAllSessionsAsync(ct));
        #endregion

        #region Details
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateTrainersDropDownAsync(ct);
            return View(new CreateSessionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (model.EndDate <= model.StartDate)
                ModelState.AddModelError(nameof(model.EndDate), "End date must be after start date.");

            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Could not create this session.");
            }

            await PopulateTrainersDropDownAsync(ct);
            return View(model);
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTrainersDropDownAsync(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (model.EndDate <= model.StartDate)
                ModelState.AddModelError(nameof(model.EndDate), "End date must be after start date.");

            if (ModelState.IsValid)
            {
                var result = await _sessionService.UpdateSessionAsync(id, model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session Updated Successfully";
                    return RedirectToAction(nameof(Details), new { id });
                }
                ModelState.AddModelError(string.Empty, "No changes were saved.");
            }

            await PopulateTrainersDropDownAsync(ct);
            return View(model);
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.RemoveSessionAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Session Cannot Be Deleted";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Helper
        private async Task PopulateTrainersDropDownAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(
                await _sessionService.GetTrainerSelectListAsync(ct), "Id", "Name");
        }
        #endregion
    }
}
