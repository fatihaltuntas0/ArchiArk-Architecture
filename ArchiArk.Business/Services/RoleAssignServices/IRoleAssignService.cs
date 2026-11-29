using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleAssignDTOs;

namespace ArchiArk.Business.Services.RoleAssignServices
{
    public interface IRoleAssignService
    {
        Task<BaseResult<List<AssignRoleDto>>> GetForRoleAssignAsync(Guid id);
        Task<BaseResult<object>> AssignRoleAsync(List<AssignRoleDto> assignRoleDtos);
    }
}
