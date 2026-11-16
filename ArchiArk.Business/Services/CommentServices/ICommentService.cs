using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CommentDTOs;

namespace ArchiArk.Business.Services.CommentServices
{
    public interface ICommentService
    {
        Task<BaseResult<List<ResultCommentDto>>> GetAllAsync();
        Task<BaseResult<ResultCommentDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateCommentDto createCommentDto);
        Task<BaseResult<object>> UpdateAsync(UpdateCommentDto updateCommentDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
        Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsIdAsync(Guid newsId);
    }
}
