using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TokenDTOs;
using ArchiArk.Business.Options;
using ArchiArk.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ArchiArk.Business.Services.JwtServices
{
    public class JwtService(IOptions<JwtTokenOptions> tokenOptions, UserManager<AppUser> userManager) : IJwtService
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
                new Claim("fullName", string.Join("", user.FirstName, user.LastName)),
                new Claim(JwtRegisteredClaimNames.Email, user.Email)
            };

            foreach(var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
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
