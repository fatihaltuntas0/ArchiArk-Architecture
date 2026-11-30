using ArchiArk.WebUI.DTOs.AboutUsDTOs;
using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Services.AboutUsServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;

namespace ArchiArk.WebUI.ViewComponents.PageComponents
{
    public class _AboutBlockViewComponent(IAboutUsService aboutService) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(AboutSection section)
        {
            return await SafeViewAsync(async () =>
            {
                var response = await aboutService.GetAllAsync();
                return response.Data?.FirstOrDefault(x => x.Section == section);
            }, (ResultAboutUsDto)null);
        }
    }
}
