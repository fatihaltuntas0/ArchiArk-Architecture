using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.Common;
using ArchiArk.Business.DTOs.ProjectDTOs;

namespace ArchiArk.Business.Services.ProjectServices
{
    public interface IProjectService
    {
        Task<BaseResult<List<ResultProjectDto>>> GetAllAsync();
        Task<BaseResult<ResultProjectDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateProjectDto createProjectDto);
        Task<BaseResult<object>> UpdateAsync(UpdateProjectDto updateProjectDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
        Task<BaseResult<List<ResultProjectDto>>> GetFilteredAsync(ProjectFilterDto filter);
        Task<BaseResult<PagedResultDto<ResultProjectDto>>> GetFilteredPagedAsync(ProjectFilterDto filter);
    }
}
