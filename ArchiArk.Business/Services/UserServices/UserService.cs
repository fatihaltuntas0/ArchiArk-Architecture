using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TokenDTOs;
using ArchiArk.Business.DTOs.UserDTOs;
using ArchiArk.Business.Services.JwtServices;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.UserServices
{
    public class UserService(UserManager<AppUser> userManager, IJwtService jwtService, IValidator<LoginDto> loginValidator, IValidator<CreateUserDto> createUserValidator) : IUserService
    {
        public async Task<BaseResult<object>> CreateUserAsync(CreateUserDto createUserDto)
        {
            var validationResult = await createUserValidator.ValidateAsync(createUserDto);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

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
            var validationResult = await loginValidator.ValidateAsync(loginDto);
            if (!validationResult.IsValid)
            {
                return BaseResult<TokenResponseDto>.Fail(validationResult.Errors);
            }

            // Unknown email and wrong password give the same message (no user enumeration).
            const string invalidLogin = "E-posta veya şifre hatalı.";

            var user = await userManager.FindByEmailAsync(loginDto.Email);
            if(user is null)
            {
                return BaseResult<TokenResponseDto>.Fail(invalidLogin, ErrorType.Unauthorized);
            }

            // A locked account is refused even with the right password, so the lockout cannot be bypassed by guessing on.
            if(await userManager.IsLockedOutAsync(user))
            {
                return BaseResult<TokenResponseDto>.Fail("Çok fazla hatalı deneme yapıldı. Lütfen bir süre sonra tekrar deneyin.", ErrorType.Unauthorized);
            }

            if(!await userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                await userManager.AccessFailedAsync(user);
                return BaseResult<TokenResponseDto>.Fail(invalidLogin, ErrorType.Unauthorized);
            }

            await userManager.ResetAccessFailedCountAsync(user);

            var tokenResponse = await jwtService.GenerateTokenAsync(user);

            return BaseResult<TokenResponseDto>.Success(tokenResponse);
        }
    }
}
