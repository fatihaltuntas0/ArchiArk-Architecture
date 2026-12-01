using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Security;
using ArchiArk.WebUI.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    // The logged-in panel user's own profile. Any panel user may use it: no module permission applies.
    [Area("Admin")]
    [AuthenticatedOnly]
    public class ProfileController(IUserService userService) : Controller
    {
        [HttpGet]
        public IActionResult Index() => View(new ChangePasswordViewModel());

        [HttpPost]
        public async Task<IActionResult> Index(ChangePasswordViewModel model)
        {
            model ??= new ChangePasswordViewModel();

            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Yeni şifre ve tekrarı aynı olmalıdır.");
                return View(new ChangePasswordViewModel());
            }

            // ApiValidationException (wrong current password, weak new password) is shown by ValidationExceptionFilter
            await userService.ChangePasswordAsync(new ChangePasswordDto
            {
                CurrentPassword = model.CurrentPassword,
                NewPassword = model.NewPassword
            });

            TempData["Success"] = "Şifreniz değiştirildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
