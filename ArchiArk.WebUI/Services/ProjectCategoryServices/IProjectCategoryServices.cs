using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ProjectCategoryDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.ProjectCategoryServices
{
    public interface IProjectCategoryServices : ICrudService<ResultProjectCategoryDto, CreateProjectCategoryDto, UpdateProjectCategoryDto>
    {
    }
}
