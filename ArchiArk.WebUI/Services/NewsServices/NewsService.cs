using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.NewsServices
{
    public class NewsService(HttpClient client, IFileService fileService)
        : CrudService<ResultNewsDto, CreateNewsDto, UpdateNewsDto>(client, fileService, "news"), INewsService
    {
    }
}
