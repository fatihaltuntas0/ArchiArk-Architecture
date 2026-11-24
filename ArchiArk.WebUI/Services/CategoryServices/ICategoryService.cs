using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CategoryDTOs;

namespace ArchiArk.WebUI.Services.CategoryServices
{
    public interface ICategoryService
    {
        Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync();
        Task<BaseResult<UpdateCategoryDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto updateCategoryDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
