using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.TokenDTOs;
using ArchiArk.WebUI.DTOs.UserDTOs;
using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Extensions;
using Microsoft.AspNetCore.Authentication;
using ArchiArk.WebUI.Security;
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

        public async Task ChangePasswordAsync(ChangePasswordDto dto)
        {
            var response = await client.PostAsJsonAsync("users/change-password", dto);
            await response.ReadResultAsync();
        }

        // Throws ApiValidationException when the API refuses (validation, duplicate email)
        public async Task RegisterVisitorAsync(RegisterVisitorDto dto)
        {
            var response = await client.PostAsJsonAsync("users/register-visitor", dto);
            await response.ReadResultAsync();
        }

        public async Task<BaseResult<TokenResponseDto>> LoginAsync(LoginDto loginDto, LoginTarget target)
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

            // The admin login only accepts accounts that can use the panel. Anyone else gets the same message as a wrong
            // password (and no session), so a site visitor cannot even tell the account is valid here.
            if(target == LoginTarget.Admin && !HasPanelAccess(claims))
            {
                throw new ApiValidationException([new Error { ErrorMessage = "E-posta veya şifre hatalı." }]);
            }

            var scheme = target == LoginTarget.Admin ? AuthSchemes.Admin : AuthSchemes.Site;
            var claimsIdentity = new ClaimsIdentity(claims, scheme, "name", ClaimTypes.Role);

            var authProperties = new AuthenticationProperties
            {
                ExpiresUtc = result.Data.ExpireTime,
                IsPersistent = true
            };

            await httpContextAccessor.HttpContext.SignInAsync(scheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            return result;
        }

        // Panel access = the Admin role or at least one permission (same rule as ClaimsPrincipalExtensions.CanAnything).
        private static bool HasPanelAccess(IEnumerable<Claim> claims)
            => claims.Any(c => c.Type == ClaimTypes.Role && c.Value == ClaimsPrincipalExtensions.AdminRole)
               || claims.Any(c => c.Type == PermissionCatalog.ClaimType && !string.IsNullOrWhiteSpace(c.Value));
    }
}
