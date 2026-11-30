using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Services.BannerServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.PageComponents
{
    public class _PageHeroViewComponent(IBannerService bannerService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(BannerPage page, string fallbackTitle, string fallbackImage)
        {
            var response = await bannerService.GetActiveAsync(page);
            var banner = response.Data?.FirstOrDefault();

            // First active banner of the page wins; otherwise the caller's fallbacks are used.
            var model = new PageHeroViewModel
            {
                Title = string.IsNullOrWhiteSpace(banner?.Title) ? fallbackTitle : banner.Title,
                Description = banner?.Description ?? string.Empty,
                ImageUrl = string.IsNullOrWhiteSpace(banner?.ImageUrl) ? fallbackImage : banner.ImageUrl
            };
            return View(model);
        }
    }
}
