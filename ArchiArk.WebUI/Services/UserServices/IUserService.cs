using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TokenDTOs;
using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Security;

namespace ArchiArk.WebUI.Services.UserServices
{
    public interface IUserService
    {
        Task<BaseResult<List<ResultUserDtos>>> GetAllUsersAsync();
        Task<BaseResult<List<AssignRoleDto>>> GetUserForRoleAssign(Guid id);
        Task<BaseResult<object>> AssignRoleAsync(List<AssignRoleDto> assignRoleDtos);
        Task<BaseResult<TokenResponseDto>> LoginAsync(LoginDto loginDto, LoginTarget target);
        Task RegisterVisitorAsync(RegisterVisitorDto dto);
    }
}
