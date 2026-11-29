using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.ContactInfoDTOs;
using ArchiArk.WebUI.Services.ContactInfoServices;
using ArchiArk.WebUI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactInfoController(IContactInfoService service) : CrudController<ResultContactInfoDto, CreateContactInfoDto, UpdateContactInfoDto>(service)
    {

        // Edit sayfasında sosyal medya bağlantıları ayrı bir kart olarak listelenir
        protected override async Task LoadEditExtrasAsync(Guid id)
        {
            var detail = await service.GetDetailAsync(id);
            ViewBag.SocialLinks = detail.Data?.SocialLinks ?? [];
        }
    }
}
