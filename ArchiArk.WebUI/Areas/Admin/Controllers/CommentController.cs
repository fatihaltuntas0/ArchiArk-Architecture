using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Services.CommentServices;
using ArchiArk.WebUI.Services.NewsServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CommentController(ICommentService service, INewsService newsService) : CrudController<ResultCommentDto, CreateCommentDto, UpdateCommentDto>(service)
    {
        protected override bool AllowCreate => false;
        // Comments are written by visitors: the admin can reply and delete, not edit
        protected override bool AllowEdit => false;

        [HttpPost]
        public async Task<IActionResult> MarkAllRead()
        {
            try
            {
                await service.MarkAllReadAsync();
                TempData["Success"] = "Tüm yorumlar okundu olarak işaretlendi.";
            }
            catch (ApiValidationException ex)
            {
                // There is no MarkAllRead view to re-render, so the message goes to the list page
                TempData["Error"] = string.Join(" ", (ex.Errors ?? []).Select(e => e.ErrorMessage));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Reply(Guid parentId)
        {
            var parent = await service.GetByIdAsync(parentId);
            if (parent.IsFailure || parent.Data is null)
            {
                TempData["Error"] = ErrorMessages(parent.Errors);
                return RedirectToAction(nameof(Index));
            }

            return View(new ReplyCommentDto
            {
                ParentCommentId = parentId,
                ParentName = parent.Data.Name,
                ParentMessage = parent.Data.Message
            });
        }

        [HttpPost]
        public async Task<IActionResult> Reply(ReplyCommentDto dto)
        {
            await service.ReplyAsync(dto);
            TempData["Success"] = "Yanıtınız yayınlandı.";
            return RedirectToAction(nameof(Index));
        }

        // Yorum listesinde haber başlığını göstermek için NewsId -> Title sözlüğü
        public override async Task<IActionResult> Index()
        {
            var news = await newsService.GetAllAsync();
            ViewBag.NewsTitles = (news.Data ?? []).ToDictionary(x => x.Id, x => x.Title);
            return await base.Index();
        }
    }
}
