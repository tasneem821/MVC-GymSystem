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

    }
}
