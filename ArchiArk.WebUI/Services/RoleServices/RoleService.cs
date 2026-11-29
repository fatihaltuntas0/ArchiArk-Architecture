using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.RoleDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.Base;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.RoleServices
{
    public class RoleService(HttpClient client, IFileService fileService)
        : CrudService<ResultRoleDto, CreateRoleDto, UpdateRoleDto>(client, fileService, "role"), IRoleService
    {
        // The API creates roles at "role/register" instead of a plain POST on the endpoint, so only Create is overridden.
        public override async Task<BaseResult<object>> CreateAsync(CreateRoleDto dto)
        {
            var response = await client.PostAsJsonAsync("role/register", dto);
            return await response.ReadResultAsync();
        }
    }
}
