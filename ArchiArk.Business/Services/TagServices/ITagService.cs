using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TagDTOs;

namespace ArchiArk.Business.Services.TagServices
{
    public interface ITagService
    {
        Task<BaseResult<List<ResultTagDto>>> GetAllAsync();
        Task<BaseResult<ResultTagDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateTagDto createTagDto);
        Task<BaseResult<object>> UpdateAsync(UpdateTagDto updateTagDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
