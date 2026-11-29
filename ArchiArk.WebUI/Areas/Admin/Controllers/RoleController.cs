using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.RoleDTOs;
using ArchiArk.WebUI.Services.RoleServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController(IRoleService service) : CrudController<ResultRoleDto, CreateRoleDto, UpdateRoleDto>(service)
    {
        [HttpGet]
        public async Task<IActionResult> Permissions(Guid id)
        {
            var response = await service.GetPermissionsAsync(id);
            if (response.IsFailure)
            {
                TempData["Error"] = ErrorMessages(response.Errors);
                return RedirectToAction(nameof(Index));
            }

            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Permissions(UpdateRolePermissionsDto dto)
        {
            var response = await service.UpdatePermissionsAsync(dto);

            if (response.IsFailure)
                TempData["Error"] = ErrorMessages(response.Errors);
            else
                TempData["Success"] = "İzinler kaydedildi. Değişiklik, kullanıcılar yeniden giriş yaptığında geçerli olur.";

            return RedirectToAction(nameof(Index));
        }
    }
}
