using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.UserDTOs;

namespace ArchiArk.WebUI.Services.UserServices
{
    public class UserService(HttpClient client) : IUserService
    {
        public async Task<BaseResult<List<ResultUserDtos>>> GetAllUsersAsync()
        {
            return await client.GetFromJsonAsync<BaseResult<List<ResultUserDtos>>>("users");
        }
    }
}
