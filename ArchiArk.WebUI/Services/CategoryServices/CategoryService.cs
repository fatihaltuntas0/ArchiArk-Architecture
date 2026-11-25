using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.Exceptions;

namespace ArchiArk.WebUI.Services.CategoryServices
{
    public class CategoryService(HttpClient client) : ICategoryService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var response = await client.PostAsJsonAsync("categories", createCategoryDto);

            return await ReadResultAsync(response);
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync("categories/"+id);

            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }

        public async Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync()
        {
            return await client.GetFromJsonAsync<BaseResult<List<ResultCategoryDto>>>("categories");
        }

        public async Task<BaseResult<UpdateCategoryDto>> GetByIdAsync(Guid id)
        {
            return await client.GetFromJsonAsync<BaseResult<UpdateCategoryDto>>("categories/"+id);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto updateCategoryDto)
        {
            var response = await client.PutAsJsonAsync("categories", updateCategoryDto);
            return await ReadResultAsync(response);
        }

        private static async Task<BaseResult<object>> ReadResultAsync(HttpResponseMessage response)
        {
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();

            if(result is null) throw new InvalidOperationException($"API geçersiz yanıt döndü ({(int)response.StatusCode}.");

            if (result.IsFailure) throw new ApiValidationException(result.Errors);

            return result;
        }
    }
}
