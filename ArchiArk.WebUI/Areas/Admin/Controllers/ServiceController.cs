using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.ServiceDTOs;
using ArchiArk.WebUI.Services.ServicesServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ServiceController(IServicesServices service) : CrudController<ResultServiceDto, CreateServiceDto, UpdateServiceDto>(service)
    {
    }
}
