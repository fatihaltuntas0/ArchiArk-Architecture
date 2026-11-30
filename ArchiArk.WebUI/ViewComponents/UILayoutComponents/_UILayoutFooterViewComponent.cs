using ArchiArk.WebUI.Services.SiteInfoServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutFooterViewComponent(ISiteInfoProvider siteInfoProvider) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await siteInfoProvider.GetAsync());
        }
    }
}
