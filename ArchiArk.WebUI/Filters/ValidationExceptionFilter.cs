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
        private const string ControllerViewDataKey = "ControllerViewData";

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var model = context.ActionArguments.Values
                .FirstOrDefault(a => a is not null && a is not string && !a.GetType().IsValueType);

            context.HttpContext.Items[ModelKey] = model;

            // ExceptionContext has no Controller, so the ViewData reference is stored here
            if (context.Controller is Controller controller)
                context.HttpContext.Items[ControllerViewDataKey] = controller.ViewData;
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

            // Carry over the controller's ViewBag/ViewData values (dropdown lists, etc.)
            if (context.HttpContext.Items[ControllerViewDataKey] is ViewDataDictionary controllerViewData)
            {
                foreach (var item in controllerViewData)
                {
                    viewData[item.Key] = item.Value;
                }
            }

            context.Result = new ViewResult { ViewName = actionName, ViewData = viewData };
            context.ExceptionHandled = true;
        }
    }
}