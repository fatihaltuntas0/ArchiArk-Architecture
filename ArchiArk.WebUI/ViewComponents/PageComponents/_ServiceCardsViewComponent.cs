using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;

namespace ArchiArk.WebUI.ViewComponents.PageComponents
{
    public class _ServiceCardsViewComponent(IServicesServices servicesServices) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(int? take = null)
        {
            return await SafeViewAsync(async () =>
            {
                var response = await servicesServices.GetActiveAsync();
                var list = response.Data ?? new List<ResultServiceDto>();
                if (take.HasValue) list = list.Take(take.Value).ToList();
                return list;
            }, new List<ResultServiceDto>());
        }
    }
}
