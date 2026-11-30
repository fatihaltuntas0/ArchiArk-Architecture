using ArchiArk.WebUI.DTOs.BannerDTOs;
using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Services.BannerServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeBannerViewComponent(IBannerService bannerService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await bannerService.GetActiveAsync(BannerPage.Home);
            return View(response.Data ?? new List<ResultBannerDto>());
        }
    }
}
