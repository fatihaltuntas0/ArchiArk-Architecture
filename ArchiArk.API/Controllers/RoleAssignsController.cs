using ArchiArk.API.Security;
using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleAssignDTOs;
using ArchiArk.Business.Services.RoleAssignServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleAssignsController(IRoleAssignService roleAssignService) : BaseApiController
    {
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<List<AssignRoleDto>>>> GetUserForRoleAssign(Guid id) => ToActionResult(await roleAssignService.GetForRoleAssignAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> AssignRole(List<AssignRoleDto> assignRoleDtos) => ToActionResult(await roleAssignService.AssignRoleAsync(assignRoleDtos));
    }
}
