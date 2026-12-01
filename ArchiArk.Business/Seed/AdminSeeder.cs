using ArchiArk.Business.Options;
using ArchiArk.Business.Permissions;
using ArchiArk.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ArchiArk.Business.Seed
{
    public static class AdminSeeder
    {
        private const string AdminRole = "Admin";
        private const string EditorRole = "Editor";
        // Role of self-registered site visitors: it never gets panel permissions.
        private const string UserRole = "User";
        // Read-only role for the optional demo account; its permissions come from PermissionCatalog.DemoDefaults.
        private const string DemoRole = "Demo";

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

            await SeedDefaultPermissionsAsync(roleManager, EditorRole, PermissionCatalog.EditorDefaults);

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

        // A role starts with its default permissions only while it has none; once an admin edits them, they are never overwritten.
        private static async Task SeedDefaultPermissionsAsync(RoleManager<AppRole> roleManager, string roleName, IEnumerable<string> defaults)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role is null) return;

            var existing = await roleManager.GetClaimsAsync(role);
            if (existing.Any(c => c.Type == PermissionCatalog.RoleClaimType)) return;

            foreach (var permission in defaults)
            {
                var result = await roleManager.AddClaimAsync(role, new System.Security.Claims.Claim(PermissionCatalog.RoleClaimType, permission));
                ThrowIfFailed(result, $"{roleName} permission {permission}");
            }
        }

        // Optional: only when the "SeedDemo" section is configured (env SeedDemo__Email / SeedDemo__Password). Idempotent; an
        // existing account's password is never reset. The Demo role has View permissions only and its users cannot change the password.
        // The demo account is optional, so a bad config (e.g. a password that breaks the Identity rules) must NOT stop the app:
        // the failure is logged and the site starts without the demo account. (The admin seed, by contrast, stops the app on purpose.)
        public static async Task SeedDemoAsync(this IServiceProvider services)
        {
            try
            {
                await SeedDemoCoreAsync(services);
            }
            catch (InvalidOperationException ex)
            {
                var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AdminSeeder));
                logger.LogError(ex, "The demo account could not be created; the application continues without it.");
            }
        }

        private static async Task SeedDemoCoreAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var options = provider.GetRequiredService<IConfiguration>()
                .GetSection("SeedDemo").Get<SeedDemoOptions>();

            if (options is null || string.IsNullOrWhiteSpace(options.Email) || string.IsNullOrWhiteSpace(options.Password))
                return;

            var roleManager = provider.GetRequiredService<RoleManager<AppRole>>();
            var userManager = provider.GetRequiredService<UserManager<AppUser>>();

            if (!await roleManager.RoleExistsAsync(DemoRole))
            {
                var roleResult = await roleManager.CreateAsync(new AppRole { Name = DemoRole });
                ThrowIfFailed(roleResult, $"{DemoRole} role");
            }

            await SeedDefaultPermissionsAsync(roleManager, DemoRole, PermissionCatalog.DemoDefaults);

            var user = await userManager.FindByEmailAsync(options.Email);
            if (user is null)
            {
                user = new AppUser
                {
                    FirstName = options.FirstName,
                    LastName = options.LastName,
                    UserName = string.IsNullOrWhiteSpace(options.UserName) ? options.Email : options.UserName,
                    Email = options.Email
                };
                var userResult = await userManager.CreateAsync(user, options.Password);
                ThrowIfFailed(userResult, "Demo user");
            }

            if (!await userManager.IsInRoleAsync(user, DemoRole))
            {
                var addResult = await userManager.AddToRoleAsync(user, DemoRole);
                ThrowIfFailed(addResult, "Demo role assignment");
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
