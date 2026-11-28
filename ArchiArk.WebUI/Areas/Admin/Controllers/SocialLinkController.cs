using ArchiArk.WebUI.DTOs.SocialLinkDTOs;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Services.SocialLinkServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    // Social links have no page of their own; they are managed from the team member / contact info Edit page.
    // On failure the form is not re-rendered; the message is shown on the Edit page through TempData.
    [Area("Admin")]
    public class SocialLinkController(ISocialLinkService socialLinkService) : Controller
    {
        [HttpPost]
        public async Task<IActionResult> Create(CreateSocialLinkDto dto, Guid ownerId, string returnController)
        {
            try
            {
                await socialLinkService.CreateAsync(dto);
                TempData["Success"] = "Bağlantı eklendi.";
            }
            catch (ApiValidationException ex)
            {
                TempData["Error"] = string.Join(" ", ex.Errors.Select(e => e.ErrorMessage));
            }

            return BackToOwner(returnController, ownerId);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id, Guid ownerId, string returnController)
        {
            var response = await socialLinkService.DeleteAsync(id);

            if (response.IsFailure)
                TempData["Error"] = string.Join(" ", response.Errors.Select(e => e.ErrorMessage));
            else
                TempData["Success"] = "Bağlantı silindi.";

            return BackToOwner(returnController, ownerId);
        }

        // returnController comes from the client, so only known values are redirected to (protects against open redirects / wrong controllers)
        private IActionResult BackToOwner(string returnController, Guid ownerId)
        {
            return returnController is "TeamMember" or "ContactInfo"
                ? RedirectToAction("Edit", returnController, new { area = "Admin", id = ownerId })
                : RedirectToAction("Index", "TeamMember", new { area = "Admin" });
        }
    }
}
