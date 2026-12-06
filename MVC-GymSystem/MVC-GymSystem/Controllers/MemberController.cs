using Microsoft.AspNetCore.Mvc;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Members;

namespace MVC_GymSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task< IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var members = await _memberService.GetMemberDetailsAsync(id, ct);
            if(members is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(members);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.CreateMemberAsync(model, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "A member with this Email or phone exists or is not old enough");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdate(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "The Member Not Found";
                return RedirectToAction(nameof(Index));

            }

            return View(member);
        }

        [HttpPost]

    public async Task<IActionResult> Edit(int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Change Were Saved");
                return View(model);
            }
            TempData["SucessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var member =await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "This Member is Deleted Successfully";

            }
            else
            {
                TempData["ErrorMessage"] = "The Member Cannot Be Deleted";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
