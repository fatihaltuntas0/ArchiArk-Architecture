using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CategoryDTOs;
using ArchiArk.Business.Services.CategoryServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class CategoriesController(ICategoryService categoryService) : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultCategoryDto>>>> GetAll() => ToActionResult(await categoryService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultCategoryDto>>> GetById(Guid id) => ToActionResult(await categoryService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateCategoryDto dto) => ToActionResult(await categoryService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateCategoryDto dto) => ToActionResult(await categoryService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await categoryService.DeleteAsync(id));
    }
}
