using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.AboutUsDTOs;
using ArchiArk.WebUI.Services.AboutUsServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutUsController(IAboutUsService service) : CrudController<ResultAboutUsDto, CreateAboutUsDto, UpdateAboutUsDto>(service)
    {
    }
}
