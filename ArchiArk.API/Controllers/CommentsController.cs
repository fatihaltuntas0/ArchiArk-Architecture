using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CommentDTOs;
using ArchiArk.Business.Services.CommentServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class CommentsController(ICommentService commentService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultCommentDto>>>> GetAll() => ToActionResult(await commentService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultCommentDto>>> GetById(Guid id) => ToActionResult(await commentService.GetByIdAsync(id));

        [AllowAnonymous]
        [HttpGet("by-news/{newsId:guid}")]
        public async Task<ActionResult<BaseResult<List<ResultPublicCommentDto>>>> GetByNewsId(Guid newsId) => ToActionResult(await commentService.GetByNewsIdAsync(newsId));

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateCommentDto dto) => ToActionResult(await commentService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateCommentDto dto) => ToActionResult(await commentService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await commentService.DeleteAsync(id));
    }
}
