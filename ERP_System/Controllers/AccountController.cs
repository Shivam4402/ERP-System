using ERP_Model.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Controllers
{
    public class AccountController : Controller
    {
        SignInManager<IdentityUser> signInManager;


        public AccountController(SignInManager<IdentityUser> signInManager)
        {
            this.signInManager = signInManager;

        }


        public async Task<IActionResult> Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginModel lm)
        {
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(lm.Email, lm.Password, lm.isRemember, lockoutOnFailure: false);
                if (result.Succeeded)
                {

                    return Redirect("~/Home/Index");
                }

                //if (result.RequiresTwoFactor) 
                //{

                //}

                //if (result.IsLockedOut)
                //{

                //}

                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid Login Attempt");
                    return View(lm);
                }

            }

            return View(lm);
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }


    }
}
