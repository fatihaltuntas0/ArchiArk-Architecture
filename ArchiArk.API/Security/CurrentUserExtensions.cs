using System.Security.Claims;

namespace ArchiArk.API.Security
{
    public static class CurrentUserExtensions
    {
        // Reads the caller's identity from the JWT. Both the mapped (ClaimTypes.*) and the raw JWT claim names are tried, because
        // the inbound claim mapping of the JWT handler decides which one is present.
        public static bool TryGetIdentity(this ClaimsPrincipal user, out Guid id, out string name, out string email)
        {
            var rawId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
            email = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue("email") ?? string.Empty;
            name = user.FindFirstValue("fullName") ?? user.FindFirstValue(ClaimTypes.Name) ?? user.FindFirstValue("name") ?? string.Empty;

            return Guid.TryParse(rawId, out id) && !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(email);
        }
    }
}
