using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TokenDTOs;
using ArchiArk.Business.DTOs.UserDTOs;

namespace ArchiArk.Business.Services.UserServices
{
    public interface IUserService
    {
        Task<BaseResult<object>> CreateUserAsync(CreateUserDto createUserDto);
        Task<BaseResult<object>> RegisterVisitorAsync(RegisterVisitorDto registerVisitorDto);
        Task<BaseResult<TokenResponseDto>> LoginAsync(LoginDto loginDto);
        Task<BaseResult<object>> ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto);

        Task<BaseResult<List<ResultUserDto>>> GetAllUsersAsync();
    }
}
