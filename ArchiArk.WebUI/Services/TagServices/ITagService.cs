using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TagDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.TagServices
{
    public interface ITagService : ICrudService<ResultTagDto, CreateTagDto, UpdateTagDto>
    {
    }
}
