using ArchiArk.WebUI.DTOs.Base;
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
        public async Task<IActionResult> Index([FromQuery(Name = "kategori")] Guid? categoryId, [FromQuery(Name = "sayfa")] int page = 1)
        {
            page = Math.Max(page, 1);
            var response = await projectService.GetFilteredPagedAsync(new ProjectFilterDto { ProjectCategoryId = categoryId, Page = page });
            var paged = response.Data ?? new PagedResultDto<ResultProjectDto>();

            // Page beyond the last one: go to the last page, keeping the filter
            if (paged.TotalPages > 0 && page > paged.TotalPages)
            {
                var url = "/projeler";
                var parts = new List<string>();
                if (categoryId.HasValue) parts.Add("kategori=" + categoryId.Value);
                if (paged.TotalPages > 1) parts.Add("sayfa=" + paged.TotalPages);
                if (parts.Count > 0) url += "?" + string.Join("&", parts);
                return Redirect(url);
            }

            if (categoryId.HasValue)
            {
                var categories = await categoryService.GetAllAsync();
                var name = categories.Data?.FirstOrDefault(c => c.Id == categoryId.Value)?.Name;
                if (!string.IsNullOrWhiteSpace(name)) ViewData["Title"] = name;
            }

            return View(new ProjectListViewModel { Projects = paged, CategoryId = categoryId });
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
