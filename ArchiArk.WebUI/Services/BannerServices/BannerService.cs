using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.BannerDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.BannerServices
{
    public class BannerService(HttpClient client, IFileService fileService)
        : CrudService<ResultBannerDto, CreateBannerDto, UpdateBannerDto>(client, fileService, "banners"), IBannerService
    {
    }
}
