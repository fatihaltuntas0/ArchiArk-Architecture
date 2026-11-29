using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Services.UserServices;
using ArchiArk.WebUI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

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

        public async Task<IActionResult> AssignRole(Guid id)
        {
            var response = await userService.GetUserForRoleAssign(id);
            if (response.IsFailure)
            {
                TempData["Error"] = ErrorMessages(response.Errors);
                return RedirectToAction(nameof(Index));
            }

            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole(List<AssignRoleDto> assignRoleDto)
        {
            var response = await userService.AssignRoleAsync(assignRoleDto);

            if (response.IsFailure)
                TempData["Error"] = ErrorMessages(response.Errors);
            else
                TempData["Success"] = "Kullanıcının rolleri güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        private static string ErrorMessages(List<Error> errors)
            => string.Join(" ", (errors ?? []).Select(e => e.ErrorMessage));
    }
}
