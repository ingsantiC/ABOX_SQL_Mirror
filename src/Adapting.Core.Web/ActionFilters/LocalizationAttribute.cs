namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Helpers;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using Settings;

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class LocalizationAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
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