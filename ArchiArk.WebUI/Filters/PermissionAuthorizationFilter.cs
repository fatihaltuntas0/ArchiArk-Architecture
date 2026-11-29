using ArchiArk.WebUI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ArchiArk.WebUI.Filters
{
    // Secure by default: the permission an action needs comes from controller + action name (see PermissionCatalog.Required).
    // An action without a mapping is denied for everyone except Admin; [AllowAnonymous] stays public.
    public class PermissionAuthorizationFilter : IAsyncAuthorizationFilter
    {
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
                return Task.CompletedTask;

            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Result = new ChallengeResult();
                return Task.CompletedTask;
            }

            if (user.IsInRole(ClaimsPrincipalExtensions.AdminRole))
                return Task.CompletedTask;

            var route = context.RouteData.Values;
            var controller = route["controller"]?.ToString() ?? string.Empty;
            var action = route["action"]?.ToString() ?? string.Empty;
            var required = PermissionCatalog.Required(controller, action, context.HttpContext.Request.Method);

            var allowed = required switch
            {
                null => false,
                PermissionCatalog.PanelOnly => user.CanAnything(),
                _ => user.Can(required)
            };

            if (!allowed)
                context.Result = new ForbidResult();

            return Task.CompletedTask;
        }
    }
}
