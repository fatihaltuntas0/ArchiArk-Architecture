using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.PageComponents
{
    public class _ServiceCardsViewComponent(IServicesServices servicesServices) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(int? take = null)
        {
            var response = await servicesServices.GetActiveAsync();
            var list = response.Data ?? new List<ResultServiceDto>();
            if (take.HasValue) list = list.Take(take.Value).ToList();
            return View(list);
        }
    }
}
