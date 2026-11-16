using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ProjectCategoryDTOs;

namespace ArchiArk.Business.Services.ProjectCategoryServices
{
    public interface IProjectCategoryService
    {
        Task<BaseResult<List<ResultProjectCategoryDto>>> GetAllAsync();
        Task<BaseResult<ResultProjectCategoryDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateProjectCategoryDto createProjectCategoryDto);
        Task<BaseResult<object>> UpdateAsync(UpdateProjectCategoryDto updateProjectCategoryDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
