using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ContactInfoDTOs;
using ArchiArk.WebUI.DTOs.SocialLinkDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.ContactInfoServices
{
    public interface IContactInfoService : ICrudService<ResultContactInfoDto, CreateContactInfoDto, UpdateContactInfoDto>
    {
        Task<BaseResult<ResultContactInfoDto>> GetDetailAsync(Guid id);
        Task<BaseResult<ResultContactInfoDto>> GetPublicAsync();
    }
}
