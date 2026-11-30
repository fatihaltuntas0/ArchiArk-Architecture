using ArchiArk.WebUI.Exceptions;
using ArchiArk.WebUI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Text.Json;

namespace ArchiArk.WebUI.Filters
{
    // Public controllers only ([ServiceFilter]): API outages become the public error page with 503.
    // ApiValidationException and every other exception are left alone.
    public class PublicApiFailureFilter(ILogger<PublicApiFailureFilter> logger, ApiHealth health) : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var ex = context.Exception;
            var isApiFailure = ex switch
            {
                TaskCanceledException => !context.HttpContext.RequestAborted.IsCancellationRequested,
                HttpRequestException or JsonException or ApiUnavailableException => true,
                _ => false
            };
            if (!isApiFailure) return;

            // The error page's layout (navbar/footer) must fail fast instead of waiting for another timeout
            if (ex is HttpRequestException or TaskCanceledException)
                health.MarkFailed();

            logger.LogWarning("API unavailable on {Path} ({Type}: {Message}), showing the public error page", context.HttpContext.Request.Path, ex.GetType().Name, ex.Message);

            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState);
            viewData["Code"] = 503;
            var view = new ViewResult
            {
                ViewName = "~/Views/Shared/PublicError.cshtml",
                StatusCode = StatusCodes.Status503ServiceUnavailable,
                ViewData = viewData
            };
            context.Result = view;
            context.ExceptionHandled = true;
        }
    }
}
