using ArchiArk.Business.Options;
using ArchiArk.Business.Permissions;
using ArchiArk.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiArk.Business.Seed
{
    public static class AdminSeeder
    {
        private const string AdminRole = "Admin";
        private const string EditorRole = "Editor";
        // Role of self-registered site visitors: it never gets panel permissions.
        private const string UserRole = "User";

        public static async Task SeedAdminAsync(this IServiceProvider services)
        {
            // Seeding runs once at startup, outside a request, so we open our own scope (UserManager is Scoped).
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var options = provider.GetRequiredService<IConfiguration>()
                .GetSection("SeedAdmin").Get<SeedAdminOptions>();

            // No config (e.g. production) = nothing to seed.
            if (options is null || string.IsNullOrWhiteSpace(options.Email) || string.IsNullOrWhiteSpace(options.Password))
                return;

            var roleManager = provider.GetRequiredService<RoleManager<AppRole>>();
            var userManager = provider.GetRequiredService<UserManager<AppUser>>();

            // Editor is seeded too so it can be assigned from the admin panel right away.
            foreach (var roleName in new[] { AdminRole, EditorRole, UserRole })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new AppRole { Name = roleName });
                    ThrowIfFailed(roleResult, $"{roleName} role");
                }
            }

            await SeedEditorPermissionsAsync(roleManager);

            var user = await userManager.FindByEmailAsync(options.Email);
            if (user is null)
            {
                user = new AppUser
                {
                    FirstName = options.FirstName,
                    LastName = options.LastName,
                    UserName = options.UserName,
                    Email = options.Email
                };
                var userResult = await userManager.CreateAsync(user, options.Password);
                ThrowIfFailed(userResult, "Admin user");
            }

            if (!await userManager.IsInRoleAsync(user, AdminRole))
            {
                var addResult = await userManager.AddToRoleAsync(user, AdminRole);
                ThrowIfFailed(addResult, "Admin role assignment");
            }
        }

        // Editor starts with the default permissions only while it has none; once an admin edits them, they are never overwritten.
        private static async Task SeedEditorPermissionsAsync(RoleManager<AppRole> roleManager)
        {
            var editor = await roleManager.FindByNameAsync(EditorRole);
            if (editor is null) return;

            var existing = await roleManager.GetClaimsAsync(editor);
            if (existing.Any(c => c.Type == PermissionCatalog.RoleClaimType)) return;

            foreach (var permission in PermissionCatalog.EditorDefaults)
            {
                var result = await roleManager.AddClaimAsync(editor, new System.Security.Claims.Claim(PermissionCatalog.RoleClaimType, permission));
                ThrowIfFailed(result, $"Editor permission {permission}");
            }
        }

        // A failed seed should stop the app with a clear reason, not continue without an admin.
        private static void ThrowIfFailed(IdentityResult result, string what)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException($"{what} could not be seeded: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
