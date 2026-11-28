using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TeamMemberDTOs;
using ArchiArk.WebUI.DTOs.SocialLinkDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.TeamMemberServices
{
    public class TeamMemberService(HttpClient client, IFileService fileService)
        : CrudService<ResultTeamMemberDto, CreateTeamMemberDto, UpdateTeamMemberDto>(client, fileService, "teammembers"), ITeamMemberService
    {
        // Edit sayfası için sosyal medya bağlantılarıyla birlikte kayıt
        public async Task<BaseResult<ResultTeamMemberDto>> GetDetailAsync(Guid id)
        {
            var response = await client.GetAsync($"teammembers/{id}");
            return await response.ReadBodyAsync<ResultTeamMemberDto>();
        }
    }
}
