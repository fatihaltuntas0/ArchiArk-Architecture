using System.Text;
using System.Xml.Linq;
using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.Services.NewsServices;
using ArchiArk.WebUI.Services.ProjectServices;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    // /sitemap.xml: the public pages plus every dynamic detail page, so search engines find content the admin adds
    [AllowAnonymous]
    [ServiceFilter(typeof(ArchiArk.WebUI.Filters.PublicApiFailureFilter))]
    public class SeoController(IServicesServices servicesServices, IProjectService projectService, INewsService newsService) : Controller
    {
        private static readonly XNamespace Ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        // The API caps lists at 50 items; this is a portfolio-sized site
        private const int MaxPerType = 50;

        [HttpGet("sitemap.xml")]
        public async Task<IActionResult> Sitemap()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var urlset = new XElement(Ns + "urlset");

            void Add(string path, DateTime? lastModified = null)
            {
                var url = new XElement(Ns + "url", new XElement(Ns + "loc", baseUrl + path));
                if (lastModified.HasValue) url.Add(new XElement(Ns + "lastmod", lastModified.Value.ToString("yyyy-MM-dd")));
                urlset.Add(url);
            }

            foreach (var path in new[] { "/", "/hakkimizda", "/hizmetler", "/projeler", "/haberler", "/iletisim" })
                Add(path);

            var services = await servicesServices.GetActiveAsync();
            foreach (var service in services.Data ?? [])
                Add("/hizmet/" + service.Id);

            var projects = await projectService.GetFilteredAsync(new ProjectFilterDto { Take = MaxPerType });
            foreach (var project in projects.Data ?? [])
                Add("/proje/" + project.Id, project.UpdatedAt ?? project.CreatedAt);

            var news = await newsService.GetPublishedAsync(new NewsFilterDto { Take = MaxPerType });
            foreach (var item in news.Data ?? [])
                Add("/haber/" + item.Id, item.PublishDate);

            var xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine + urlset;
            return Content(xml, "application/xml", Encoding.UTF8);
        }
    }
}
