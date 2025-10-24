namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Reflection;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Common.Util;
    using Membership;
    using Models;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class HandleUnauthorizedContentAttribute : FilterAttribute, IExceptionFilter
    {
        public string View { get; set; }
        public string Master { get; set; }

        private const string ErrorMessage = "No tiene permiso para acceder a este contenido. Cambie de usuario o consulte con el administrador.";

        public HandleUnauthorizedContentAttribute()
        {
            View = "AuthorizationDenied";
            Master = string.Empty;
        }

        public HandleUnauthorizedContentAttribute(string view)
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

            // If this is not a UnauthorizedContentException or AuthorizationException error, ignore it.
            if (!(exception is UnauthorizedContentException) && !(exception is AuthorizationException))
            {
                return;
            }

            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new HttpUnauthorizedResult();
                filterContext.ExceptionHandled = true;
                filterContext.HttpContext.Response.Clear();
                filterContext.HttpContext.Response.StatusCode = 403;
                filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                return;
            }

            var model = new BaseViewModel
                            {
                                PageInfo = new PageInfo()
                            };
            
            var result = new ViewResult
                             {
                                 ViewName = this.View,
                                 MasterName = this.Master,
                                 ViewData = new ViewDataDictionary<BaseViewModel>(model),
                                 TempData = controller.TempData
                             };

            result.TempData[MessageType.Error] = ErrorMessage;

            if (!string.IsNullOrEmpty(exception.Message))
            {
                result.TempData[MessageType.Error] = exception.Message;
            }


            filterContext.Result = result;
            filterContext.ExceptionHandled = true;
            filterContext.HttpContext.Response.Clear();
            filterContext.HttpContext.Response.StatusCode = 403;
            filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
        }
    }
}
