using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;


namespace Ecom.Areas.User.Controllers
{
    public class UserInfoViewModel
    {
        [Required]
        [StringLength(100)]
        public string UserName { get; set; }
        [Required]
        [StringLength(100)]
        public string RealName { get; set; } = "";
        public string Email { get; set; } = "";
        public string? PhoneNumber { get; set;  }
        public string? DefaultAddress { get; set; }
    }


    [Area("User")]
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public AccountController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            return View(new UserInfoViewModel
            {
                UserName = user.UserName ?? "N/A",
                RealName = user.RealName,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                DefaultAddress = user.DefaultAddress,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(UserInfoViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            user.RealName = model.RealName.Trim();
            user.PhoneNumber = model.PhoneNumber;
            user.DefaultAddress = model.DefaultAddress;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                    ModelState.AddModelError("", item.Description);
                return View(model);
            }
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction(nameof(Index));
        }

    }
}
