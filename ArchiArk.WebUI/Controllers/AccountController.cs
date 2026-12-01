using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Security;
using ArchiArk.WebUI.Services.UserServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    // Visitor accounts of the public site (SiteCookie). Admin accounts use /Admin/Auth/Login instead.
    [AllowAnonymous]
    [ServiceFilter(typeof(ArchiArk.WebUI.Filters.PublicApiFailureFilter))]
    public class AccountController(IUserService userService) : Controller
    {
        [HttpGet("hesap/giris")]
        public IActionResult Login(string returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectAfterAuth(returnUrl);
            return View(new SiteLoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost("hesap/giris")]
        public async Task<IActionResult> Login(SiteLoginViewModel model)
        {
            model ??= new SiteLoginViewModel();

            try
            {
                await userService.LoginAsync(new LoginDto { Email = model.Email, Password = model.Password }, LoginTarget.Site);
                return RedirectAfterAuth(model.ReturnUrl);
            }
            catch (ApiValidationException ex)
            {
                AddErrors(ex, string.Empty);
            }

            model.Password = null; // never echo the password back
            return View(model);
        }

        [HttpGet("hesap/kayit")]
        public IActionResult Register(string returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectAfterAuth(returnUrl);
            return View(new SiteRegisterViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost("hesap/kayit")]
        public async Task<IActionResult> Register(SiteRegisterViewModel model)
        {
            model ??= new SiteRegisterViewModel();

            try
            {
                await userService.RegisterVisitorAsync(new RegisterVisitorDto
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Password = model.Password
                });

                // Sign the new visitor in right away
                await userService.LoginAsync(new LoginDto { Email = model.Email, Password = model.Password }, LoginTarget.Site);
                return RedirectAfterAuth(model.ReturnUrl);
            }
            catch (ApiValidationException ex)
            {
                AddErrors(ex, string.Empty);
            }

            model.Password = null;
            return View(model);
        }

        [HttpPost("hesap/cikis")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(AuthSchemes.Site);
            return Redirect("/");
        }

        // returnUrl comes from the client, so only local URLs are followed (protects against open redirects)
        private IActionResult RedirectAfterAuth(string returnUrl)
            => Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : Redirect("/");

        // API messages are shown next to the fields (PropertyName) or in the summary (no property)
        private void AddErrors(ApiValidationException ex, string prefix)
        {
            ModelState.Clear();
            foreach (var error in ex.Errors ?? [])
                ModelState.AddModelError(string.IsNullOrWhiteSpace(error.PropertyName) ? prefix : error.PropertyName, error.ErrorMessage);
        }
    }
}
