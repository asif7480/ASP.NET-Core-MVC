using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RoleBasedAuth.Models;
using RoleBasedAuth.ViewModels;

namespace RoleBasedAuth.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public IActionResult Register()
        {
            ViewBag.Roles = new SelectList(new[] { "Instructor", "Staff" });
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.UserName, Email = model.Email, City = model.City };

                var result = await userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, model.Role);
                    return RedirectToAction("Login");
                }

            }

            //ViewBag.Roles = new SelectList(new[] { "Instructor", "Staff" });
            return View(model);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userExists = await userManager.FindByEmailAsync(model.Email);
                
                if (userExists == null)
                {
                    return NotFound();
                }

                var result = await signInManager.PasswordSignInAsync(
                    userExists.UserName, 
                    model.Password, 
                    isPersistent: false, 
                    lockoutOnFailure: false
                );

                if (result.Succeeded)
                {
                    var roles = await userManager.GetRolesAsync(userExists);

                    if (roles.Contains("Admin"))
                        return RedirectToAction("Dashboard", "Account");
                    else if (roles.Contains("Instructor"))
                        return RedirectToAction("Dashboard", "Account");
                    else
                        return RedirectToAction("Dashboard", "Account");
                }
            }
            return View(model);
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
