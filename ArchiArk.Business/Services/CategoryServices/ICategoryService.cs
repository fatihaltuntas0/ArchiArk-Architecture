using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CategoryDTOs;

namespace ArchiArk.Business.Services.CategoryServices
{
    public interface ICategoryService
    {
        Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync();
        Task<BaseResult<ResultCategoryDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto updateCategoryDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
