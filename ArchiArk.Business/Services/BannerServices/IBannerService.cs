using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.BannerDTOs;

namespace ArchiArk.Business.Services.BannerServices
{
    public interface IBannerService
    {
        Task<BaseResult<List<ResultBannerDto>>> GetAllAsync();
        Task<BaseResult<ResultBannerDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateBannerDto createBannerDto);
        Task<BaseResult<object>> UpdateAsync(UpdateBannerDto updateBannerDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
