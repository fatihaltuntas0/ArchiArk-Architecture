using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.BannerDTOs;
using ArchiArk.Business.Services.BannerServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class BannersController(IBannerService bannerService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultBannerDto>>>> GetAll() => ToActionResult(await bannerService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultBannerDto>>> GetById(Guid id) => ToActionResult(await bannerService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateBannerDto dto) => ToActionResult(await bannerService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateBannerDto dto) => ToActionResult(await bannerService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await bannerService.DeleteAsync(id));
    }
}
