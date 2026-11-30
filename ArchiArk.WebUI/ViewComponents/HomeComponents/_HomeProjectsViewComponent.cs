using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.Services.ProjectServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeProjectsViewComponent(IProjectService projectService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // The template shows 6 projects (newest first)
            var response = await projectService.GetFilteredAsync(new ProjectFilterDto { Take = 6 });
            return View(response.Data ?? new List<ResultProjectDto>());
        }
    }
}
