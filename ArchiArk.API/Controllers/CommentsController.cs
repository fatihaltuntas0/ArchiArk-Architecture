using ArchiArk.API.Security;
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

        // View permission (GET): the sidebar badge
        [HttpGet("unread-count")]
        public async Task<ActionResult<BaseResult<int>>> GetUnreadCount() => ToActionResult(await commentService.GetUnreadCountAsync());

        // Edit permission (PUT)
        [HttpPut("mark-all-read")]
        public async Task<ActionResult<BaseResult<object>>> MarkAllRead() => ToActionResult(await commentService.MarkAllReadAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultCommentDto>>> GetById(Guid id) => ToActionResult(await commentService.GetByIdAsync(id));

        [AllowAnonymous]
        [HttpGet("by-news/{newsId:guid}")]
        public async Task<ActionResult<BaseResult<List<ResultPublicCommentDto>>>> GetByNewsId(Guid newsId) => ToActionResult(await commentService.GetByNewsIdAsync(newsId));

        // Any logged-in visitor may comment; the author comes from the token
        [AuthenticatedOnly]
        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateCommentDto dto)
        {
            if (!User.TryGetIdentity(out var userId, out var name, out var email))
                return ToActionResult(BaseResult<object>.Fail("Oturum bilgileri okunamadı.", ErrorType.Unauthorized));

            return ToActionResult(await commentService.CreateAsync(dto, userId, name, email));
        }

        // Admin reply: needs the Comments.Create permission (POST). Comments themselves cannot be edited, only deleted.
        [HttpPost("reply")]
        public async Task<ActionResult<BaseResult<object>>> Reply(CreateAdminReplyDto dto)
        {
            if (!User.TryGetIdentity(out var userId, out var name, out var email))
                return ToActionResult(BaseResult<object>.Fail("Oturum bilgileri okunamadı.", ErrorType.Unauthorized));

            return ToActionResult(await commentService.ReplyAsync(dto, userId, name, email));
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await commentService.DeleteAsync(id));
    }
}
