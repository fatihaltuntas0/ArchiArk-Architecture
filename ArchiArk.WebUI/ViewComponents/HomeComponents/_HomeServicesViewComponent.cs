using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeServicesViewComponent(IServicesServices servicesServices) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await SafeViewAsync(async () =>
            {
                var response = await servicesServices.GetActiveAsync();
                return response.Data ?? new List<ResultServiceDto>();
            }, new List<ResultServiceDto>());
        }
    }
}
