namespace ArchiArk.Business.Permissions
{
    public enum PermissionAction { View, Create, Edit, Delete }

    // One permissioned area of the panel. ApiControllers lists every API controller that belongs to it.
    public sealed record PermissionModule(string Key, string Label, string[] ApiControllers, string WebController);

    // Single source of truth for permission names ("News.Edit"). The WebUI keeps its own copy (it references no other project).
    public static class PermissionCatalog
    {
        // Claim type of one permission stored on a role (AspNetRoleClaims).
        public const string RoleClaimType = "permission";

        // Claim type in the JWT: all of the user's permissions in ONE claim, comma-joined (keeps the cookie small).
        public const string ClaimType = "permissions";

        // Returned by Required() for endpoints that any panel user may call (e.g. image upload).
        public const string PanelOnly = "*panel*";

        public static IReadOnlyList<PermissionModule> Modules { get; } =
        [
            new("Abouts", "Hakkımızda", ["Abouts"], "AboutUs"),
            new("Banners", "Banner", ["Banners"], "Banner"),
            new("Categories", "Kategoriler", ["Categories"], "Category"),
            new("Comments", "Yorumlar", ["Comments"], "Comment"),
            new("ContactInfos", "İletişim Bilgileri", ["ContactInfos"], "ContactInfo"),
            new("ContactMessages", "Mesajlar", ["ContactMessages"], "ContactMessage"),
            new("News", "Haberler", ["News"], "News"),
            new("ProjectCategories", "Proje Kategorileri", ["ProjectCategories"], "ProjectCategory"),
            new("Projects", "Projeler", ["Projects"], "Project"),
            new("Services", "Hizmetler", ["Services"], "Service"),
            new("SocialLinks", "Sosyal Bağlantılar", ["SocialLinks"], "SocialLink"),
            new("Tags", "Etiketler", ["Tags"], "Tag"),
            new("TeamMembers", "Ekip", ["TeamMembers"], "TeamMember"),
            new("Testimonials", "Referanslar", ["Testimonials"], "Testimonial"),
            new("Users", "Kullanıcılar", ["Users", "RoleAssigns"], "User"),
            new("Roles", "Roller", ["Role"], "Role"),
        ];

        public static IReadOnlyList<string> All { get; } =
            Modules.SelectMany(m => Enum.GetValues<PermissionAction>().Select(a => Name(m.Key, a))).ToList();

        // Default permissions of the Editor role (seeded once, the admin can change them afterwards).
        public static IReadOnlyList<string> EditorDefaults { get; } = BuildEditorDefaults();

        // Read-only demo role: View of every module except the ones that expose people's data or account management.
        public static IReadOnlyList<string> DemoDefaults { get; } = BuildDemoDefaults();

        public static string Name(string moduleKey, PermissionAction action) => $"{moduleKey}.{action}";

        public static bool IsValid(string permission) => All.Contains(permission);

        // Permission an API request needs. null = no mapping (denied for non-admins), PanelOnly = any panel user.
        public static string? Required(string apiController, string httpMethod)
        {
            // Image upload needs only panel access; every other Images call is Admin-only (null).
            if (apiController == "Images")
                return string.Equals(httpMethod, "POST", StringComparison.OrdinalIgnoreCase) ? PanelOnly : null;

            var module = Modules.FirstOrDefault(m => m.ApiControllers.Contains(apiController));
            var action = ActionFromHttpMethod(httpMethod);
            if (module is null || action is null) return null;

            // Assigning roles to a user edits that user, it does not create one.
            if (apiController == "RoleAssigns" && action == PermissionAction.Create)
                action = PermissionAction.Edit;

            return Name(module.Key, action.Value);
        }

        public static PermissionAction? ActionFromHttpMethod(string httpMethod) => httpMethod.ToUpperInvariant() switch
        {
            "GET" => PermissionAction.View,
            "POST" => PermissionAction.Create,
            "PUT" => PermissionAction.Edit,
            "DELETE" => PermissionAction.Delete,
            _ => null
        };

        private static List<string> BuildDemoDefaults()
        {
            string[] hidden = ["Users", "Roles", "Comments", "ContactMessages"];
            return Modules.Where(m => !hidden.Contains(m.Key)).Select(m => Name(m.Key, PermissionAction.View)).ToList();
        }

        private static List<string> BuildEditorDefaults()
        {
            string[] full = ["Abouts", "Banners", "Categories", "News", "ProjectCategories", "Projects", "Services", "SocialLinks", "Tags", "TeamMembers", "Testimonials"];
            var list = full.SelectMany(k => Enum.GetValues<PermissionAction>().Select(a => Name(k, a))).ToList();
            list.Add(Name("Comments", PermissionAction.View));
            list.Add(Name("Comments", PermissionAction.Create));
            list.Add(Name("Comments", PermissionAction.Edit));
            list.Add(Name("Comments", PermissionAction.Delete));
            list.Add(Name("ContactMessages", PermissionAction.View));
            return list;
        }
    }
}
