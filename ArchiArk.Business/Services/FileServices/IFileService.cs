using ArchiArk.Business.Base;
using Microsoft.AspNetCore.Http;

namespace ArchiArk.Business.Services.FileServices
{
    public interface IFileService
    {
        Task<BaseResult<object>> UploadImageToS3Async(IFormFile? file);
        Task<BaseResult<object>> DeleteFileAsync(string imageUrl);
    }
}
