using GymManagmentSystemG01.Entities.Identity;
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

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager)
        {
           _userManager = userManager;
           _signInManager = signInManager;
        }
        [HttpGet,AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost,ValidateAntiForgeryToken,AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel)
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
    }
}
