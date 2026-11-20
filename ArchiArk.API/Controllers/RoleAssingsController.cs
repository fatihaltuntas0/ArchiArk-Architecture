using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleAssignDTOs;
using ArchiArk.Business.Services.RoleAssingServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleAssingsController(IRoleAssingService roleAssingService) : BaseApiController
    {
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<List<AssingRoleDto>>>> GetUserForRoleassing(Guid id) => ToActionResult(await roleAssingService.GetForRoleAssingAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> AssingRole(List<AssingRoleDto> assingRoleDtos) => ToActionResult(await roleAssingService.AssignRoleAsync(assingRoleDtos));
    }
}
