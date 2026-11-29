using System.Security.Claims;

namespace ArchiArk.WebUI.Services.TokenServices
{
    public class TokenService(IHttpContextAccessor httpContextAccessor) : ITokenService
    {
        public string GetUserToken => httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "Token")?.Value;

        public string GetUserId => httpContextAccessor.HttpContext.User.FindFirst("sub")?.Value;

        public string GetUserRole => httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;

        public string GetUserName => httpContextAccessor.HttpContext.User.FindFirst("name")?.Value;

        public string GetUserFullName => httpContextAccessor.HttpContext.User.FindFirst("fullName")?.Value;
    }
}
