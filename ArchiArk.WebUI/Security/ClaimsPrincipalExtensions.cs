using System.Security.Claims;

namespace ArchiArk.WebUI.Security
{
    public static class ClaimsPrincipalExtensions
    {
        public const string AdminRole = "Admin";

        // True for Admin (bypass) or when the permission is in the user's permissions claim.
        public static bool Can(this ClaimsPrincipal user, string permission)
            => user.IsInRole(AdminRole) || Granted(user).Contains(permission);

        // True for Admin or any user holding at least one permission (panel access).
        public static bool CanAnything(this ClaimsPrincipal user)
            => user.IsInRole(AdminRole) || Granted(user).Length > 0;

        private static string[] Granted(ClaimsPrincipal user)
            => (user.FindFirst(PermissionCatalog.ClaimType)?.Value ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries);
    }
}
