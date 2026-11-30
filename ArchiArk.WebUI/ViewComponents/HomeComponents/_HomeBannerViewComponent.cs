using ArchiArk.WebUI.DTOs.BannerDTOs;
using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Services.BannerServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeBannerViewComponent(IBannerService bannerService) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await SafeViewAsync(async () =>
            {
                var response = await bannerService.GetActiveAsync(BannerPage.Home);
                return response.Data ?? new List<ResultBannerDto>();
            }, new List<ResultBannerDto>());
        }
    }
}
