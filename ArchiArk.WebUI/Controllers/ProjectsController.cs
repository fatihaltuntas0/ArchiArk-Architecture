using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using ArchiArk.WebUI.Services.ProjectServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    public class ProjectsController(IProjectService projectService, IProjectCategoryServices categoryService) : Controller
    {
        [Route("projeler")]
        public async Task<IActionResult> Index([FromQuery(Name = "kategori")] Guid? categoryId)
        {
            // 50 is the API maximum for Take; no paging yet
            var response = await projectService.GetFilteredAsync(new ProjectFilterDto { ProjectCategoryId = categoryId, Take = 50 });

            if (categoryId.HasValue)
            {
                var categories = await categoryService.GetAllAsync();
                var name = categories.Data?.FirstOrDefault(c => c.Id == categoryId.Value)?.Name;
                if (!string.IsNullOrWhiteSpace(name)) ViewData["Title"] = name;
            }

            return View(response.Data ?? new List<ResultProjectDto>());
        }

        [Route("proje/{id:guid}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var response = await projectService.GetDetailAsync(id);
            if (response.Data is null) return NotFound();

            var project = response.Data;
            var related = await projectService.GetFilteredAsync(new ProjectFilterDto
            {
                ProjectCategoryId = project.ProjectCategoryId,
                ExcludeId = id,
                Take = 3
            });

            return View(new ProjectDetailViewModel { Project = project, Related = related.Data ?? new List<ResultProjectDto>() });
        }
    }
}
