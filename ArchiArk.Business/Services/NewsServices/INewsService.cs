using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.Common;
using ArchiArk.Business.DTOs.NewsDTOs;

namespace ArchiArk.Business.Services.NewsServices
{
    public interface INewsService
    {
        Task<BaseResult<List<ResultNewsDto>>> GetAllAsync();
        Task<BaseResult<ResultNewsDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateNewsDto createNewsDto);
        Task<BaseResult<object>> UpdateAsync(UpdateNewsDto updateNewsDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
        Task<BaseResult<List<ResultNewsDto>>> GetPublishedAsync(NewsFilterDto filter);
        Task<BaseResult<PagedResultDto<ResultNewsDto>>> GetPublishedPagedAsync(NewsFilterDto filter);
        Task<BaseResult<ResultNewsDto>> GetPublishedByIdAsync(Guid id);
    }
}
