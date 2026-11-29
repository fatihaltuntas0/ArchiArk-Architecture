using ArchiArk.API.Security;
using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleDTOs;
using ArchiArk.Business.DTOs.RolePermissionDTOs;
using ArchiArk.Business.Services.RolePermissionServices;
using ArchiArk.Business.Services.RoleServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController(IRoleService roleService, IRolePermissionService rolePermissionService) : BaseApiController
    {

        [HttpPost("register")]
        public async Task<ActionResult<BaseResult<object>>> CreateRole(CreateRoleDto createRoleDto) => ToActionResult(await roleService.CreateRole(createRoleDto));

        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultRoleDto>>>> GetAll() => ToActionResult(await roleService.GetAllRoleAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultRoleDto>>> GetById(Guid id) => ToActionResult(await roleService.GetByIdAsync(id));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateRoleDto updateRoleDto) => ToActionResult(await roleService.UpdateRoleAsync(updateRoleDto));

        [HttpGet("{id:guid}/permissions")]
        public async Task<ActionResult<BaseResult<RolePermissionsDto>>> GetPermissions(Guid id) => ToActionResult(await rolePermissionService.GetAsync(id));

        [HttpPut("permissions")]
        public async Task<ActionResult<BaseResult<object>>> UpdatePermissions(UpdateRolePermissionsDto dto) => ToActionResult(await rolePermissionService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await roleService.DeleteRoleAsync(id));
    }
}
