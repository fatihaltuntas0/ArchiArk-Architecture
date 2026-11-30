using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeServicesViewComponent(IServicesServices servicesServices) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await servicesServices.GetActiveAsync();
            return View(response.Data ?? new List<ResultServiceDto>());
        }
    }
}
