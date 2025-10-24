namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Reflection;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Exceptions;
    using Core.Contents;
    using Extensions;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Portal;

    /// <summary>
    /// Extraído de: http://richarddingwall.name/2008/08/17/strategies-for-resource-based-404-errors-in-aspnet-mvc/
    /// y parte del código de System.Web.Mvc.HandleErrorAttribute
    /// 
    /// Permite manejar una petición a un elemento que no existe como un error 404 en vez de un 500 u otro
    /// error cualquiera.
    /// 
    /// La página que se busca por defecto es "ResourceNotFound.aspx".
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public sealed class HandleResourceNotFoundAttribute : FilterAttribute, IExceptionFilter
    {
        public string View { get; set; }
        public string Master { get; set; }

        public HandleResourceNotFoundAttribute()
        {
            View = "ResourceNotFound";
            Master = string.Empty;
        }

        public HandleResourceNotFoundAttribute(string view)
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
            if (!(exception is ResourceNotFoundException))
            {
                return;
            }



#if DEBUG

            var controllerName = (string)filterContext.RouteData.Values["controller"];
            var actionName = (string)filterContext.RouteData.Values["action"];

            var model = new HandleErrorInfo(filterContext.Exception, controllerName, actionName);

            var result = new ViewResult
            {
                ViewName = this.View,
                MasterName = this.Master,
                ViewData = new ViewDataDictionary<HandleErrorInfo>(model),
                TempData = controller.TempData
            };


#else
            //Redirige a una pagina de error 404 amigable
            var model = new NotFoundViewModel();

            var siteView = SiteViewHelpers.GetSiteViewFromUrl(filterContext.RequestContext.HttpContext);

            if (siteView == null)
            {
                throw new NullReferenceException("No se ha encontrado el SiteView.");
            }


            if (siteView.NotFoundImage == null)
            {
                var contentsService = ServiceLocator.Current.GetInstance<IContentService>();

                var defuaultImgId = new Guid(SiteView.DefaultNotFoundImage);

                model.ErrorImage = contentsService.GetFile(defuaultImgId);
            }
            else
            {
                model.ErrorImage = siteView.NotFoundImage;
            }

            model.PageInfo = new PageInfo() { Title = controller.Resource("Core, Http404") };

            var result = new ViewResult
            {
                ViewName = "NotFound",
                ViewData = new ViewDataDictionary<NotFoundViewModel>(model),
                TempData = controller.TempData
            };
#endif

            filterContext.Result = result;
            filterContext.ExceptionHandled = true;
            filterContext.HttpContext.Response.Clear();
            filterContext.HttpContext.Response.StatusCode = 404;
            filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
        }
    }
}
