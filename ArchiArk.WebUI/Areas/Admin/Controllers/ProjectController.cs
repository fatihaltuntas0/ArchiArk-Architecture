using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.Services.CategoryServices;
using ArchiArk.WebUI.Services.ProjectCategoryServices;
using ArchiArk.WebUI.Services.ProjectServices;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController(IProjectService projectService, IProjectCategoryServices projectCategoryServices, IServicesServices serviceServices) : Controller
    {

        private async Task LoadLookupsAsync()
        {
            var result = await projectCategoryServices.GetAllAsync();
            var projectCategories = result.Data;
            ViewBag.categories = (from category in projectCategories
                                  select new SelectListItem
                                  {
                                      Text = category.Name,
                                      Value = category.Id.ToString()
                                  }).ToList();

            var services = await serviceServices.GetAllAsync();
            ViewBag.services = services.Data
                .Select(s => new SelectListItem { Text = s.Title, Value = s.Id.ToString() })
                .ToList();
        }
        
        public async Task<IActionResult> Index()
        {
            var response = await projectService.GetAllAsync();
            return View(response.Data);
        }

        public async Task<IActionResult> CreateProject()
        {
            await LoadLookupsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectDto createProjectDto)
        {
            await LoadLookupsAsync();
            await projectService.CreateAsync(createProjectDto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditProject(Guid id)
        {
            var response = await projectService.GetByIdAsync(id);

            if (response.IsFailure)
            {
                return RedirectToAction(nameof(Index));
            }

            await LoadLookupsAsync();
            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> EditProject(UpdateProjectDto updateProjectDto)
        {
            await LoadLookupsAsync();
            await projectService.UpdateAsync(updateProjectDto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            var response = await projectService.DeleteAsync(id);
            TempData[response.IsFailure ? "Error" : "Success"] = response.IsFailure
                ? string.Join(" ", response.Errors.Select(e => e.ErrorMessage))
                : "Proje silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
