using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Services.AboutUsServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.PageComponents
{
    public class _AboutBlockViewComponent(IAboutUsService aboutService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(AboutSection section)
        {
            var response = await aboutService.GetAllAsync();
            var record = response.Data?.FirstOrDefault(x => x.Section == section);
            return View(record);
        }
    }
}
