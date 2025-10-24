namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Extensions;

    /// <summary>
    /// Basado en: http://weblogs.asp.net/fredriknormen/archive/2007/11/22/asp-net-mvc-framework-handling-exception-by-using-an-attribute.aspx
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class ExceptionHandlerAttribute : FilterAttribute, IExceptionFilter
    {
        public Type ExceptionType { get; set; }


        public ExceptionHandlerAttribute(Type exceptionType)
        {
            this.ExceptionType = exceptionType;
        }
        

        public void OnException(ExceptionContext filterContext)
        {
           if (filterContext.Exception.GetType()==ExceptionType)
           {
               var c = filterContext.Controller as Controller;

               filterContext.Controller.TempData["error"] = c.Resource("Messages, Logout");
               filterContext.Result =
                            new RedirectToRouteResult(
                                new RouteValueDictionary(new { area = "Network", Controller = "Login", Action = "Index" }));
               filterContext.ExceptionHandled = true;
           }
        }
    }
}
