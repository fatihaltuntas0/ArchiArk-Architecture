using ArchiArk.WebUI.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace ArchiArk.WebUI.Filters
{
    public class ValidationExceptionFilter : IActionFilter, IExceptionFilter
    {
        private const string ModelKey = "PostedModel";

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var model = context.ActionArguments.Values
                .FirstOrDefault(a => a is not null && a is not string && !a.GetType().IsValueType);

            context.HttpContext.Items[ModelKey] = model;
        }

        public void OnActionExecuted(ActionExecutedContext context) { }

        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not ApiValidationException validationException)
                return;

            foreach (var error in validationException.Errors)
            {
                context.ModelState.AddModelError(error.PropertyName ?? string.Empty, error.ErrorMessage);
            }

            var actionName = context.RouteData.Values["action"]!.ToString();
            var model = context.HttpContext.Items[ModelKey];

            var viewData = new ViewDataDictionary(
                context.HttpContext.RequestServices.GetRequiredService<IModelMetadataProvider>(),
                context.ModelState)
            {
                Model = model
            };

            context.Result = new ViewResult { ViewName = actionName, ViewData = viewData };
            context.ExceptionHandled = true;
        }
    }
}