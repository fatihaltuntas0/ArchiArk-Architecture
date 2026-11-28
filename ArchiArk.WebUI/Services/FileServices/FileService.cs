using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.FileDTOs;
using ArchiArk.WebUI.Exceptions;
using System.Net.Http.Headers;

namespace ArchiArk.WebUI.Services.FileServices
{
    public class FileService(HttpClient client) : IFileService
    {
        public async Task<BaseResult<ResultFileDto>> UploadFileAsync(IFormFile file)
        {
            var form = new MultipartFormDataContent();

            if (file is null || file.Length <= 0)
            {
                throw new ApiValidationException([new Error { PropertyName = "file", ErrorMessage = "Lütfen dosya seçin." }]);
            }

            var streamContent = new StreamContent(file.OpenReadStream());
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            form.Add(streamContent, "file", file.FileName);

            var response = await client.PostAsync("images/upload", form);

            if(!response.IsSuccessStatusCode)
            {
                throw new ApiValidationException([new Error { PropertyName = "file", ErrorMessage = "Dosya yüklenirken bir hata oluştu." }]);
            }

            return await response.Content.ReadFromJsonAsync<BaseResult<ResultFileDto>>();
        }
    }
}
