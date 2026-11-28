using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.Services.CategoryServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController(ICategoryService service) : CrudController<ResultCategoryDto, CreateCategoryDto, UpdateCategoryDto>(service)
    {
    }
}
