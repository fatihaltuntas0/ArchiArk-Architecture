using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.SocialLinkDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.SocialLinkServices
{
    public class SocialLinkService(HttpClient client, IFileService fileService)
        : CrudService<ResultSocialLinkDto, CreateSocialLinkDto, UpdateSocialLinkDto>(client, fileService, "sociallinks"), ISocialLinkService
    {
    }
}
