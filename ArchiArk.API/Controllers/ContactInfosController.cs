using ArchiArk.API.Security;
using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ContactInfoDTOs;
using ArchiArk.Business.Services.ContactInfoServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class ContactInfosController(IContactInfoService contactInfoService) : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultContactInfoDto>>>> GetAll() => ToActionResult(await contactInfoService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultContactInfoDto>>> GetById(Guid id) => ToActionResult(await contactInfoService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateContactInfoDto dto) => ToActionResult(await contactInfoService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateContactInfoDto dto) => ToActionResult(await contactInfoService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await contactInfoService.DeleteAsync(id));
    }
}
