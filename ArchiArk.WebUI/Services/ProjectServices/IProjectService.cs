using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.ProjectDTOs;

namespace ArchiArk.WebUI.Services.ProjectServices
{
    public interface IProjectService
    {
        Task<BaseResult<List<ResultProjectDto>>> GetAllAsync();
        Task<BaseResult<UpdateProjectDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateProjectDto createProjectDto);
        Task<BaseResult<object>> UpdateAsync(UpdateProjectDto updateProjectDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
        Task<BaseResult<List<ResultProjectDto>>> GetFilteredAsync(ProjectFilterDto filter);
        Task<BaseResult<PagedResultDto<ResultProjectDto>>> GetFilteredPagedAsync(ProjectFilterDto filter);
        Task<BaseResult<ResultProjectDto>> GetDetailAsync(Guid id);

    }
}
