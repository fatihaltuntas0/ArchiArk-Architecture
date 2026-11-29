using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Services.UserServices;
using ArchiArk.WebUI.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous]
    public class AuthController(IUserService userService) : Controller
    {
        public IActionResult Login(string returnUrl)
        {
            // Already logged in: skip the form.
            if (User.Identity?.IsAuthenticated == true)
                return RedirectAfterLogin(returnUrl);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto, string returnUrl)
        {
            await userService.LoginAsync(loginDto, LoginTarget.Admin);
            return RedirectAfterLogin(returnUrl);
        }

        // returnUrl comes from the client, so only local URLs are followed (protects against open redirects).
        private IActionResult RedirectAfterLogin(string returnUrl)
            => Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction("Index", "Dashboard", new { area = "Admin" });

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(AuthSchemes.Admin);
            return RedirectToAction(nameof(Login));
        }
    }
}
