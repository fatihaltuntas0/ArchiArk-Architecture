using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.NewsServices
{
    public interface INewsService : ICrudService<ResultNewsDto, CreateNewsDto, UpdateNewsDto>
    {
        Task<BaseResult<List<ResultNewsDto>>> GetPublishedAsync(NewsFilterDto filter);
        Task<BaseResult<PagedResultDto<ResultNewsDto>>> GetPublishedPagedAsync(NewsFilterDto filter);
        Task<BaseResult<ResultNewsDto>> GetPublishedDetailAsync(Guid id);
    }
}
