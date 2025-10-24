namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Web.Mvc;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Portal;
    using Settings;
    using Extensions;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SetHeaderAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);

            // MVC2 Feature
            if (context.IsChildAction)
            {
                return;
            }

            var model = context.Controller.ViewData.Model as BaseViewModel;

            if (model == null)
            {
                return;
            }

            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            // El ProductName debe ser el Modulo en el que está el controlador
            var assemblyName = context.Controller.GetType().Assembly.GetName().Name;

            var productName = assemblyName.Substring(assemblyName.LastIndexOf('.') + 1);

            // Obtención del nombre del código del menú (para que coincida el primer elemento)
            var productHome = string.Empty;

            var area = "Core";

            if (session.HasValue("menuCode"))
            {
                // A veces, si se cambian los códigos del menú, puede que sea nulo... fallamos silenciosamente
                var menu = siteService.GetMenu(session.GetValue("menuCode")) ?? siteService.GetMainMenu();

                if (menu != null)
                {
                    productHome = menu.DefaultRoute;

                    area = menu.ModuleName;
                }
            }

            // Obtención de la acción y el controlador actuales
            var controller = (Controller) context.Controller;

            var controllerName = context.RouteData.GetRequiredString("controller");
            var actionName = context.RouteData.GetRequiredString("action");

            if (model.PageInfo == null)
            {
                model.PageInfo = new PageInfo
                                     {
                                         Title =
                                             !string.IsNullOrEmpty(productHome)
                                                 ? controller.S(actionName, productName)
                                                 : controller.S(actionName)
                                     };

            }

            model.PageInfo.Home = !string.IsNullOrEmpty(productHome)
                                      ? new ListAction(productHome.Split('/')[0], productHome.Split('/')[1], new {area = area})
                                      : new ListAction("Home", "Index", new {area = area});
            
            
            if (/*string.IsNullOrEmpty(model.PageInfo.Header) && */!model.PageInfo.HeaderActive)
            {
                model.PageInfo.Header = PageInfo.GetPageValues(PageInfo.HeaderPageKey);
            }

            if (/*string.IsNullOrEmpty(model.PageInfo.SubHeader) && */!model.PageInfo.SubHeaderActive)
            {
                model.PageInfo.SubHeader = PageInfo.GetPageValues(PageInfo.SubHeaderPageKey);
            }

            if (string.IsNullOrEmpty(model.PageInfo.EntityLogo))
            {
                model.PageInfo.EntityLogo = PageInfo.GetPageValues(PageInfo.EntityLogoPageKey);
            }
        }
    }
}