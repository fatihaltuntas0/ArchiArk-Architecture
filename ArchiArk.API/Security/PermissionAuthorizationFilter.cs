using ArchiArk.Business.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ArchiArk.API.Security
{
    // Secure by default: the permission an action needs comes from controller name + HTTP method (see PermissionCatalog.Required).
    // An action without a mapping is denied for everyone except Admin; [AllowAnonymous] stays public.
    public class PermissionAuthorizationFilter : IAsyncAuthorizationFilter
    {
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var metadata = context.ActionDescriptor.EndpointMetadata;
            var user = context.HttpContext.User;

            // Any logged-in user may call it; checked before [AllowAnonymous] so a class-level AllowAnonymous cannot open it to everyone.
            if (metadata.OfType<AuthenticatedOnlyAttribute>().Any())
            {
                if (user.Identity?.IsAuthenticated != true)
                    context.Result = new ChallengeResult();
                return Task.CompletedTask;
            }

            if (metadata.OfType<IAllowAnonymous>().Any())
                return Task.CompletedTask;

            // Not logged in: never let such a request through here.
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Result = new ChallengeResult();
                return Task.CompletedTask;
            }

            // Admin bypasses every check.
            if (user.IsInRole(AppRoles.Admin))
                return Task.CompletedTask;

            var controller = (context.ActionDescriptor as ControllerActionDescriptor)?.ControllerName ?? string.Empty;
            var required = PermissionCatalog.Required(controller, context.HttpContext.Request.Method);

            var granted = user.FindFirst(PermissionCatalog.ClaimType)?.Value ?? string.Empty;
            var permissions = granted.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var allowed = required switch
            {
                null => false,
                PermissionCatalog.PanelOnly => permissions.Length > 0,
                _ => permissions.Contains(required)
            };

            if (!allowed)
                context.Result = new ForbidResult();

            return Task.CompletedTask;
        }
    }
}
