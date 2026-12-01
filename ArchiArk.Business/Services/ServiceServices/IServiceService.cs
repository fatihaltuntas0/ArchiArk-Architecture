using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ServiceDTOs;

namespace ArchiArk.Business.Services.ServiceServices
{
    public interface IServiceService
    {
        Task<BaseResult<List<ResultServiceDto>>> GetAllAsync();
        Task<BaseResult<ResultServiceDto>> GetByIdAsync(Guid id);
        Task<BaseResult<List<ResultServiceDto>>> GetActiveAsync();
        Task<BaseResult<ResultServiceDto>> GetActiveByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateServiceDto createServiceDto);
        Task<BaseResult<object>> UpdateAsync(UpdateServiceDto updateServiceDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
