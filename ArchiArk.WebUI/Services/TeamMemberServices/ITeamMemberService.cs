using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TeamMemberDTOs;
using ArchiArk.WebUI.DTOs.SocialLinkDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.TeamMemberServices
{
    public interface ITeamMemberService : ICrudService<ResultTeamMemberDto, CreateTeamMemberDto, UpdateTeamMemberDto>
    {
        Task<BaseResult<ResultTeamMemberDto>> GetDetailAsync(Guid id);
        Task<BaseResult<List<ResultTeamMemberDto>>> GetActiveAsync();
    }
}
