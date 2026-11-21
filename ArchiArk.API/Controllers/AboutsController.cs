using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.AboutUsDTOs;
using ArchiArk.Business.Services.AboutUsServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    
    public class AboutsController(IAboutUsService aboutUsServices) : BaseApiController
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultAboutUsDto>>>> GetAll() => ToActionResult(await aboutUsServices.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultAboutUsDto>>> GetById(Guid id) => ToActionResult(await aboutUsServices.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateAboutUsDto dto) => ToActionResult(await aboutUsServices.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateAboutUsDto updateAboutUsDto) => ToActionResult(await aboutUsServices.UpdateAsync(updateAboutUsDto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await aboutUsServices.DeleteAsync(id));
    }
}
