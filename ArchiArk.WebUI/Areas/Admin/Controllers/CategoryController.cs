using ArchiArk.WebUI.DTOs.CategoryDTOs;
using ArchiArk.WebUI.Services.CategoryServices;
using Microsoft.AspNetCore.Mvc;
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
            var response = await categoryService.CreateAsync(createCategoryDto);
            
            if(response.IsFailure)
            {
                foreach(var error in response.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(createCategoryDto);
            }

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
            var response = await categoryService.UpdateAsync(updateCategoryDto);

            if (response.IsFailure)
            {
                foreach (var error in response.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(updateCategoryDto);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            await categoryService.DeleteAsync(id);
            await Task.Delay(2000);
            return RedirectToAction(nameof(Index));
        }
    }
}
