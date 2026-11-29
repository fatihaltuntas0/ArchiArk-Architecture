using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleDTOs;
using ArchiArk.Business.Services.RoleServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController(IRoleService roleService) : BaseApiController
    {

        [HttpPost("register")]
        public async Task<ActionResult<BaseResult<object>>> CreateRole(CreateRoleDto createRoleDto) => ToActionResult(await roleService.CreateRole(createRoleDto));

        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultRoleDto>>>> GetAll() => ToActionResult(await roleService.GetAllRoleAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultRoleDto>>> GetById(Guid id) => ToActionResult(await roleService.GetByIdAsync(id));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateRoleDto updateRoleDto) => ToActionResult(await roleService.UpdateRoleAsync(updateRoleDto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await roleService.DeleteRoleAsync(id));
    }
}
