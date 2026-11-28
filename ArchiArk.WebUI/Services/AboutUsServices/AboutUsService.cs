using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.AboutUsDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.AboutUsServices
{
    public class AboutUsService(HttpClient client, IFileService fileService)
        : CrudService<ResultAboutUsDto, CreateAboutUsDto, UpdateAboutUsDto>(client, fileService, "abouts"), IAboutUsService
    {
    }
}
