namespace Adapting.Core.Web.Controllers
{
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using ActionFilters;
    using Common.Exceptions;
    using Extensions;
    using Microsoft.Practices.ServiceLocation;
    using Network.Web.Models;



    [Localization]
    [SetPermissions]
    [SetMenu]
    [CheckRequiresPermission]
    [HandleResourceNotFound("Error", Order = 1)]
    [HandleUnauthorizedContent(Order = 2)]
    [CustomHandleError(Order = 2)]
    [SetHeader(Order = 4)]
    [SetSeo(Order = 3)]
    [ValidateInput(false)]
    public abstract class BaseController<TModel> : Controller where TModel : IViewModel, new()
    {
        public TModel Model { get; protected set; }

        protected override void HandleUnknownAction(string actionName)
        {
            IController errorController = ServiceLocator.Current.GetInstance<IErrorsController>();

            Response.Clear();
            var routeData = new RouteData();
            routeData.Values["controller"] = "Errors";
            routeData.Values["action"] = "Http404";
            routeData.DataTokens.Add("Area", "Network");


            errorController.Execute(new RequestContext(new HttpContextWrapper(System.Web.HttpContext.Current), routeData));

        }
    }
}