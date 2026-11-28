using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.SocialLinkDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.SocialLinkServices
{
    public interface ISocialLinkService : ICrudService<ResultSocialLinkDto, CreateSocialLinkDto, UpdateSocialLinkDto>
    {
    }
}
