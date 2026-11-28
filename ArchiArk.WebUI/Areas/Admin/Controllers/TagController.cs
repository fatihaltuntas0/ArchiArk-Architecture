using ArchiArk.WebUI.Areas.Admin.Controllers.Base;
using ArchiArk.WebUI.DTOs.TagDTOs;
using ArchiArk.WebUI.Services.TagServices;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TagController(ITagService service) : CrudController<ResultTagDto, CreateTagDto, UpdateTagDto>(service)
    {
    }
}
