using GymManagementSystem.BLL.Services.Account.AccountViewModels;
using GymManagementSystem.DAL.Applications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private ILogger<AccountController> logger;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILogger<AccountController> logger)
        {
            _userManager = userManager;
            this.signInManager = signInManager;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (loginViewModel == null || !ModelState.IsValid) 
                return View(loginViewModel);
            var user =await _userManager.FindByEmailAsync(loginViewModel.Email);
            if (user == null)
            {
                ModelState.AddModelError("InvalidLogin", "Invalid Email");
                 return View(loginViewModel);
            }
            var result = await signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, false);
            if (result.Succeeded)
            {
                logger.LogInformation("Login is successful");
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            else if (result.IsLockedOut)
            {
                logger.LogWarning("User locked out");
                ModelState.AddModelError(string.Empty, "This account is locked");
                return View(loginViewModel);
            }
            else
            {
                logger.LogWarning("Password is incorrect");
                ModelState.AddModelError(nameof(loginViewModel.Password), "Invalid Password");
                return View(loginViewModel);
            }


        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
