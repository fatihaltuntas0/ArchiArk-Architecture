using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    [ServiceFilter(typeof(ArchiArk.WebUI.Filters.PublicApiFailureFilter))] // API outage -> public 503 page
    public class ServicesController : Controller
    {
        [Route("hizmetler")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
