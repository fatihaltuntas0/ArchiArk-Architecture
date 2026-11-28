using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.BannerDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.BannerServices
{
    public interface IBannerService : ICrudService<ResultBannerDto, CreateBannerDto, UpdateBannerDto>
    {
    }
}
