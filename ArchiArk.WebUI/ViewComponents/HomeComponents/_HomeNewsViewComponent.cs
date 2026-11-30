using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Services.NewsServices;
using Microsoft.AspNetCore.Mvc;
using ArchiArk.WebUI.ViewComponents;
using System.Threading.Tasks;

namespace ArchiArk.WebUI.ViewComponents.HomeComponents
{
    public class _HomeNewsViewComponent(INewsService newsService) : SafeViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Latest 3 published news
            return await SafeViewAsync(async () =>
            {
                var response = await newsService.GetPublishedAsync(new NewsFilterDto { Take = 3 });
                return response.Data ?? new List<ResultNewsDto>();
            }, new List<ResultNewsDto>());
        }
    }
}
