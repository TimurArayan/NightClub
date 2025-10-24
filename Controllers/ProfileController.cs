using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using NightClub.Models;
using Microsoft.AspNetCore.Authorization;

namespace NightClub.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ProfileController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return View(null);

            var roles = await _userManager.GetRolesAsync(user);
            var model = new ProfileViewModel
            {
                Email = user.Email,
                UserName = user.UserName,
                Role = roles.FirstOrDefault() ?? "Неизвестно"
            };

            return View(model);
        }
    }
}
