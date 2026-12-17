using GymManagmentSystemG01.Entities.Identity;
using GymManagmentSystemG01.MailHelpers;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystemG01.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IMailService mailService)
        {
           _userManager = userManager;
           _signInManager = signInManager;
            _mailService = mailService;
        }
        [HttpGet,AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost,ValidateAntiForgeryToken,AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                var result = await -SignInManager.PasswordSignInAsync(user, Model.Password, Model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                if(result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked. Try again later");
                    return View(model);
                }
            }
            ModelState.AddModelError(String.Empty, "Invalid email or password");
            return View(model);
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignInAsync();
            return RedirectToAction(nameof, (Login));
        }

        #region Forget Password
        [HttpGet,AllowAnonymous]
        public IActionResult ForgetPassword()
        {
            return View();
        }


        [HttpPost,ValidateAntiForgeryToken,AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                //https://localhost:8080/Account/ResetPassword?email=mahh@gmail.com&token=adddcdcdvdvd
                var resetLink = Url.Action("ResetPassword", "Account", new { email = model.Email,token},Request.Scheme);

                await _mailService.SendEmail(new MailHelpers.Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password"
                    Body = EmailTemplates.ResetPassowrd(user.FristName, resetLink!)
                });
                //Generic 
            }
            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet,AllowAnonymous]
        public IActionResult CheckYourInbox()
        {
            return View();
        }


        [HttpGet,AllowAnonymous]
        public IActionResult ResetPassword(string email,string token)
        {
            if (email is null || token is null)
                return BadRequest();

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost,ValidateAntiForgeryToken,AllowAnonymous]

        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null) return RedirectToAction(nameof(Login));

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if(result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed - please log in";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }
        #endregion
    }
}
