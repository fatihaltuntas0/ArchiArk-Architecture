using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.Services.CategoryServices;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController(ICategoryService categoryService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await categoryService.GetAllAsync();
            return View(response.Data);
        }


        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            await categoryService.CreateAsync(createCategoryDto);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(Guid id)
        {
            var response = await categoryService.GetByIdAsync(id);

            if(response.IsFailure)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(UpdateCategoryDto updateCategoryDto)
        {
            await categoryService.UpdateAsync(updateCategoryDto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            await categoryService.DeleteAsync(id);
            await Task.Delay(1500);
            return RedirectToAction(nameof(Index));
        }
    }
}
