using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TokenDTOs;
using ArchiArk.Business.DTOs.UserDTOs;
using ArchiArk.Business.Services.JwtServices;
using ArchiArk.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.UserServices
{
    public class UserService(UserManager<AppUser> userManager, IJwtService jwtService) : IUserService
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

        public async Task<BaseResult<List<ResultUserDto>>> GetAllUsersAsync()
        {
            var users = await userManager.Users.ToListAsync();
            var mappedUsers = users.Adapt<List<ResultUserDto>>();

            foreach (var user in users)
            {
                var userRoles = await userManager.GetRolesAsync(user);
                mappedUsers.Find(x => x.Id == user.Id).Roles = userRoles;
            }

            return BaseResult<List<ResultUserDto>>.Success(mappedUsers);
        }

        public async Task<BaseResult<TokenResponseDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await userManager.FindByEmailAsync(loginDto.Email);

            if(user is null || !(await userManager.CheckPasswordAsync(user, loginDto.Password)))
            {
                return BaseResult<TokenResponseDto>.Fail("Email or Password is incorrect", ErrorType.Unauthorized);
            }

            var tokenResponse = await jwtService.GenerateTokenAsync(user);

            return BaseResult<TokenResponseDto>.Success(tokenResponse);
        }
    }
}
