using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ContactInfoDTOs;
using ArchiArk.WebUI.DTOs.SocialLinkDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.ContactInfoServices
{
    public class ContactInfoService(HttpClient client, IFileService fileService)
        : CrudService<ResultContactInfoDto, CreateContactInfoDto, UpdateContactInfoDto>(client, fileService, "contactinfos"), IContactInfoService
    {
        // Edit sayfası için sosyal medya bağlantılarıyla birlikte kayıt
        public async Task<BaseResult<ResultContactInfoDto>> GetDetailAsync(Guid id)
        {
            var response = await client.GetAsync($"contactinfos/{id}");
            return await response.ReadBodyAsync<ResultContactInfoDto>();
        }

        // Public: the site has one contact record, so take the first one (Data = null when none)
        public async Task<BaseResult<ResultContactInfoDto>> GetPublicAsync()
        {
            var all = await GetAllAsync();
            return new BaseResult<ResultContactInfoDto>
            {
                Data = all.Data?.FirstOrDefault(),
                Errors = all.Errors
            };
        }
    }
}
