namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Common.NH;
    using Common.Util;
    using Elmah;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Portal;
    using Settings;

    public class FriendlyUrlRouteHandler : MvcRouteHandler
    {
        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }


        protected override System.Web.IHttpHandler GetHttpHandler(System.Web.Routing.RequestContext requestContext)
        {
            
            var friendlyUrl = (string)requestContext.RouteData.Values["FriendlyUrl"];
            
            try
            {
                DbSession.OpenDbSession();

                var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

              


                InicializeCulture(requestContext);

                var culture = Thread.CurrentThread.CurrentUICulture;

                FriendlyRoute route;

                route = siteService.GetRoute(friendlyUrl, culture.Name) ?? siteService.GetRoute(friendlyUrl);

                if (route == null)
                {
                    //Si no existe al ruta enviamos al controlador de errores
                    requestContext.RouteData.Values["controller"] = "Errors";
                    requestContext.RouteData.Values["action"] = "Http404";
                    requestContext.RouteData.Values["url"] = friendlyUrl;

                    requestContext.RouteData.DataTokens.Add("Area", "Network");

                    return new MvcHandler(requestContext);
                }


                requestContext.RouteData.Values["controller"] = route.Controller;
                requestContext.RouteData.Values["action"] = route.Action;
                requestContext.RouteData.Values["area"] = route.Area;

                if (route.Content != null)
                {
                    //Si es el render de una página.
                    requestContext.RouteData.Values["id"] = route.Content.Id;
                }


                requestContext.RouteData.DataTokens.Add("Area", route.Area);

                if (!string.IsNullOrEmpty(route.RouteValues))
                {
                    var routeParameters = StringExtensions.SplitParams(route.RouteValues);

                    foreach (var parameter in routeParameters)
                    {
                        requestContext.RouteData.Values[parameter.Key] = parameter.Value;
                    }

                }

                dbSession.CloseDbSession();

                return new MvcHandler(requestContext);
            }
            catch (Exception e)
            {

                //Si no existe al ruta enviamos al controlador de errores
                requestContext.RouteData.Values["controller"] = "Errors";
                requestContext.RouteData.Values["action"] = "General";
                requestContext.RouteData.Values["url"] = friendlyUrl;

                requestContext.RouteData.DataTokens.Add("Area", "Network");

                var context = HttpContext.Current;
                ErrorSignal.FromContext(context).Raise(e, context);

                return new MvcHandler(requestContext);
            }

        }

        private void InicializeCulture(System.Web.Routing.RequestContext context)
        {
            var container = ServiceLocator.Current.GetInstance<ICookieContainer>();

            var urlCulture = string.Empty;
            var lang = context.RouteData.Values["lang"];

            if (lang != null)
            {
                urlCulture = lang.ToString();
            }

            var userCulture = LocalizationHelpers.GetUserCulture(context.HttpContext);

            LocalizationHelpers.InitializeCulture(container, urlCulture, userCulture);
        }
    }
}
