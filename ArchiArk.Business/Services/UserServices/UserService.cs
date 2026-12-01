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
    public class UserService(UserManager<AppUser> userManager, IJwtService jwtService, IValidator<LoginDto> loginValidator, IValidator<CreateUserDto> createUserValidator, IValidator<RegisterVisitorDto> registerVisitorValidator, IValidator<ChangePasswordDto> changePasswordValidator) : IUserService
    {
        private const string VisitorRole = "User";
        private const string DemoRole = "Demo";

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

        public async Task<BaseResult<object>> ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto)
        {
            var validationResult = await changePasswordValidator.ValidateAsync(changePasswordDto);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user is null)
            {
                return BaseResult<object>.Fail("Oturum geçersiz.", ErrorType.Unauthorized);
            }

            // The shared demo account must not be locked out by a visitor changing its password
            if (await userManager.IsInRoleAsync(user, DemoRole))
            {
                return BaseResult<object>.Fail("Demo hesabının şifresi değiştirilemez.");
            }

            var result = await userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
            if (!result.Succeeded)
            {
                // Identity codes are flattened into one readable message (the WebUI error reader only knows ErrorMessage)
                var message = result.Errors.Any(e => e.Code == "PasswordMismatch")
                    ? "Mevcut şifre hatalı."
                    : string.Join(" ", result.Errors.Select(e => e.Description));

                return BaseResult<object>.Fail(message);
            }

            return BaseResult<object>.Success(new { Message = "Password changed." });
        }

        public async Task<BaseResult<object>> RegisterVisitorAsync(RegisterVisitorDto registerVisitorDto)
        {
            var validationResult = await registerVisitorValidator.ValidateAsync(registerVisitorDto);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            // The email doubles as the user name; the role is fixed, so a crafted body cannot pick one.
            var user = new AppUser
            {
                FirstName = registerVisitorDto.FirstName.Trim(),
                LastName = registerVisitorDto.LastName.Trim(),
                Email = registerVisitorDto.Email.Trim(),
                UserName = registerVisitorDto.Email.Trim()
            };

            var createResult = await userManager.CreateAsync(user, registerVisitorDto.Password);
            if (!createResult.Succeeded)
            {
                // Identity codes are flattened into one readable message (the WebUI error reader only knows ErrorMessage).
                var duplicate = createResult.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName");
                // Visitors have no user name field (the email is the user name), so such errors are about the email
                var invalidEmail = createResult.Errors.Any(e => e.Code is "InvalidUserName" or "InvalidEmail");
                var message = duplicate
                    ? "Bu e-posta ile kayıtlı bir hesap zaten var."
                    : invalidEmail
                        ? "Geçerli bir e-posta adresi girin."
                        : string.Join(" ", createResult.Errors.Select(e => e.Description));

                return BaseResult<object>.Fail(message, duplicate ? ErrorType.Conflict : ErrorType.Validation);
            }

            var roleResult = await userManager.AddToRoleAsync(user, VisitorRole);
            if (!roleResult.Succeeded)
            {
                // Never leave an account without its role behind
                await userManager.DeleteAsync(user);
                return BaseResult<object>.Fail("Kayıt tamamlanamadı. Lütfen daha sonra tekrar deneyin.");
            }

            return BaseResult<object>.Success(new { Message = "Visitor registered." });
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
