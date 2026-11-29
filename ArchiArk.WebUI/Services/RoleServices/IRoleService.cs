using ArchiArk.WebUI.DTOs.RoleDTOs;
using ArchiArk.WebUI.Services.Base;

namespace ArchiArk.WebUI.Services.RoleServices
{
    public interface IRoleService : ICrudService<ResultRoleDto, CreateRoleDto, UpdateRoleDto>
    {
    }
}
