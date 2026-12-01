using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CommentDTOs;

namespace ArchiArk.Business.Services.CommentServices
{
    public interface ICommentService
    {
        Task<BaseResult<List<ResultCommentDto>>> GetAllAsync();
        Task<BaseResult<ResultCommentDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateCommentDto createCommentDto, Guid userId, string name, string email);
        Task<BaseResult<object>> ReplyAsync(CreateAdminReplyDto createAdminReplyDto, Guid userId, string name, string email);
        Task<BaseResult<object>> DeleteAsync(Guid id);
        Task<BaseResult<int>> GetUnreadCountAsync();
        Task<BaseResult<object>> MarkAllReadAsync();
        Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsIdAsync(Guid newsId);
    }
}
