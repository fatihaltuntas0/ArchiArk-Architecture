namespace ArchiArk.WebUI.Security
{
    public enum PermissionAction { View, Create, Edit, Delete }

    public sealed record PermissionModule(string Key, string Label, string WebController);

    // WebUI copy of ArchiArk.Business.Permissions.PermissionCatalog (WebUI references no other project). Keep both in sync.
    public static class PermissionCatalog
    {
        // JWT/cookie claim holding all of the user's permissions, comma-joined.
        public const string ClaimType = "permissions";
        public const string PanelOnly = "*panel*";

        public static IReadOnlyList<PermissionModule> Modules { get; } =
        [
            new("Abouts", "Hakkımızda", "AboutUs"),
            new("Banners", "Banner", "Banner"),
            new("Categories", "Kategoriler", "Category"),
            new("Comments", "Yorumlar", "Comment"),
            new("ContactInfos", "İletişim Bilgileri", "ContactInfo"),
            new("ContactMessages", "Mesajlar", "ContactMessage"),
            new("News", "Haberler", "News"),
            new("ProjectCategories", "Proje Kategorileri", "ProjectCategory"),
            new("Projects", "Projeler", "Project"),
            new("Services", "Hizmetler", "Service"),
            new("SocialLinks", "Sosyal Bağlantılar", "SocialLink"),
            new("Tags", "Etiketler", "Tag"),
            new("TeamMembers", "Ekip", "TeamMember"),
            new("Testimonials", "Referanslar", "Testimonial"),
            new("Users", "Kullanıcılar", "User"),
            new("Roles", "Roller", "Role"),
        ];

        public static string Name(string moduleKey, PermissionAction action) => $"{moduleKey}.{action}";

        // Permission an MVC action needs. null = no mapping (denied for non-admins), PanelOnly = any panel user.
        public static string? Required(string webController, string action, string httpMethod)
        {
            if (webController == "Dashboard" && action == "Index") return PanelOnly;

            var module = Modules.FirstOrDefault(m => m.WebController == webController);
            if (module is null) return null;

            bool post = string.Equals(httpMethod, "POST", StringComparison.OrdinalIgnoreCase);

            // Custom actions first.
            if (webController == "User" && action == "AssignRole") return Name(module.Key, PermissionAction.Edit);
            if (webController == "Role" && action == "Permissions")
                return Name(module.Key, post ? PermissionAction.Edit : PermissionAction.View);

            PermissionAction? mapped = action switch
            {
                "Index" or "Details" => PermissionAction.View,
                "Create" or "CreateProject" or "Reply" => PermissionAction.Create,
                "Edit" or "EditProject" or "MarkAllRead" or "MarkRead" => PermissionAction.Edit,
                "Delete" or "DeleteProject" => PermissionAction.Delete,
                _ => null
            };

            return mapped is null ? null : Name(module.Key, mapped.Value);
        }
    }
}
