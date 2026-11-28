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
    }
}
