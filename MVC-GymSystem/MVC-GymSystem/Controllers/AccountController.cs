using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MVC_GymSystem.Entities.Identity;
using MVC_GymSystem.MailHelpers;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Account;

namespace MVC_GymSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IMailServices mailServices;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IMailServices mailServices)
                {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mailServices = mailServices;
        }
        #region Login
        [HttpGet,AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost,ValidateAntiForgeryToken,AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user =await userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                var result = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");

                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked Try Again");
                    return View(model);
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid Email Or Password");
            return View(model);
        }
        #endregion

        #region Logout
        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region Forget Password
        [HttpGet,AllowAnonymous]
        public IActionResult ForgetPassword() => View();
        [HttpPost,ValidateAntiForgeryToken,AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token }, Request.Scheme);
                await mailServices.SendEmail(new Email
                {
                    To = model.Email,
                    Subject = "Reset My Password",
                    Body = EmailTemplate.ResetPassword(user.FirstName,resetLink!)
                });

            }

            return RedirectToAction(nameof(CheckYourInbox));

        }

        [HttpGet, AllowAnonymous]
        public IActionResult CheckYourInbox() => View();
        #endregion

    }
}
