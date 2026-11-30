using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.Common;
using ArchiArk.Business.DTOs.NewsDTOs;
using ArchiArk.Business.Services.NewsServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class NewsController(INewsService newsService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultNewsDto>>>> GetAll() => ToActionResult(await newsService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultNewsDto>>> GetById(Guid id) => ToActionResult(await newsService.GetByIdAsync(id));

        [AllowAnonymous]
        [HttpGet("published")]
        public async Task<ActionResult<BaseResult<List<ResultNewsDto>>>> GetPublished([FromQuery] NewsFilterDto filter) => ToActionResult(await newsService.GetPublishedAsync(filter));

        [AllowAnonymous]
        [HttpGet("published/paged")]
        public async Task<ActionResult<BaseResult<PagedResultDto<ResultNewsDto>>>> GetPublishedPaged([FromQuery] NewsFilterDto filter) => ToActionResult(await newsService.GetPublishedPagedAsync(filter));

        [AllowAnonymous]
        [HttpGet("published/{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultNewsDto>>> GetPublishedById(Guid id) => ToActionResult(await newsService.GetPublishedByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateNewsDto dto) => ToActionResult(await newsService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateNewsDto dto) => ToActionResult(await newsService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await newsService.DeleteAsync(id));
    }
}
