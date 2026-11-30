using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.Base;
using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.NewsServices
{
    public class NewsService(HttpClient client, IFileService fileService)
        : CrudService<ResultNewsDto, CreateNewsDto, UpdateNewsDto>(client, fileService, "news"), INewsService
    {
        // Public list: only published news, newest first (filters are optional)
        public async Task<BaseResult<List<ResultNewsDto>>> GetPublishedAsync(NewsFilterDto filter)
        {
            var query = new List<string>();
            if (filter.CategoryId.HasValue) query.Add($"categoryId={filter.CategoryId}");
            if (filter.TagId.HasValue) query.Add($"tagId={filter.TagId}");
            if (!string.IsNullOrWhiteSpace(filter.Search)) query.Add($"search={Uri.EscapeDataString(filter.Search)}");
            if (filter.Take.HasValue) query.Add($"take={filter.Take}");

            var url = "news/published" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            var response = await client.GetAsync(url);
            return await response.ReadBodyAsync<List<ResultNewsDto>>();
        }

        // Public paged list: same filters as GetPublishedAsync plus page/pageSize
        public async Task<BaseResult<PagedResultDto<ResultNewsDto>>> GetPublishedPagedAsync(NewsFilterDto filter)
        {
            var query = new List<string>();
            if (filter.CategoryId.HasValue) query.Add($"categoryId={filter.CategoryId}");
            if (filter.TagId.HasValue) query.Add($"tagId={filter.TagId}");
            if (!string.IsNullOrWhiteSpace(filter.Search)) query.Add($"search={Uri.EscapeDataString(filter.Search)}");
            if (filter.Page.HasValue) query.Add($"page={filter.Page}");
            if (filter.PageSize.HasValue) query.Add($"pageSize={filter.PageSize}");

            var url = "news/published/paged" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            var response = await client.GetAsync(url);
            return await response.ReadBodyAsync<PagedResultDto<ResultNewsDto>>();
        }

        // Public detail: 404 (failure result) when the news is missing or not published yet
        public async Task<BaseResult<ResultNewsDto>> GetPublishedDetailAsync(Guid id)
        {
            var response = await client.GetAsync($"news/published/{id}");
            return await response.ReadBodyAsync<ResultNewsDto>();
        }
    }
}
