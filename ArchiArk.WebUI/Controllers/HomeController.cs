using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
