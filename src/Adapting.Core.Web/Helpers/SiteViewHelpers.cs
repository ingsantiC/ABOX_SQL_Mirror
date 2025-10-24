namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using Microsoft.Practices.ServiceLocation;
    using Portal;
    using Settings;

    public static class SiteViewHelpers
    {
        private const string MapKey = "SiteViewMap";

        private const string defaultSiteKey = ".default.";

        /// <summary>
        /// Resetea los valores cargados. Util al editar un siteview, para que vuelva a obtener el siteview actual: 
        /// si por ejemplo editamos el tema del siteview actual no veríamos el cambio porque estaría en memoria 
        /// el objeto antes de la edición
        /// </summary>
        public static void ResetSiteView()
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Application.Remove(MapKey);
            }
        }

        public static string GetSiteViewUrl(HttpContextBase context, string domain)
        {
            if (context == null || context.Request.Url == null)
            {
                return string.Empty;
            }

            return GetSiteViewUrl(context.Request.Url, GlobalSettings.Current.SiteViewMode, domain, GlobalSettings.Current.SiteUrl);
        }

        public static SiteView GetSiteViewFromUrl(HttpContextBase context)
        {
            return GetSiteViewFromUrl(context, GlobalSettings.Current.SiteViewMode, GlobalSettings.Current.SiteUrl,
                                      ServiceLocator.Current.GetInstance<ISiteService>());
        }


        public static SiteView GetDefaultSiteView()
        {
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            var siteView = siteService.GetDefaultSiteView();

            return siteView;
        }


        /// <summary>
        /// Obtiene la URL del siteview indicado, según el modo de funcionamiento
        /// BaseUrlHelper.GetBaseUrl es similar a esta función y solo hay q pasarle el httpcontext
        /// </summary>
        /// <param name="url">Url actual desde la que se llama.</param>
        /// <param name="mode">Modo de funcionamiento de los siteviews.</param>
        /// <param name="domain">Dominio configurado en el SiteView.</param>
        /// <param name="baseUrl"></param>
        /// <returns>La url completa al siteview especificado.</returns>
        internal static string GetSiteViewUrl(Uri url, string mode, string domain, string baseUrl)
        {
            if (url == null)
            {
                throw new ArgumentNullException(nameof(url));
            }

            var urlAurhority = url.Authority;

            if (urlAurhority.EndsWith(":80"))
            {
                urlAurhority = urlAurhority.Remove(urlAurhority.Length - 3);
            }

            if (mode == SiteView.PathMode)
            {
                if (string.IsNullOrEmpty(domain))
                {
                    return string.Format("{0}://{1}/", url.Scheme, urlAurhority);
                }

                return string.Format("http://{0}/{1}/", urlAurhority, domain);
            }

            var currentDomain = GetSiteViewKeyFromUrl(url, mode, string.Empty);

            if (string.IsNullOrEmpty(currentDomain))
            {
                if (url.IsDefaultPort)
                {
                    return string.Format("{0}://{1}/", url.Scheme, domain);
                }

                return string.Format("{0}://{1}:{2}/", url.Scheme, domain, url.Port);
            }

            string newDomain;

            if (!string.IsNullOrEmpty(baseUrl))
            {
                if (string.IsNullOrEmpty(domain))
                {
                    newDomain = baseUrl;
                }
                else
                {
                    newDomain = string.Format("{0}.{1}", domain, baseUrl);
                }

                if (!url.IsDefaultPort)
                {
                    newDomain = string.Format("{0}:{1}", newDomain, url.Port);
                }
            }
            else
            {
                newDomain = urlAurhority.Replace(currentDomain, domain);
            }

            return string.Format("{0}://{1}/", url.Scheme, newDomain);
        }

        internal static SiteView GetSiteViewFromUrl(HttpContextBase context, string mode, string baseUrl, ISiteService siteService)
        {
            if (context == null)
            {
                return null;
            }

            SiteView siteView = null;

            var uri = context.Request.Url;

            var domain = GetSiteViewKeyFromUrl(uri, mode, baseUrl);

            if (context.Application == null)
            {
                return siteService.GetDefaultSiteView();
            }
            
            var siteViewMap = context.Application[MapKey] as Dictionary<string, int>;

            domain = string.IsNullOrWhiteSpace(domain) ? defaultSiteKey : domain;

            if (siteViewMap != null)
            {
                if (siteViewMap.ContainsKey(domain))
                {
                    siteView = siteService.GetSiteView(siteViewMap[domain]);
                }
            }

            if (siteView == null && !string.IsNullOrEmpty(domain))
            {
                siteView = siteService.GetSiteViewByDomain(domain);
            }

            if (siteView == null)
            {
                siteView = siteService.GetDefaultSiteView();
            }

            if (siteViewMap == null)
            {
                siteViewMap = new Dictionary<string, int>();
            }

            if (!string.IsNullOrEmpty(domain) && !siteViewMap.ContainsKey(domain))
            {
                siteViewMap.Add(domain, siteView.Id);
            }

            context.Application[MapKey] = siteViewMap;
            
            return siteView;
        }

        internal static string GetSiteViewKeyFromUrl(Uri uri, string mode, string baseUrl)
        {
            string domain = string.Empty;

            if (mode == SiteView.PathMode)
            {
                var currentLocation = uri.AbsolutePath;
                var segments = currentLocation.Split('/');

                if (segments.Length > 1)
                {
                    domain = segments[1];
                }
            }
            else
            {
                if (string.IsNullOrEmpty(baseUrl))
                {
                    var currentDomain = uri.Authority;

                    var domainParts = currentDomain.Split('.');

                    if (domainParts.Length == 1)
                    {
                        return string.Empty;
                    }

                    domain = domainParts[0];
                }
                else
                {
                    var currentDomain = uri.Authority;

                    domain = currentDomain.Replace(baseUrl, string.Empty).TrimEnd('.');
                }
            }

            return domain;
        }
    }
}