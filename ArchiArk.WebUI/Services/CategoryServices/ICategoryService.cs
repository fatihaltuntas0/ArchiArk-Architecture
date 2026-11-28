using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.CategoryServices
{
    public interface ICategoryService : ICrudService<ResultCategoryDto, CreateCategoryDto, UpdateCategoryDto>
    {
    }
}
