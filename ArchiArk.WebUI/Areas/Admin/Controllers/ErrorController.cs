using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ErrorController : Controller
    {
        // /Admin/Error/{code}: UseStatusCodePagesWithReExecute and UseExceptionHandler redirect here
        [Route("Admin/Error/{code:int?}")]
        public IActionResult Index(int? code)
        {
            var (title, message) = code switch
            {
                404 => ("Sayfa bulunamadı", "Aradığınız sayfa mevcut değil ya da taşınmış olabilir."),
                400 => ("Geçersiz istek", "İstek doğrulanamadı. Sayfayı yenileyip tekrar deneyin."),
                _ => ("Bir şeyler ters gitti", "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.")
            };

            ViewBag.Code = code ?? 500;
            ViewBag.Title = title;
            ViewBag.Message = message;
            return View();
        }
    }
}
