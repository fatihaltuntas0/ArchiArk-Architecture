using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleAssignDTOs;

namespace ArchiArk.Business.Services.RoleAssingServices
{
    public interface IRoleAssingService
    {
        Task<BaseResult<List<AssingRoleDto>>> GetForRoleAssingAsync(Guid id);
        Task<BaseResult<object>> AssignRoleAsync(List<AssingRoleDto> assingRoleDtos);
    }
}
