using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.CommentServices
{
    public interface ICommentService : ICrudService<ResultCommentDto, CreateCommentDto, UpdateCommentDto>
    {
        Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsAsync(Guid newsId);
    }
}
