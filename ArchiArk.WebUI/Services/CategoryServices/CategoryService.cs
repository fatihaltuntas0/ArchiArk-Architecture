using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.CategoryServices
{
    public class CategoryService(HttpClient client, IFileService fileService)
        : CrudService<ResultCategoryDto, CreateCategoryDto, UpdateCategoryDto>(client, fileService, "categories"), ICategoryService
    {
    }
}
