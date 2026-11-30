using ArchiArk.WebUI.DTOs.ContactMessageDTOs;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Services.ContactMessageServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    [ServiceFilter(typeof(ArchiArk.WebUI.Filters.PublicApiFailureFilter))] // API outage -> public 503 page
    public class ContactController(IContactMessageService contactMessageService) : Controller
    {
        [HttpGet("iletisim")]
        public IActionResult Index() => View(new CreateContactMessageDto());

        [HttpPost("iletisim")]
        public async Task<IActionResult> Index(CreateContactMessageDto dto)
        {
            dto ??= new CreateContactMessageDto();

            try
            {
                await contactMessageService.CreateAsync(dto);
                TempData["ContactSuccess"] = "Mesajınız iletildi. En kısa sürede dönüş yapacağız.";
                return RedirectToAction(nameof(Index)); // PRG: a refresh must not resend the message
            }
            catch (ApiValidationException ex)
            {
                // Show API validation messages next to the fields (the global filter is admin-oriented)
                ModelState.Clear();
                foreach (var error in ex.Errors ?? [])
                    ModelState.AddModelError(error.PropertyName ?? string.Empty, error.ErrorMessage);
            }

            return View(dto);
        }
    }
}
