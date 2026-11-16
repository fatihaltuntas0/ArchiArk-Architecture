using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.AboutUsDTOs;

namespace ArchiArk.Business.Services.AboutUsServices
{
    public interface IAboutUsService
    {
        Task<BaseResult<List<ResultAboutUsDto>>> GetAllAsync();
        Task<BaseResult<ResultAboutUsDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateAboutUsDto createAboutUsDto);
        Task<BaseResult<object>> UpdateAsync(UpdateAboutUsDto updateAboutUsDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
