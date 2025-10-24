namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Threading;
    using System.Web;

    using Adapting.Core.Portal;

    using Membership;
    using Settings;

    /// <summary>
    /// Helper para facilitar la localización.
    /// </summary>
    public static class LocalizationHelpers
    {
        public static string GetUserCulture(HttpContextBase context)
        {
            string userCulture = string.Empty;

            if (context.Request.IsAuthenticated)
            {
                var appUser = context.User.Identity as UserIdentity;

                if (appUser != null)
                {
                    userCulture = appUser.DefaultLanguage ?? string.Empty;
                }
            }
            else
            {
                // Si no esta autenticado cargamos el idioma del navegador si está en el siteView
                var browserLanguages = context.Request.UserLanguages;

                var currentSiteView = HttpContext.Current.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(context);

                var siteViewLanguages = from l in currentSiteView.Languages.Split(',') select l.ToLowerInvariant();

                if (browserLanguages != null)
                {
                    // Buscamos si algún idioma del navegador coincide con un idioma del siteview
                    foreach (var browserLanguage in browserLanguages)
                    {
                        var language = browserLanguage.ToLower();

                        if (language.Contains(";"))
                        {
                            language = language.Substring(0, language.IndexOf(';'));
                        }
                       
                        if (siteViewLanguages.Contains(language))
                        {
                            userCulture = language;
                            break;
                        }
                    }
                }

                // Si aun no hay nada, se coge el idioma por defecto
                if (string.IsNullOrEmpty(userCulture))
                {
                    userCulture = currentSiteView.DefaultLanguage;

                }
            }

            return userCulture;
        }
    

        /// <summary>
        /// Inicializa el idioma en el hilo actual. Si existe un idioma seleccionado en la cookie,
        /// inicializa ese idioma, si no crea la cookie con el idioma del navegador.
        /// Prioridades:
        /// 1. Especificado en URL.
        /// 2. Hay una cookie con el idioma.
        /// 3. El usuario tiene un idioma especificado.
        /// </summary>
        /// <param name="container">Cookies actuales.</param>
        /// <param name="urlCulture">Idioma pasado en la url actual, si lo hay.</param>
        /// <param name="userCulture">Idioma que tiene configurado el usuario actual.</param>
        public static void InitializeCulture(ICookieContainer container, string urlCulture, string userCulture)
        {
            CultureInfo currentCulture;

            if (!string.IsNullOrEmpty(urlCulture))
            {
                currentCulture = new CultureInfo(urlCulture);
            }
            else if (container.Exist(SettingKeys.Culture) && !string.IsNullOrEmpty(container.GetValue(SettingKeys.Culture)))
            {
                currentCulture = new CultureInfo(container.GetValue(SettingKeys.Culture));
            }
            else if (!string.IsNullOrEmpty(userCulture))
            {
                currentCulture = new CultureInfo(userCulture);
            }
            else
            {
                currentCulture = Thread.CurrentThread.CurrentUICulture;
            }

            SetCulture(currentCulture);

            container.SetValue(SettingKeys.Culture, currentCulture.Name, DateTime.Now.AddDays(10));
        }

        /// <summary>
        /// Configura el idioma del hilo actual. 
        /// </summary>
        /// <param name="cultureInfo">CultureInfo a establecer</param>
        public static void SetCulture(CultureInfo cultureInfo)
        {
            if (!cultureInfo.IsNeutralCulture)
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
            }

            Thread.CurrentThread.CurrentUICulture = cultureInfo;
        }

        public static CultureInfo GetCulture(ICookieContainer container)
        {
            if (container == null)
            {
                throw new ArgumentNullException(nameof(container));
            }

            var cultureName = container.GetValue(SettingKeys.Culture);

            if (cultureName!=null)
            {
                return CultureInfo.CreateSpecificCulture(cultureName);
            }
            return CultureInfo.InvariantCulture;
        }
    }
}