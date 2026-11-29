using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.UserDTOs;

namespace ArchiArk.WebUI.Services.UserServices
{
    public interface IUserService
    {
        Task<BaseResult<List<ResultUserDtos>>> GetAllUsersAsync();
    }
}
