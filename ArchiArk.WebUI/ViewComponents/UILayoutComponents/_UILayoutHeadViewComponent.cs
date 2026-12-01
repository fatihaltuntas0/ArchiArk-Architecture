using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Services.SiteInfoServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutHeadViewComponent(ISiteInfoProvider siteInfoProvider) : ViewComponent
    {
        private const string DefaultDescription = "Archiark: mimari tasarım, iç mekân ve uygulama projeleri, hizmetlerimiz ve haberler.";
        private const string DefaultImage = "/archiark-main/images/img_3.jpg";

        // A page sets ViewData["Title"], ViewData["Description"] and ViewData["OgImage"]; everything else falls back to site data
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var request = HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";

            var description = (ViewData["Description"] as string).ToMetaDescription();
            if (string.IsNullOrEmpty(description))
            {
                // Site-wide default: the footer text the admin manages (ContactInfo.FooterAbout)
                var site = await siteInfoProvider.GetAsync();
                description = site.Contact?.FooterAbout.ToMetaDescription();
            }
            if (string.IsNullOrEmpty(description)) description = DefaultDescription;

            var image = (ViewData["OgImage"] as string).ToAbsoluteUrl(baseUrl);
            if (string.IsNullOrEmpty(image)) image = DefaultImage.ToAbsoluteUrl(baseUrl);

            return View(new SeoHeadViewModel
            {
                Title = ViewData["Title"] as string,
                Description = description,
                // The path without the query string: filter/paging variants point to the main page. Error pages are re-executed
                // under /Admin/Error/{code}, so they get no canonical address at all.
                CanonicalUrl = request.Path.StartsWithSegments("/Admin/Error", StringComparison.OrdinalIgnoreCase) ? null : baseUrl + request.Path.Value,
                ImageUrl = image
            });
        }
    }
}
