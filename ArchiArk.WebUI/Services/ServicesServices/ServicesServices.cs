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
    }
}
