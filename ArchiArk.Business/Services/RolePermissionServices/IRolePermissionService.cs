using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RolePermissionDTOs;

namespace ArchiArk.Business.Services.RolePermissionServices
{
    public interface IRolePermissionService
    {
        Task<BaseResult<RolePermissionsDto>> GetAsync(Guid roleId);
        Task<BaseResult<object>> UpdateAsync(UpdateRolePermissionsDto dto);
    }
}
