using ArchiArk.Business.DTOs.AboutDTOs;
using ArchiArk.Business.Services.AboutUsServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutsController(IAboutUsServices aboutUsServices) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<ResultAboutUsDto>>> GetAll()
        {
            var response = await aboutUsServices.GetAllAsync();

            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ResultAboutUsDto>> GetById(Guid id)
        {
            var response = await aboutUsServices.GetByIdAsync(id);

            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAboutUsDto createAboutUsDto)
        {
            var response = await aboutUsServices.CreateAsync(createAboutUsDto);

            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAboutUsDto updateAboutUsDto)
        {
            var response = await aboutUsServices.UpdateAsync(updateAboutUsDto);

            return response.IsSuccessful ? Ok() : BadRequest(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await aboutUsServices.DeleteAsync(id);

            return response.IsSuccessful ? Ok() : BadRequest(response);
        }
    }
}
