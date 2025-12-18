using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskMVC.Models.Authintication;
using TaskMVC.ViewModel;

namespace TaskMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManeger;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(
            UserManager<AppUser> userManeger, SignInManager<AppUser> signInManager)
        {
            _userManeger = userManeger;
            _signInManager = signInManager;
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel obj)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    FName = obj.FName,
                    LName = obj.LName,
                    UserName = obj.Email,
                    Email = obj.Email,
                };
                var result = await _userManeger.CreateAsync(user, obj.Password);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                

            }
            return View(obj);
        }

            [HttpGet]
            public IActionResult Login()
            {
                return View();
            }

        //LOGIN

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel obj)
        {
            if (ModelState.IsValid)
            {

                var result = await _signInManager.PasswordSignInAsync(
                        obj.Email,
                        obj.Password,
                        obj.RememberMe, false );
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");

                }

                
            }
            return View(obj);
        }

        //LOGE OUT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

    }
}