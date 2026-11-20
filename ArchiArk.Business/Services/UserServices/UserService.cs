using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.UserDTOs;
using ArchiArk.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;

namespace ArchiArk.Business.Services.UserServices
{
    public class UserService(UserManager<AppUser> userManager) : IUserService
    {
        public async Task<BaseResult<object>> CreateUserAsync(CreateUserDto createUserDto)
        {
            var user = createUserDto.Adapt<AppUser>();
            var result = await userManager.CreateAsync(user, createUserDto.Password);

            if (!result.Succeeded)
            {
                return BaseResult<object>.Fail(result.Errors);
            }

            return BaseResult<object>.Success(new { Message = "User Created." });
        }
    }
}
