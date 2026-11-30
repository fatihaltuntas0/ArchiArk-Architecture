using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    public class AboutController : Controller
    {
        [Route("hakkimizda")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
