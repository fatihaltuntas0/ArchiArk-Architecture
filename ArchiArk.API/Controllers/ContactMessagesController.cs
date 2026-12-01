using ArchiArk.API.Security;
using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ContactMessageDTOs;
using ArchiArk.Business.Services.ContactMessageServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class ContactMessagesController(IContactMessageService contactMessageService) : BaseApiController
    {
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateContactMessageDto dto) => ToActionResult(await contactMessageService.CreateAsync(dto));

        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultContactMessageDto>>>> GetAll() => ToActionResult(await contactMessageService.GetAllAsync());

        [HttpGet("unread-count")]
        public async Task<ActionResult<BaseResult<int>>> GetUnreadCount() => ToActionResult(await contactMessageService.GetUnreadCountAsync());

        [HttpPut("{id:guid}/read")]
        public async Task<ActionResult<BaseResult<object>>> MarkRead(Guid id) => ToActionResult(await contactMessageService.MarkReadAsync(id));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultContactMessageDto>>> GetById(Guid id) => ToActionResult(await contactMessageService.GetByIdAsync(id));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateContactMessageDto dto) => ToActionResult(await contactMessageService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await contactMessageService.DeleteAsync(id));
    }
}
