namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Elmah;
    using Extensions;
    using Membership;
    using Models;

    /// <summary>
    /// Maneja errores a través de MVC y además lanza la excepción a ELMAH
    /// http://stackoverflow.com/questions/766610/how-to-get-elmah-to-work-with-asp-net-mvc-handleerror-attribute/779961#779961
    /// </summary>
    public class CustomHandleErrorAttribute : HandleErrorAttribute
    {

        public override void OnException(ExceptionContext context)
        {

            base.OnException(context);


#if DEBUG
            if (context.ExceptionHandled)
            {
                RaiseErrorSignal(context.Exception);
            }
#endif
            

            if (!context.IsChildAction)
            {

                var controller = context.Controller as Controller;
                if (controller == null)
                {
                    return;
                }

                var exception = context.Exception;
                if (exception == null)
                {
                    return;
                }

                // If this is not a UnauthorizedContentException or AuthorizationException error, ignore it.
                if (exception is UnauthorizedContentException)
                {
                    return;
                }

                if (exception is AuthorizationException)
                {
                    return;
                }

                if (exception is ResourceNotFoundException)
                {
                    return;
                }

                if (context.ExceptionHandled)
                {
                    return;
                }

#if DEBUG
                //Para que nos muestre la descripción del error solo en modo debug
                var controllerName = (string)context.RouteData.Values["controller"];
                var actionName = (string)context.RouteData.Values["action"];

                var model = new HandleErrorInfo(context.Exception, controllerName, actionName);

                var result = new ViewResult
                {
                    ViewName = this.View,
                    MasterName = this.Master,
                    ViewData = new ViewDataDictionary<HandleErrorInfo>(model),
                    TempData = controller.TempData
                };


#else
                //Redirige a una pagina de error 500 amigable
                var model = new NotFoundViewModel
                                {PageInfo = new PageInfo {Title = controller.Resource("Core, Error500")}};

                var result = new ViewResult
                {
                    ViewName = "InternalServerError",
                    ViewData = new ViewDataDictionary<NotFoundViewModel>(model),
                    TempData = controller.TempData
                };

#endif
                context.Result = result;
                context.ExceptionHandled = true;
                context.HttpContext.Response.Clear();
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                context.HttpContext.Response.TrySkipIisCustomErrors = true;

#if !DEBUG
                model.Host = context.HttpContext.Server.MachineName;
                model.Error = context.Exception.Message;
                model.TypeError = context.Exception.GetType().Name.ToString();
                model.Code = context.HttpContext.Response.StatusCode;
                model.IdElmah = ErrorLog.GetDefault(HttpContext.Current).Log(new Error(context.Exception, HttpContext.Current));
#endif

            }

        }

        private static void RaiseErrorSignal(Exception e)
        {
            var context = HttpContext.Current;
            ErrorSignal.FromContext(context).Raise(e, context);
        }

    }
}
