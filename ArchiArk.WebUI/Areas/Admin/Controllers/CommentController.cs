using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.CommentDTOs;
using ArchiArk.WebUI.Services.CommentServices;
using ArchiArk.WebUI.Services.NewsServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CommentController(ICommentService service, INewsService newsService) : CrudController<ResultCommentDto, CreateCommentDto, UpdateCommentDto>(service)
    {
        protected override bool AllowCreate => false;

        // Yorum listesinde haber başlığını göstermek için NewsId -> Title sözlüğü
        public override async Task<IActionResult> Index()
        {
            var news = await newsService.GetAllAsync();
            ViewBag.NewsTitles = (news.Data ?? []).ToDictionary(x => x.Id, x => x.Title);
            return await base.Index();
        }
    }
}
