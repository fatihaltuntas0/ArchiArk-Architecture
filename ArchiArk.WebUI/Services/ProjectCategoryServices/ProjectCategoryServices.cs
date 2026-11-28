using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ProjectCategoryDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.ProjectCategoryServices
{
    public class ProjectCategoryServices(HttpClient client, IFileService fileService)
        : CrudService<ResultProjectCategoryDto, CreateProjectCategoryDto, UpdateProjectCategoryDto>(client, fileService, "projectcategories"), IProjectCategoryServices
    {
    }
}
