namespace Adapting.Core.Web.Extensions
{
    using System.Collections.Specialized;
    using System.Web;
    using System.Web.Routing;

    public static class HttpRequestExtensions
    {
        /// <summary>
        /// De http://thepcspy.com/read/getting_the_real_ip_of_your_users/
        /// </summary>
        /// <param name="request">Objeto request.</param>
        /// <returns>La IP real del usuario saltando proxies</returns>
        public static string RealUserHostAddress(this HttpRequestBase request)
        {
            // Si hay un proxy inverso, es muy probable que establezca esta variable
            var ip = request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            // If there is no proxy, get the standard remote address
            if (string.IsNullOrEmpty(ip) || ip.ToLowerInvariant() == "unknown")
            {
                ip = request.ServerVariables["REMOTE_ADDR"];
            }

            return ip;
        }

        public static string RealUserHostAddress(this HttpRequest request)
        {
            // Si hay un proxy inverso, es muy probable que establezca esta variable
            var ip = request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            // If there is no proxy, get the standard remote address
            if (string.IsNullOrEmpty(ip) || ip.ToLowerInvariant() == "unknown")
            {
                ip = request.ServerVariables["REMOTE_ADDR"];
            }

            return ip;
        }


        public static RouteValueDictionary ToRouteValueDictionary(this HttpRequestBase request)
        {
            var collection = request.QueryString;

            return CreateRouteValueDictionaryFromNamedCollection(collection);
        }

        private static RouteValueDictionary CreateRouteValueDictionaryFromNamedCollection(NameValueCollection collection)
        {
            var dict = new RouteValueDictionary();

            foreach (var key in collection.Keys)
            {
                var keySting = key.ToString();

                dict.Add(keySting, collection.Get(keySting));
            }

            return dict;
        }
    }
}
