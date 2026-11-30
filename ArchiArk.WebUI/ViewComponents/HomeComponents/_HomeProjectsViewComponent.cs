using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.Services.ProjectServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeProjectsViewComponent(IProjectService projectService) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // The template shows 6 projects (newest first)
            return await SafeViewAsync(async () =>
            {
                var response = await projectService.GetFilteredAsync(new ProjectFilterDto { Take = 6 });
                return response.Data ?? new List<ResultProjectDto>();
            }, new List<ResultProjectDto>());
        }
    }
}
