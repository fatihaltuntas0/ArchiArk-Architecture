using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.RoleDTOs;
using ArchiArk.WebUI.Services.RoleServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController(IRoleService service) : CrudController<ResultRoleDto, CreateRoleDto, UpdateRoleDto>(service)
    {
    }
}
