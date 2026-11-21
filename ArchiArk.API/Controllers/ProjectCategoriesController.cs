using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ProjectCategoryDTOs;
using ArchiArk.Business.Services.ProjectCategoryServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class ProjectCategoriesController(IProjectCategoryService projectCategoryService) : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultProjectCategoryDto>>>> GetAll() => ToActionResult(await projectCategoryService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultProjectCategoryDto>>> GetById(Guid id) => ToActionResult(await projectCategoryService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateProjectCategoryDto dto) => ToActionResult(await projectCategoryService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateProjectCategoryDto dto) => ToActionResult(await projectCategoryService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await projectCategoryService.DeleteAsync(id));
    }
}
