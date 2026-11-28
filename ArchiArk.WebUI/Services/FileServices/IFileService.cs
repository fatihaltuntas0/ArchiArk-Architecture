using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.FileDTOs;

namespace ArchiArk.WebUI.Services.FileServices
{
    public interface IFileService
    {
        Task<BaseResult<ResultFileDto>> UploadFileAsync(IFormFile file);
    }
}
