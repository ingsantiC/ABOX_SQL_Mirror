namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Reflection;
    using System.Web.Mvc;
    using Common.Exceptions;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public sealed class HandlerSerializerNotFoundAttribute : FilterAttribute, IExceptionFilter
    {
        public string View { get; set; }
        public string Master { get; set; }

        public HandlerSerializerNotFoundAttribute()
        {
            View = "SerializerNotFound";
            Master = string.Empty;
        }

        public HandlerSerializerNotFoundAttribute(string view)
        {
            View = view;
            Master = string.Empty;
        }

        public void OnException(ExceptionContext filterContext)
        {
            var controller = filterContext.Controller as Controller;
            if (controller == null || filterContext.ExceptionHandled)
            {
                return;
            }

            var exception = filterContext.Exception;
            if (exception == null)
            {
                return;
            }

            // Action method exceptions will be wrapped in a
            // TargetInvocationException since they're invoked using 
            // reflection, so we have to unwrap it.
            if (exception is TargetInvocationException)
            {
                exception = exception.InnerException;
            }

            // If this is not a ResourceNotFoundException error, ignore it.
            if (!(exception is SerializerNotFoundException))
            {
                return;
            }

            var controllerName = (string) filterContext.RouteData.Values["controller"];
            var actionName = (string) filterContext.RouteData.Values["action"];

            var model = new HandleErrorInfo(filterContext.Exception, controllerName, actionName);

            var result = new ViewResult
                             {
                                 ViewName = this.View,
                                 MasterName = this.Master,
                                 ViewData = new ViewDataDictionary<HandleErrorInfo>(model),
                                 TempData = controller.TempData
                             };


            filterContext.Result = result;
            filterContext.ExceptionHandled = true;
            filterContext.HttpContext.Response.Clear();
            filterContext.HttpContext.Response.StatusCode = 404;
            filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
        }
    }
}
