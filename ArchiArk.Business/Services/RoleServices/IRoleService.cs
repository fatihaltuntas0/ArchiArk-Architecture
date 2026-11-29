using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleDTOs;

namespace ArchiArk.Business.Services.RoleServices
{
    public interface IRoleService
    {
        Task<BaseResult<object>> CreateRole(CreateRoleDto createRoleDto);
        Task<BaseResult<List<ResultRoleDto>>> GetAllRoleAsync();
        Task<BaseResult<ResultRoleDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> UpdateRoleAsync(UpdateRoleDto updateRoleDto);
        Task<BaseResult<object>> DeleteRoleAsync(Guid id);
    }
}
