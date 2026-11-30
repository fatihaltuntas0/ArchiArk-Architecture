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

        // Public list: active members (with social links), ordered by the API
        public async Task<BaseResult<List<ResultTeamMemberDto>>> GetActiveAsync()
        {
            var response = await client.GetAsync("teammembers/active");
            return await response.ReadBodyAsync<List<ResultTeamMemberDto>>();
        }
    }
}
