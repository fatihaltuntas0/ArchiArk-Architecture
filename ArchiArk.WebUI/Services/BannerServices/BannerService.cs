using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.BannerDTOs;
using ArchiArk.WebUI.DTOs.Enums;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.BannerServices
{
    public class BannerService(HttpClient client, IFileService fileService)
        : CrudService<ResultBannerDto, CreateBannerDto, UpdateBannerDto>(client, fileService, "banners"), IBannerService
    {
        public async Task<BaseResult<List<ResultBannerDto>>> GetActiveAsync(BannerPage page)
        {
            var response = await client.GetAsync($"banners/active?page={page}");
            return await response.ReadBodyAsync<List<ResultBannerDto>>();
        }
    }
}
