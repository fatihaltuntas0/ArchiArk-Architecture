using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Extensions;

namespace ArchiArk.WebUI.Services.UserServices
{
    public class UserService(HttpClient client) : IUserService
    {
        // ReadBodyAsync does not throw on a failure body (e.g. 404 "User Not Found"), so the controller can show the message.
        public async Task<BaseResult<object>> AssignRoleAsync(List<AssignRoleDto> assignRoleDtos)
        {
            var response = await client.PostAsJsonAsync("roleAssigns", assignRoleDtos);
            return await response.ReadBodyAsync<object>();
        }

        public async Task<BaseResult<List<ResultUserDtos>>> GetAllUsersAsync()
        {
            var response = await client.GetAsync("users");
            return await response.ReadBodyAsync<List<ResultUserDtos>>();
        }

        public async Task<BaseResult<List<AssignRoleDto>>> GetUserForRoleAssign(Guid id)
        {
            var response = await client.GetAsync("roleAssigns/" + id);
            return await response.ReadBodyAsync<List<AssignRoleDto>>();
        }
    }
}
