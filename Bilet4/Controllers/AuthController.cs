using Bilet4.Migrations;
using Bilet4.Models;
using Bilet4.Utilities.Enums;
using Bilet4.ViewModels.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Bilet4.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthController(UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            AppUser user = new AppUser()
            {
                FullName = vm.FullName,
                UserName = vm.UserName,
                Email = vm.Email
            };


            var role = UserRole.Member.ToString();

            if (!_userManager.Users.Any())
            {
                role = UserRole.Admin.ToString();
            }


            var result = await _userManager.CreateAsync(user, vm.Password);


            if (!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(vm);
            }


            await _userManager.AddToRoleAsync(user, role);
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }


        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            AppUser? user = await _userManager.FindByNameAsync(vm.UserNameOrEmail) ?? await _userManager.FindByEmailAsync(vm.UserNameOrEmail);

            if(user is null)
            {
                return NotFound();
            }



            var result = await _signInManager.PasswordSignInAsync(user, vm.Password, true, true);

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Your account blocked");
                return View(vm);
            }

            if (!result.Succeeded)
            {

                ModelState.AddModelError(string.Empty, "Can not Login");
                return View(vm);
            }

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        public async Task<IActionResult> CreateRole()
        {
            foreach (var roleName in Enum.GetNames(typeof(UserRole)))
            {
                if(!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
            return View();
        }

    }
}
