using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleAssignDTOs;
using ArchiArk.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.RoleAssingServices
{
    public class RoleAssingService(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) : IRoleAssingService
    {
        public async Task<BaseResult<object>> AssignRoleAsync(List<AssingRoleDto> assingRoleDtos)
        {
            var userId = assingRoleDtos.Select(x => x.UserId).FirstOrDefault();

            var user = await userManager.FindByIdAsync(userId.ToString());
            if(user is null)
            {
                return BaseResult<object>.Fail("User Not Found");
            }

            foreach(var assingRole in assingRoleDtos)
            {
                if(assingRole.RoleExist)
                {
                    await userManager.AddToRoleAsync(user, assingRole.RoleName);
                } else
                {
                    await userManager.RemoveFromRoleAsync(user, assingRole.RoleName);
                }    
            }

            return BaseResult<object>.Success(new { Message = "Role Assing Success." });
        }

        public async Task<BaseResult<List<AssingRoleDto>>> GetForRoleAssingAsync(Guid id)
        {
            var user = await userManager.FindByIdAsync(id.ToString());

            if(user is null)
            {
                return BaseResult<List<AssingRoleDto>>.Fail("User Not Found");
            }

            var roles = await roleManager.Roles.ToListAsync();

            var userRoles = await userManager.GetRolesAsync(user);

            var roleAssingments = new List<AssingRoleDto>();

            foreach(var role in roles)
            {
                var assingRole = new AssingRoleDto
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                    RoleName = role.Name,
                    RoleExist = userRoles.Contains(role.Name)
                };
                roleAssingments.Add(assingRole);
            }

            return BaseResult<List<AssingRoleDto>>.Success(roleAssingments);
        }
    }
}
