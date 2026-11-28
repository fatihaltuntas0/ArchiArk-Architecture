using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.Extensions;

namespace ArchiArk.WebUI.Services.CategoryServices
{
    public class CategoryService(HttpClient client) : ICategoryService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var response = await client.PostAsJsonAsync("categories", createCategoryDto);

            return await response.ReadResultAsync();
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync("categories/"+id);

            return await response.ReadBodyAsync<object>();
        }

        public async Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync()
        {
            var response = await client.GetAsync("categories");
            return await response.ReadBodyAsync<List<ResultCategoryDto>>();
        }

        public async Task<BaseResult<UpdateCategoryDto>> GetByIdAsync(Guid id)
        {
            var response = await client.GetAsync("categories/" + id);
            return await response.ReadBodyAsync<UpdateCategoryDto>();
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto updateCategoryDto)
        {
            var response = await client.PutAsJsonAsync("categories", updateCategoryDto);
            return await response.ReadResultAsync();
        }
    }
}
