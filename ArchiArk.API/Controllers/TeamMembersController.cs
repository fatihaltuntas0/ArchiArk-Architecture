using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TeamMemberDTOs;
using ArchiArk.Business.Services.TeamMemberServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class TeamMembersController(ITeamMemberService teamMemberService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultTeamMemberDto>>>> GetAll() => ToActionResult(await teamMemberService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultTeamMemberDto>>> GetById(Guid id) => ToActionResult(await teamMemberService.GetByIdAsync(id));

        [AllowAnonymous]
        [HttpGet("active")]
        public async Task<ActionResult<BaseResult<List<ResultTeamMemberDto>>>> GetActive() => ToActionResult(await teamMemberService.GetActiveAsync());

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateTeamMemberDto dto) => ToActionResult(await teamMemberService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateTeamMemberDto dto) => ToActionResult(await teamMemberService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await teamMemberService.DeleteAsync(id));
    }
}
