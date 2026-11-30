using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ArchiArk.WebUI.ViewComponents
{
    // Base for public-site components: if the API is down/slow/garbled the section renders with an empty
    // fallback model (the views already hide empty sections) instead of failing the whole page.
    public abstract class SafeViewComponent : ViewComponent
    {
        protected async Task<IViewComponentResult> SafeViewAsync<TModel>(Func<Task<TModel>> load, TModel fallback, string viewName = null)
        {
            var health = HttpContext.RequestServices.GetRequiredService<ApiHealth>();
            // The API already failed earlier in this request: do not wait for another timeout
            if (health.Failed)
                return viewName is null ? View(fallback) : View(viewName, fallback);

            try
            {
                var model = await load();
                return viewName is null ? View(model) : View(viewName, model);
            }
            catch (Exception ex) when (IsApiFailure(ex))
            {
                if (ex is HttpRequestException or TaskCanceledException)
                    health.MarkFailed();
                var logger = HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(GetType().Name);
                logger.LogWarning(ex, "API call failed, rendering fallback for {Component}", GetType().Name);
                return viewName is null ? View(fallback) : View(viewName, fallback);
            }
        }

        private bool IsApiFailure(Exception ex) => ex switch
        {
            // A cancelled request is the visitor leaving, not an API failure
            TaskCanceledException => !HttpContext.RequestAborted.IsCancellationRequested,
            HttpRequestException or JsonException or ApiUnavailableException => true,
            _ => false
        };
    }
}
