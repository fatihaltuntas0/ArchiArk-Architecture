using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.RoleDTOs;
using ArchiArk.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.RoleServices
{
    public class RoleService(RoleManager<AppRole> roleManager) : IRoleService
    {
        public async Task<BaseResult<object>> CreateRole(CreateRoleDto createRoleDto)
        {
            var role = createRoleDto.Adapt<AppRole>();
            var result = await roleManager.CreateAsync(role);

            if(!result.Succeeded)
            {
                return BaseResult<object>.Fail(result.Errors);
            }

            return BaseResult<object>.Success(new { Message = "Role Created." });
        }

        public async Task<BaseResult<List<ResultRoleDto>>> GetAllRoleAsync()
        {
            var roles = await roleManager.Roles.ToListAsync();
            var mappedRoles = roles.Adapt<List<ResultRoleDto>>();

            return BaseResult<List<ResultRoleDto>>.Success(mappedRoles);
        }
    }
}
