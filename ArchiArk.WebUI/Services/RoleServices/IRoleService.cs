using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.RoleDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.RoleServices
{
    public interface IRoleService : ICrudService<ResultRoleDto, CreateRoleDto, UpdateRoleDto>
    {
        Task<BaseResult<RolePermissionsDto>> GetPermissionsAsync(Guid id);
        Task<BaseResult<object>> UpdatePermissionsAsync(UpdateRolePermissionsDto dto);
    }
}
