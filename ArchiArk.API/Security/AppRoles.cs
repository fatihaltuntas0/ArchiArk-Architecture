namespace ArchiArk.API.Security
{
    // The Admin role bypasses every permission check; all other access comes from role permissions (PermissionCatalog).
    public static class AppRoles
    {
        public const string Admin = "Admin";
    }
}
