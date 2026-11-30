using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Services.NewsServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeNewsViewComponent(INewsService newsService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Latest 3 published news
            var response = await newsService.GetPublishedAsync(new NewsFilterDto { Take = 3 });
            return View(response.Data ?? new List<ResultNewsDto>());
        }
    }
}
