namespace ArchiArk.WebUI.Security
{
    // The admin panel and the public site have separate login cookies, so a site visitor's session is never recognized under /Admin.
    public static class AuthSchemes
    {
        public const string Admin = "AdminCookie";
        public const string Site = "SiteCookie";

        // Policy scheme used as the default: it forwards to Admin for /Admin paths and to Site everywhere else
        // (authenticate, challenge, forbid and sign-out all follow the same choice).
        public const string Smart = "SmartCookie";

        public static string ForPath(PathString path) => path.StartsWithSegments("/Admin") ? Admin : Site;
    }

    // Which login the credentials are used for.
    public enum LoginTarget { Admin, Site }
}
