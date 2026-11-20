using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.UserDTOs;

namespace ArchiArk.Business.Services.UserServices
{
    public interface IUserService
    {
        Task<BaseResult<object>> CreateUserAsync(CreateUserDto createUserDto);
    }
}
