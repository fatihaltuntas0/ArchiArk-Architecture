using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TagDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.TagServices
{
    public class TagService(HttpClient client, IFileService fileService)
        : CrudService<ResultTagDto, CreateTagDto, UpdateTagDto>(client, fileService, "tags"), ITagService
    {
    }
}
