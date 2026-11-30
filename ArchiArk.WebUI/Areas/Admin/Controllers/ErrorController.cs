using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous] // error pages are re-executed for 401/403 too, so they must not require a login
    public class ErrorController : Controller
    {
        // /Admin/Error/{code}: UseStatusCodePagesWithReExecute and UseExceptionHandler redirect here
        [Route("Admin/Error/{code:int?}")]
        public IActionResult Index(int? code)
        {
            // Public pages get the public layout; only /Admin paths keep the admin shell
            var original = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath
                ?? HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path;
            var isAdminPath = original is null || original.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase);

            var (title, message) = code switch
            {
                404 => ("Sayfa bulunamadı", "Aradığınız sayfa mevcut değil ya da taşınmış olabilir."),
                403 => ("Erişim reddedildi", "Bu sayfayı görüntülemek için yönetici yetkisi gerekir."),
                400 =>("Geçersiz istek", "İstek doğrulanamadı. Sayfayı yenileyip tekrar deneyin."),
                _ => ("Bir şeyler ters gitti", "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.")
            };

            ViewBag.Code = code ?? 500;
            ViewBag.Title = title;
            ViewBag.Message = message;
            return isAdminPath ? View() : View("~/Views/Shared/PublicError.cshtml");
        }
    }
}
