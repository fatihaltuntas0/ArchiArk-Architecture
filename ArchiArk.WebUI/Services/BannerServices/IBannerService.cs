using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.BannerDTOs;
using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.BannerServices
{
    public interface IBannerService : ICrudService<ResultBannerDto, CreateBannerDto, UpdateBannerDto>
    {
        Task<BaseResult<List<ResultBannerDto>>> GetActiveAsync(BannerPage page);
    }
}
