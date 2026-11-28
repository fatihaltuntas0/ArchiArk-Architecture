using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ServiceDTOs;

namespace ArchiArk.WebUI.Services.ServicesServices
{
    public interface IServicesServices
    {
        Task<BaseResult<List<ResultServiceDto>>> GetAllAsync();
    }
}
