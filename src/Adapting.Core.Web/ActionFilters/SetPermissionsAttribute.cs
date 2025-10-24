namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Text;
    using System.Web.Mvc;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using Settings;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SetPermissionsAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.IsChildAction)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                var container = ServiceLocator.Current.GetInstance<ISessionContainer>();

                context.Controller.ViewData["permissions"] =
                    authorizationService.GetPermissions(context.HttpContext.User);

                if (!container.HasValue(SettingKeys.AvailableModules))
                {
                    var modules = authorizationService.GetAllowedModulesByUser(context.HttpContext.User);

                    var moduleNames = new StringBuilder();

                    foreach (var m in modules)
                    {
                        moduleNames.AppendFormat("{0},", m);
                    }

                    container.SetValue(SettingKeys.AvailableModules, moduleNames.ToString());
                }
            }
        }
    }
}