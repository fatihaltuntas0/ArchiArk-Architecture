using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.ProjectCategoryDTOs;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectCategoryController(IProjectCategoryServices service) : CrudController<ResultProjectCategoryDto, CreateProjectCategoryDto, UpdateProjectCategoryDto>(service)
    {
    }
}
