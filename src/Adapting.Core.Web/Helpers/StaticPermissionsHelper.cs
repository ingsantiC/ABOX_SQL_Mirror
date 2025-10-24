namespace Adapting.Core.Web.Helpers
{
    using System.Text;
    using System.Web.Mvc;
    using Membership;
    using Microsoft.Practices.ServiceLocation;

    public static class StaticPermissionsHelper
    {
        public static MvcHtmlString StaticPermissionName(this HtmlHelper helper, StaticPermissionInfo staticPermissionInfo)
        {
            var sb = new StringBuilder();

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var staticPermissionCollection = new StaticPermissionCollection {staticPermissionInfo};

            sb.Append(authorizationService.GetContentPermissionLevel(staticPermissionCollection));
            
            return MvcHtmlString.Create(sb.ToString());
        }
    }
}
