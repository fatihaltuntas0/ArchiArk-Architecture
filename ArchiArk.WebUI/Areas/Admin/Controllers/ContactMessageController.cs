using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.ContactMessageDTOs;
using ArchiArk.WebUI.Services.ContactMessageServices;
using ArchiArk.WebUI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactMessageController(IContactMessageService service) : CrudController<ResultContactMessageDto, CreateContactMessageDto, UpdateContactMessageDto>(service)
    {
        protected override bool AllowCreate => false;
        protected override bool AllowEdit => false;

        public async Task<IActionResult> Details(Guid id)
        {
            var response = await service.GetByIdAsync(id);
            if (response.IsFailure)
            {
                TempData["Error"] = ErrorMessages(response.Errors);
                return RedirectToAction(nameof(Index));
            }

            // Opening a message marks it read (the sidebar counter drops); failures are ignored
            await service.MarkReadAsync(id);

            return View(response.Data);
        }
    }
}
