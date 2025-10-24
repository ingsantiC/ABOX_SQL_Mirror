namespace Adapting.Core.Web.Helpers
{
    using System.Web;

    public static class BaseUrlHelper
    {        
        public static string GetBaseUrl(HttpContextBase httpContext)
        {
            var url = string.Empty;

            if (httpContext.Request.Url != null)
            {
                var applicationPath = "/";
                if (httpContext.Request.ApplicationPath != null && !httpContext.Request.ApplicationPath.EndsWith("/"))
                {
                    applicationPath = httpContext.Request.ApplicationPath + "/";
                }

                url = string.Format("{0}://{1}{2}", httpContext.Request.Url.Scheme, httpContext.Request.Url.Authority, applicationPath);
            }

            return url;
        }

        public static string GetBaseUrl(HttpContext httpContext)
        {
            var applicationPath = "/";
            if (httpContext.Request.ApplicationPath != null && !httpContext.Request.ApplicationPath.EndsWith("/"))
            {
                applicationPath = httpContext.Request.ApplicationPath + "/";
            }

            return string.Format("{0}://{1}{2}", httpContext.Request.Url.Scheme, httpContext.Request.Url.Authority, applicationPath);            
        }
    }
}
