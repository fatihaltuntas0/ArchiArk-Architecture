using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.Common;
using ArchiArk.Business.DTOs.ProjectDTOs;
using ArchiArk.Business.Services.ProjectServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class ProjectsController(IProjectService projectService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultProjectDto>>>> GetAll() => ToActionResult(await projectService.GetAllAsync());

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultProjectDto>>> GetById(Guid id) => ToActionResult(await projectService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateProjectDto dto) => ToActionResult(await projectService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateProjectDto dto) => ToActionResult(await projectService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await projectService.DeleteAsync(id));

        [AllowAnonymous]
        [HttpGet("filter")]
        public async Task<ActionResult<BaseResult<List<ResultProjectDto>>>> GetFiltered([FromQuery] ProjectFilterDto filter) => ToActionResult(await projectService.GetFilteredAsync(filter));

        [AllowAnonymous]
        [HttpGet("filter/paged")]
        public async Task<ActionResult<BaseResult<PagedResultDto<ResultProjectDto>>>> GetFilteredPaged([FromQuery] ProjectFilterDto filter) => ToActionResult(await projectService.GetFilteredPagedAsync(filter));
    }
}
