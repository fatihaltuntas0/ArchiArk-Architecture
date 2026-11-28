using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.AboutUsDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.AboutUsServices
{
    public interface IAboutUsService : ICrudService<ResultAboutUsDto, CreateAboutUsDto, UpdateAboutUsDto>
    {
    }
}
