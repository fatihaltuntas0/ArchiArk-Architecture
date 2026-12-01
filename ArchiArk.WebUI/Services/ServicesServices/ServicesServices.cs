using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.ServicesServices
{
    public class ServicesServices(HttpClient client, IFileService fileService)
        : CrudService<ResultServiceDto, CreateServiceDto, UpdateServiceDto>(client, fileService, "services"), IServicesServices
    {
        public async Task<BaseResult<List<ResultServiceDto>>> GetActiveAsync()
        {
            var response = await client.GetAsync("services/active");
            return await response.ReadBodyAsync<List<ResultServiceDto>>();
        }

        public async Task<BaseResult<ResultServiceDto>> GetActiveByIdAsync(Guid id)
        {
            var response = await client.GetAsync("services/active/" + id);
            return await response.ReadBodyAsync<ResultServiceDto>();
        }
    }
}
