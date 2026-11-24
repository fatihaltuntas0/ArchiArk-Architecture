using Microsoft.AspNetCore.Authorization;

namespace ArchiArk.API.Security
{
    // TEMPORARY (development only): marks every pending authorization requirement as succeeded.
    // This effectively disables [Authorize], [Authorize(Roles = "Admin")] and the global AuthorizeFilter.
    // Registered in Program.cs only when the environment is Development and "DisableAuthorization" is true.
    public class DevAllowAllAuthorizationHandler : IAuthorizationHandler
    {
        public Task HandleAsync(AuthorizationHandlerContext context)
        {
            foreach (var requirement in context.PendingRequirements.ToList())
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
