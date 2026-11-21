using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TagDTOs;
using ArchiArk.Business.Services.TagServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class TagsController(ITagService tagService) : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultTagDto>>>> GetAll() => ToActionResult(await tagService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultTagDto>>> GetById(Guid id) => ToActionResult(await tagService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateTagDto dto) => ToActionResult(await tagService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateTagDto dto) => ToActionResult(await tagService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await tagService.DeleteAsync(id));
    }
}
