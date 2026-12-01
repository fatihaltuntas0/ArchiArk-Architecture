using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Models;
using ArchiArk.WebUI.Security;
using ArchiArk.WebUI.Services.CategoryServices;
using ArchiArk.WebUI.Services.CommentServices;
using ArchiArk.WebUI.Services.NewsServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Controllers
{
    [AllowAnonymous] // public site
    [ServiceFilter(typeof(ArchiArk.WebUI.Filters.PublicApiFailureFilter))] // API outage -> public 503 page
    public class NewsController(INewsService newsService, ICommentService commentService, ICategoryService categoryService) : Controller
    {
        [Route("haberler")]
        public async Task<IActionResult> Index(string ara, Guid? kategori, Guid? etiket, [FromQuery(Name = "sayfa")] int page = 1)
        {
            page = Math.Max(page, 1);
            var news = await newsService.GetPublishedPagedAsync(new NewsFilterDto { Search = ara, CategoryId = kategori, TagId = etiket, Page = page });
            var paged = news.Data ?? new PagedResultDto<ResultNewsDto>();

            // Page beyond the last one: go to the last page, keeping the filters
            if (paged.TotalPages > 0 && page > paged.TotalPages)
            {
                return Redirect(PagerViewModel.BuildUrl("/haberler", new Dictionary<string, string>
                {
                    ["kategori"] = kategori?.ToString(),
                    ["etiket"] = etiket?.ToString(),
                    ["ara"] = ara
                }, paged.TotalPages));
            }

            var categories = await categoryService.GetAllAsync();

            return View(new NewsListViewModel
            {
                News = paged,
                Search = ara,
                CategoryId = kategori,
                TagId = etiket,
                Categories = categories.Data ?? new()
            });
        }

        [Route("haber/{id:guid}")]
        public async Task<IActionResult> Detail(Guid id, [FromQuery(Name = "yanitla")] Guid? replyTo)
        {
            var model = await BuildDetailModelAsync(id, new CreateCommentDto(), replyTo);
            if (model is null) return NotFound();
            return View(model);
        }

        // After a login redirect the browser asks for the comment URL with GET: send it back to the news page
        [HttpGet("haber/{id:guid}/yorum")]
        public IActionResult CommentRedirect(Guid id) => RedirectToAction(nameof(Detail), null, new { id }, "yorum-formu");

        // Any logged-in visitor; anonymous requests are sent to /hesap/giris
        [AuthenticatedOnly]
        [HttpPost("haber/{id:guid}/yorum")]
        public async Task<IActionResult> Comment(Guid id, [Bind(Prefix = "NewComment")] CreateCommentDto dto)
        {
            dto ??= new CreateCommentDto();
            dto.NewsId = id;

            // A crafted POST must not comment on a draft or scheduled news
            var model = await BuildDetailModelAsync(id, dto, dto.ParentCommentId);
            if (model is null) return NotFound();

            try
            {
                await commentService.CreateAsync(dto);
                TempData["CommentSuccess"] = "Yorumunuz alındı.";
                return RedirectToAction(nameof(Detail), null, new { id }, "yorum-formu");
            }
            catch (ApiValidationException ex)
            {
                // Show API validation messages next to the fields (the global filter is admin-oriented)
                ModelState.Clear();
                foreach (var error in ex.Errors ?? [])
                {
                    // Only Message has a field in the form; any other error (Name, Email come from the account) goes to the summary
                    var key = error.PropertyName is "Message" ? "NewComment.Message" : string.Empty;
                    ModelState.AddModelError(key, error.ErrorMessage);
                }
            }

            return View("Detail", model);
        }

        // Shared by Detail and a failed Comment post; null = news not found / not published
        private async Task<NewsDetailViewModel> BuildDetailModelAsync(Guid id, CreateCommentDto newComment, Guid? replyTo)
        {
            var response = await newsService.GetPublishedDetailAsync(id);
            if (response.Data is null) return null;

            var comments = await commentService.GetByNewsAsync(id);
            var categories = await categoryService.GetAllAsync();
            var commentList = comments.Data ?? new List<ResultPublicCommentDto>();

            // Only a top-level comment of this news can be replied to
            var parent = replyTo.HasValue ? commentList.FirstOrDefault(c => c.Id == replyTo.Value) : null;
            newComment.ParentCommentId = parent?.Id;

            return new NewsDetailViewModel
            {
                News = response.Data,
                Comments = commentList,
                Categories = categories.Data ?? new(),
                NewComment = newComment,
                ReplyTo = parent?.Id,
                ReplyToName = parent?.Name
            };
        }
    }
}
