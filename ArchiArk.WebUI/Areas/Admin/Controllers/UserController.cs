using ArchiArk.WebUI.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController(IUserService userService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await userService.GetAllUsersAsync();
            return View(response.Data);
        }
    }
}
