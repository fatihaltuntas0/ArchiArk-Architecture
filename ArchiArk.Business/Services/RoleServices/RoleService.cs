using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleDTOs;
using ArchiArk.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.RoleServices
{
    public class RoleService(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager) : IRoleService
    {
        public async Task<BaseResult<object>> CreateRole(CreateRoleDto createRoleDto)
        {
            var role = createRoleDto.Adapt<AppRole>();
            var result = await roleManager.CreateAsync(role);

            if(!result.Succeeded)
            {
                return IdentityFail(result);
            }

            return BaseResult<object>.Success(new { Message = "Role Created." });
        }

        public async Task<BaseResult<List<ResultRoleDto>>> GetAllRoleAsync()
        {
            var roles = await roleManager.Roles.ToListAsync();
            var mappedRoles = roles.Adapt<List<ResultRoleDto>>();

            return BaseResult<List<ResultRoleDto>>.Success(mappedRoles);
        }

        public async Task<BaseResult<ResultRoleDto>> GetByIdAsync(Guid id)
        {
            var role = await roleManager.FindByIdAsync(id.ToString());
            if(role is null)
            {
                return BaseResult<ResultRoleDto>.Fail("Role not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultRoleDto>.Success(role.Adapt<ResultRoleDto>());
        }

        public async Task<BaseResult<object>> UpdateRoleAsync(UpdateRoleDto updateRoleDto)
        {
            var role = await roleManager.FindByIdAsync(updateRoleDto.Id.ToString());
            if(role is null)
            {
                return BaseResult<object>.Fail("Role not found.", ErrorType.NotFound);
            }

            // Admin (permission bypass) and User (self-registered visitors) are recognized by name, so they cannot be renamed.
            if(IsSystemRole(role.Name))
            {
                return BaseResult<object>.Fail("Admin ve User sistem rolleridir, değiştirilemez.", ErrorType.Conflict);
            }

            // Users keep their role through the role id, so renaming is safe for existing assignments.
            role.Name = updateRoleDto.Name;
            var result = await roleManager.UpdateAsync(role);

            if(!result.Succeeded)
            {
                return IdentityFail(result);
            }

            return BaseResult<object>.Success(new { Message = "Role Updated." });
        }

        public async Task<BaseResult<object>> DeleteRoleAsync(Guid id)
        {
            var role = await roleManager.FindByIdAsync(id.ToString());
            if(role is null)
            {
                return BaseResult<object>.Fail("Role not found.", ErrorType.NotFound);
            }

            if(IsSystemRole(role.Name))
            {
                return BaseResult<object>.Fail("Admin ve User sistem rolleridir, silinemez.", ErrorType.Conflict);
            }

            // Deleting a role would silently remove it from every user, so refuse while it is still assigned (same rule as categories in use).
            var usersInRole = await userManager.GetUsersInRoleAsync(role.Name!);
            if(usersInRole.Count > 0)
            {
                return BaseResult<object>.Fail("Bu role atanmış kullanıcılar olduğu için silinemez.", ErrorType.Conflict);
            }

            var result = await roleManager.DeleteAsync(role);

            if(!result.Succeeded)
            {
                return IdentityFail(result);
            }

            return BaseResult<object>.Success(new { Message = "Role Deleted." });
        }

        private static bool IsSystemRole(string? name) => name is "Admin" or "User" or "Demo";

        // Identity errors have a { Code, Description } shape that the WebUI error reader does not know,
        // so they are turned into plain messages (duplicate name gets a Turkish Conflict message).
        private static BaseResult<object> IdentityFail(IdentityResult result)
        {
            if(result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.DuplicateRoleName)))
            {
                return BaseResult<object>.Fail("Bu isimde bir rol zaten var.", ErrorType.Conflict);
            }

            return BaseResult<object>.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }
}
