using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Services.ProjectServices;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    [ServiceFilter(typeof(ArchiArk.WebUI.Filters.PublicApiFailureFilter))] // API outage -> public 503 page
    public class ServicesController(IServicesServices servicesServices, IProjectService projectService) : Controller
    {
        [Route("hizmetler")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("hizmet/{id:guid}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var response = await servicesServices.GetActiveByIdAsync(id);
            if (response.Data is null) return NotFound();

            // Projects that used this service
            var projects = await projectService.GetFilteredAsync(new ProjectFilterDto { ServiceId = id, Take = 6 });

            return View(new ServiceDetailViewModel
            {
                Service = response.Data,
                Projects = projects.Data ?? new List<ResultProjectDto>()
            });
        }
    }
}
