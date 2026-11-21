using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TestimonialDTOs;
using ArchiArk.Business.Services.TestimonialServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    public class TestimonialsController(ITestimonialService testimonialService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultTestimonialDto>>>> GetAll() => ToActionResult(await testimonialService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BaseResult<ResultTestimonialDto>>> GetById(Guid id) => ToActionResult(await testimonialService.GetByIdAsync(id));

        [AllowAnonymous]
        [HttpGet("active")]
        public async Task<ActionResult<BaseResult<List<ResultTestimonialDto>>>> GetActive() => ToActionResult(await testimonialService.GetActiveAsync());

        [HttpPost]
        public async Task<ActionResult<BaseResult<object>>> Create(CreateTestimonialDto dto) => ToActionResult(await testimonialService.CreateAsync(dto));

        [HttpPut]
        public async Task<ActionResult<BaseResult<object>>> Update(UpdateTestimonialDto dto) => ToActionResult(await testimonialService.UpdateAsync(dto));

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<BaseResult<object>>> Delete(Guid id) => ToActionResult(await testimonialService.DeleteAsync(id));
    }
}
