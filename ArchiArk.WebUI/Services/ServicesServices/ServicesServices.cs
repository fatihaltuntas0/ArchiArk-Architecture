using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Extensions;

namespace ArchiArk.WebUI.Services.ServicesServices
{
    public class ServicesServices(HttpClient client) : IServicesServices
    {
        public async Task<BaseResult<List<ResultServiceDto>>> GetAllAsync()
        {
            var response = await client.GetAsync("services");
            return await response.ReadBodyAsync<List<ResultServiceDto>>();
        }
    }
}
