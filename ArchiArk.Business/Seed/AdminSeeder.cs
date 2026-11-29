using ArchiArk.Business.Options;
using ArchiArk.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArchiArk.Business.Seed
{
    public static class AdminSeeder
    {
        private const string AdminRole = "Admin";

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

            if (!await roleManager.RoleExistsAsync(AdminRole))
            {
                var roleResult = await roleManager.CreateAsync(new AppRole { Name = AdminRole });
                ThrowIfFailed(roleResult, "Admin role");
            }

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

        // A failed seed should stop the app with a clear reason, not continue without an admin.
        private static void ThrowIfFailed(IdentityResult result, string what)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException($"{what} could not be seeded: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
