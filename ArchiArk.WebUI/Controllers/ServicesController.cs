using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    public class ServicesController : Controller
    {
        [Route("hizmetler")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
