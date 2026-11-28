using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.BannerDTOs;
using ArchiArk.WebUI.Services.BannerServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BannerController(IBannerService service) : CrudController<ResultBannerDto, CreateBannerDto, UpdateBannerDto>(service)
    {
    }
}
