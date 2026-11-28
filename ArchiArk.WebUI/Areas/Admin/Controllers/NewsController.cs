using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Services.CategoryServices;
using ArchiArk.WebUI.Services.NewsServices;
using ArchiArk.WebUI.Services.TagServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NewsController(INewsService service, ICategoryService categoryService, ITagService tagService) : CrudController<ResultNewsDto, CreateNewsDto, UpdateNewsDto>(service)
    {

        protected override async Task LoadLookupsAsync()
        {
            var categories = await categoryService.GetAllAsync();
            ViewBag.categories = categories.Data
                .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                .ToList();

            var tags = await tagService.GetAllAsync();
            ViewBag.tags = tags.Data
                .Select(t => new SelectListItem { Text = t.Name, Value = t.Id.ToString() })
                .ToList();
        }
    }
}
