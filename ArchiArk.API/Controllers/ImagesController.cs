using ArchiArk.API.Security;
using ArchiArk.Business.Services.FileServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ImagesController(IFileService fileService) : ControllerBase
    {

        [HttpPost("upload")]
        public async Task<IActionResult> FileUpload(IFormFile file)
        {
            var response = await fileService.UploadImageToS3Async(file);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }

        // Editors may upload images but not delete them
        [Authorize(Roles = AppRoles.Admin)]
        [HttpDelete]
        public async Task<IActionResult> DeleteFile([FromQuery] string imageUrl)
        {
            var response = await fileService.DeleteFileAsync(imageUrl);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
    }
}
