using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.Base
{
    // Shared body of all CRUD services that call the API (DRY).
    // Entity-specific services only provide the endpoint name and add extra methods if needed.
    public abstract class CrudService<TResult, TCreate, TUpdate>(HttpClient client, IFileService fileService, string endpoint)
        : ICrudService<TResult, TCreate, TUpdate>
    {
        public virtual async Task<BaseResult<List<TResult>>> GetAllAsync()
        {
            var response = await client.GetAsync(endpoint);
            return await response.ReadBodyAsync<List<TResult>>();
        }

        public virtual async Task<BaseResult<TUpdate>> GetByIdAsync(Guid id)
        {
            var response = await client.GetAsync($"{endpoint}/{id}");
            return await response.ReadBodyAsync<TUpdate>();
        }

        public virtual async Task<BaseResult<object>> CreateAsync(TCreate dto)
        {
            await UploadImageIfAnyAsync(dto);
            var response = await client.PostAsJsonAsync(endpoint, dto);
            return await response.ReadResultAsync();
        }

        public virtual async Task<BaseResult<object>> UpdateAsync(TUpdate dto)
        {
            await UploadImageIfAnyAsync(dto);
            var response = await client.PutAsJsonAsync(endpoint, dto);
            return await response.ReadResultAsync();
        }

        public virtual async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync($"{endpoint}/{id}");
            return await response.ReadBodyAsync<object>();
        }

        // Uploads to S3 and updates ImageUrl if a new file was chosen; otherwise the existing ImageUrl is kept.
        private async Task UploadImageIfAnyAsync(object dto)
        {
            if (dto is IImageUpload { File: { Length: > 0 } file } imageDto)
            {
                var upload = await fileService.UploadFileAsync(file);
                imageDto.ImageUrl = upload.Data.ImageUrl;
            }
        }
    }
}
