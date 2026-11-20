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
    }
}
