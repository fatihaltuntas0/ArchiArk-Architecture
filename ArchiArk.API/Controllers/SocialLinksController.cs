using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.SocialLinkDTOs;
using ArchiArk.Business.Services.SocialLinkServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class SocialLinksController(ISocialLinkService socialLinkService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultSocialLinkDto>>>> GetAll() => ToActionResult(await socialLinkService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultSocialLinkDto>>> GetById(Guid id) => ToActionResult(await socialLinkService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateSocialLinkDto dto) => ToActionResult(await socialLinkService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateSocialLinkDto dto) => ToActionResult(await socialLinkService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await socialLinkService.DeleteAsync(id));
    }
}
