using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
