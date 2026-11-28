using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.NewsDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.NewsServices
{
    public interface INewsService : ICrudService<ResultNewsDto, CreateNewsDto, UpdateNewsDto>
    {
    }
}
