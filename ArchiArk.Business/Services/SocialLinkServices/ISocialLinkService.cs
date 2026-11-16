using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.SocialLinkDTOs;

namespace ArchiArk.Business.Services.SocialLinkServices
{
    public interface ISocialLinkService
    {
        Task<BaseResult<List<ResultSocialLinkDto>>> GetAllAsync();
        Task<BaseResult<ResultSocialLinkDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateSocialLinkDto createSocialLinkDto);
        Task<BaseResult<object>> UpdateAsync(UpdateSocialLinkDto updateSocialLinkDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
