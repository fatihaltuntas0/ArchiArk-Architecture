using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Services.Base;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers.Base
{
    // Shared skeleton of the admin CRUD pages: Index / Create / Edit / Delete.
    // An entity-specific controller only supplies its service and, when needed, overrides LoadLookupsAsync and the flags.
    [Area("Admin")]
    public abstract class CrudController<TResult, TCreate, TUpdate>(ICrudService<TResult, TCreate, TUpdate> service) : Controller
        where TCreate : new()
        where TUpdate : IHasId
    {
        protected virtual bool AllowCreate => true;
        protected virtual bool AllowEdit => true;

        // Dropdown / multi-select data (ViewBag). Only called when a form is displayed.
        protected virtual Task LoadLookupsAsync() => Task.CompletedTask;

        // Extra data for the Edit page only (e.g. social media links).
        protected virtual Task LoadEditExtrasAsync(Guid id) => Task.CompletedTask;

        public virtual async Task<IActionResult> Index()
        {
            var response = await service.GetAllAsync();
            return View(response.Data);
        }

        [HttpGet]
        public virtual async Task<IActionResult> Create()
        {
            if (!AllowCreate) return NotFound();

            await LoadLookupsAsync();
            return View(new TCreate());
        }

        [HttpPost]
        public virtual async Task<IActionResult> Create(TCreate dto)
        {
            if (!AllowCreate) return NotFound();

            try
            {
                await service.CreateAsync(dto);
            }
            catch (ApiValidationException)
            {
                // The form is re-rendered after a validation error (ValidationExceptionFilter), so the dropdown data is needed again.
                await LoadLookupsAsync();
                throw;
            }

            TempData["Success"] = "Kayıt başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public virtual async Task<IActionResult> Edit(Guid id)
        {
            if (!AllowEdit) return NotFound();

            var response = await service.GetByIdAsync(id);
            if (response.IsFailure)
            {
                TempData["Error"] = ErrorMessages(response.Errors);
                return RedirectToAction(nameof(Index));
            }

            await LoadLookupsAsync();
            await LoadEditExtrasAsync(id);
            return View(response.Data);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Edit(TUpdate dto)
        {
            if (!AllowEdit) return NotFound();

            try
            {
                await service.UpdateAsync(dto);
            }
            catch (ApiValidationException)
            {
                await LoadLookupsAsync();
                await LoadEditExtrasAsync(dto.Id);
                throw;
            }

            TempData["Success"] = "Kayıt başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Delete is a POST (data is never changed with GET); the antiforgery token is validated by the global filter.
        [HttpPost]
        public virtual async Task<IActionResult> Delete(Guid id)
        {
            var response = await service.DeleteAsync(id);

            if (response.IsFailure)
                TempData["Error"] = ErrorMessages(response.Errors);
            else
                TempData["Success"] = "Kayıt silindi.";

            return RedirectToAction(nameof(Index));
        }

        protected static string ErrorMessages(List<ArchiArk.WebUI.Base.Error> errors)
            => string.Join(" ", (errors ?? []).Select(e => e.ErrorMessage));
    }
}
