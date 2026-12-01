using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.ServicesServices
{
    public interface IServicesServices : ICrudService<ResultServiceDto, CreateServiceDto, UpdateServiceDto>
    {
        Task<BaseResult<List<ResultServiceDto>>> GetActiveAsync();
        Task<BaseResult<ResultServiceDto>> GetActiveByIdAsync(Guid id);
    }
}
