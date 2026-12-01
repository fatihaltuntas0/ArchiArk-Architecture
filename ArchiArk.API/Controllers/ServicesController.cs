using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ServiceDTOs;
using ArchiArk.Business.Services.ServiceServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class ServicesController(IServiceService serviceService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultServiceDto>>>> GetAll() => ToActionResult(await serviceService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultServiceDto>>> GetById(Guid id) => ToActionResult(await serviceService.GetByIdAsync(id));

        [AllowAnonymous]
        [HttpGet("active")]
        public async Task<ActionResult<BaseResult<List<ResultServiceDto>>>> GetActive() => ToActionResult(await serviceService.GetActiveAsync());

        [AllowAnonymous]
        [HttpGet("active/{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultServiceDto>>> GetActiveById(Guid id) => ToActionResult(await serviceService.GetActiveByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateServiceDto dto) => ToActionResult(await serviceService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateServiceDto dto) => ToActionResult(await serviceService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await serviceService.DeleteAsync(id));
    }
}
