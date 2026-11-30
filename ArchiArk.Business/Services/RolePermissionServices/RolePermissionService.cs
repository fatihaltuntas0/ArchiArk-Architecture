using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RolePermissionDTOs;
using ArchiArk.Business.Permissions;
using ArchiArk.Entity.Entities;
using Microsoft.AspNetCore.Identity;

namespace ArchiArk.Business.Services.RolePermissionServices
{
    public class RolePermissionService(RoleManager<AppRole> roleManager) : IRolePermissionService
    {
        private const string AdminRole = "Admin";
        // Visitor accounts must never reach the panel, so this role cannot be given permissions.
        private const string UserRole = "User";

        public async Task<BaseResult<RolePermissionsDto>> GetAsync(Guid roleId)
        {
            var role = await roleManager.FindByIdAsync(roleId.ToString());
            if (role is null)
                return BaseResult<RolePermissionsDto>.Fail("Role not found.", ErrorType.NotFound);

            var claims = await roleManager.GetClaimsAsync(role);

            return BaseResult<RolePermissionsDto>.Success(new RolePermissionsDto
            {
                RoleId = role.Id,
                RoleName = role.Name ?? string.Empty,
                IsAdmin = role.Name == AdminRole,
                IsLocked = role.Name is AdminRole or UserRole,
                Permissions = claims.Where(c => c.Type == PermissionCatalog.RoleClaimType).Select(c => c.Value).ToList()
            });
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateRolePermissionsDto dto)
        {
            var role = await roleManager.FindByIdAsync(dto.RoleId.ToString());
            if (role is null)
                return BaseResult<object>.Fail("Role not found.", ErrorType.NotFound);

            // Admin bypasses every check; editing it could only lock someone out.
            if (role.Name == AdminRole)
                return BaseResult<object>.Fail("Admin rolünün izinleri değiştirilemez.", ErrorType.Conflict);

            if (role.Name == UserRole)
                return BaseResult<object>.Fail("User rolüne panel izni verilemez.", ErrorType.Conflict);

            var requested = (dto.Permissions ?? []).Distinct().ToList();
            var unknown = requested.Where(p => !PermissionCatalog.IsValid(p)).ToList();
            if (unknown.Count > 0)
                return BaseResult<object>.Fail("Geçersiz izin: " + string.Join(", ", unknown));

            // Replace the role's permission claims with the submitted set.
            var existing = (await roleManager.GetClaimsAsync(role))
                .Where(c => c.Type == PermissionCatalog.RoleClaimType).ToList();

            foreach (var claim in existing)
                await roleManager.RemoveClaimAsync(role, claim);

            foreach (var permission in requested)
                await roleManager.AddClaimAsync(role, new System.Security.Claims.Claim(PermissionCatalog.RoleClaimType, permission));

            return BaseResult<object>.Success(new { Message = "Role permissions updated." });
        }
    }
}
