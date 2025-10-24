namespace Adapting.Core.Web.Helpers
{
    using System.Globalization;
    using System.Security.Policy;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Extensions;
    using Microsoft.Practices.ServiceLocation;
    using Settings;

    public static class ContentCollectorHelper
    {
        private const string CollectorName = "ContentsCollector";

        /// <summary>
        /// LLamada para dibujar el selector de contenidos en el caso de que exista.
        /// </summary>
        /// <returns></returns>
        public static string DrawContentsCollector(this HtmlHelper helper)
        {
            var sessionContainer = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var contentsCollector = sessionContainer.GetValue<ContentsCollector>(CollectorName);

            if (contentsCollector == null) return string.Empty;
            

            var sb = new StringBuilder();

            var baseUrl = BaseUrlHelper.GetBaseUrl(HttpContext.Current);

            // El contentsCollector no hace bien el load si está el puerto en la url
            var indexOfPort = baseUrl.LastIndexOf(':');
            if (indexOfPort > 8) // Los primeros dos puntos son los del protocolo...
            {
                baseUrl = baseUrl.Remove(indexOfPort, HttpContext.Current.Request.Url.Port.ToString(CultureInfo.InvariantCulture).Length + 1);
            }            

            var contentsCollectorUrl = string.Format("{0}Core/ContentsCollector/Show?targetUrl={1}", baseUrl, HttpContext.Current.Request.RawUrl);

            sb.AppendFormat("$(\"#contentscollector\").load('{0}', ", contentsCollectorUrl);

            sb.Append("function (data) {    $(data).fadeIn(); });");                        
            
            return sb.ToString();
        }
    }
}
