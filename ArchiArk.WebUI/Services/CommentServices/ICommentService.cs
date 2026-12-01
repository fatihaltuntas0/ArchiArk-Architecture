using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.CommentServices
{
    public interface ICommentService : ICrudService<ResultCommentDto, CreateCommentDto, UpdateCommentDto>
    {
        Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsAsync(Guid newsId);
        // Admin reply; throws ApiValidationException when the API refuses
        Task ReplyAsync(ReplyCommentDto dto);
        // Never throws: the sidebar badge must not break an admin page (0 on any failure)
        Task<int> GetUnreadCountAsync();
        Task<BaseResult<object>> MarkAllReadAsync();
    }
}
