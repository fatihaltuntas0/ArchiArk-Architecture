using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TokenDTOs;
using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ArchiArk.WebUI.Services.UserServices
{
    public class UserService(HttpClient client, IHttpContextAccessor httpContextAccessor) : IUserService
    {
        // ReadBodyAsync does not throw on a failure body (e.g. 404 "User Not Found"), so the controller can show the message.
        public async Task<BaseResult<object>> AssignRoleAsync(List<AssignRoleDto> assignRoleDtos)
        {
            var response = await client.PostAsJsonAsync("roleAssigns", assignRoleDtos);
            return await response.ReadBodyAsync<object>();
        }

        public async Task<BaseResult<List<ResultUserDtos>>> GetAllUsersAsync()
        {
            var response = await client.GetAsync("users");
            return await response.ReadBodyAsync<List<ResultUserDtos>>();
        }

        public async Task<BaseResult<List<AssignRoleDto>>> GetUserForRoleAssign(Guid id)
        {
            var response = await client.GetAsync("roleAssigns/" + id);
            return await response.ReadBodyAsync<List<AssignRoleDto>>();
        }

        public async Task<BaseResult<TokenResponseDto>> LoginAsync(LoginDto loginDto)
        {
            var response = await client.PostAsJsonAsync("users/login", loginDto);
            // ReadBodyAsync fails clearly on an empty/invalid body instead of a NullReferenceException
            var result = await response.ReadBodyAsync<TokenResponseDto>();

            if(result.IsFailure)
            {
                throw new ApiValidationException(result.Errors);
            }

            JwtSecurityTokenHandler handler = new();

            var token = handler.ReadJwtToken(result.Data.Token);
            var claims = token.Claims.ToList();

            claims.Add(new Claim("Token", result.Data.Token));

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, "name", ClaimTypes.Role);

            var authProperties = new AuthenticationProperties
            {
                ExpiresUtc = result.Data.ExpireTime,
                IsPersistent = true
            };

            await httpContextAccessor.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            return result;
        }
    }
}
