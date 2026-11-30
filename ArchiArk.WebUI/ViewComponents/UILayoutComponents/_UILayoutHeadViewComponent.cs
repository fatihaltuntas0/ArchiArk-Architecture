using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutHeadViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
