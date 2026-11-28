using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ProjectCategoryDTOs;

namespace ArchiArk.WebUI.Services.ProjectCategoryServices
{
    public interface IProjectCategoryServices
    {
        Task<BaseResult<List<ResultProjectCategoryDto>>> GetAllAsync();
    }
}
