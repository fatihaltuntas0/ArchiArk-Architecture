using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TeamMemberDTOs;

namespace ArchiArk.Business.Services.TeamMemberServices
{
    public interface ITeamMemberService
    {
        Task<BaseResult<List<ResultTeamMemberDto>>> GetAllAsync();
        Task<BaseResult<ResultTeamMemberDto>> GetByIdAsync(Guid id);
        Task<BaseResult<List<ResultTeamMemberDto>>> GetActiveAsync();
        Task<BaseResult<object>> CreateAsync(CreateTeamMemberDto createTeamMemberDto);
        Task<BaseResult<object>> UpdateAsync(UpdateTeamMemberDto updateTeamMemberDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
