using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TokenDTOs;
using ArchiArk.Business.Options;
using ArchiArk.Business.Permissions;
using ArchiArk.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ArchiArk.Business.Services.JwtServices
{
    public class JwtService(IOptions<JwtTokenOptions> tokenOptions, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) : IJwtService
    {

        private readonly JwtTokenOptions _tokenOptions = tokenOptions.Value;

        public async Task<TokenResponseDto> GenerateTokenAsync(AppUser user)
        {
            SymmetricSecurityKey symmetricSecurityKey = new(Encoding.UTF8.GetBytes(_tokenOptions.Key));

            var userRoles = await userManager.GetRolesAsync(user);

            List<Claim> claims = new List<System.Security.Claims.Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName),
                new Claim("fullName", $"{user.FirstName} {user.LastName}"),
                new Claim(JwtRegisteredClaimNames.Email, user.Email)
            };

            var permissions = new HashSet<string>();

            foreach(var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));

                var roleEntity = await roleManager.FindByNameAsync(role);
                if(roleEntity is null) continue;

                foreach(var roleClaim in await roleManager.GetClaimsAsync(roleEntity))
                {
                    if(roleClaim.Type == PermissionCatalog.RoleClaimType)
                        permissions.Add(roleClaim.Value);
                }
            }

            // One claim for all permissions keeps the token and the WebUI cookie small. Admin needs none (bypass by role).
            if(permissions.Count > 0)
            {
                claims.Add(new Claim(PermissionCatalog.ClaimType, string.Join(",", permissions)));
            }

            JwtSecurityToken jwtSecurityToken = new(
                issuer: _tokenOptions.Issuer,
                audience: _tokenOptions.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(_tokenOptions.ExpireInMinutes),
                signingCredentials: new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256)
            );

            var responseDto = new TokenResponseDto()
            {
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                ExpireTime = DateTime.UtcNow.AddMinutes(_tokenOptions.ExpireInMinutes)
            };

            return responseDto;
        }
    }
}
