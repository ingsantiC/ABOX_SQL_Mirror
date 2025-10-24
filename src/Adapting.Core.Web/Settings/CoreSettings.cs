namespace Adapting.Core.Web.Settings
{
    using System;
    using Application;
    using Microsoft.Practices.ServiceLocation;

    public class CoreSettings : ICoreSettings
    {
        private const string Section = "Network";

        private readonly ICookieContainer cookieContainer;
        private readonly ISessionContainer sessionContainer;
        private readonly IConfigurationService configurationService;

        public static ICoreSettings Current
        {
            get
            {
                return ServiceLocator.Current.GetInstance<ICoreSettings>();
            }
        }

        public CoreSettings(ICookieContainer cookieContainer, ISessionContainer sessionContainer, IConfigurationService configurationService)
        {
            this.cookieContainer = cookieContainer;
            this.sessionContainer = sessionContainer;
            this.configurationService = configurationService;
        }

        public string Culture
        {
            get { return cookieContainer.GetValue("Culture") ?? string.Empty; }
            set { cookieContainer.SetValue("Culture", value, DateTime.Now.AddDays(10)); }
        }

        public string FileCategoryCodeGenerator { get; set; }

        public string DownloadsCodeGenerator { get; set; }

        public Guid[] MenuConfig
        {
            get { return cookieContainer.GetValue<Guid[]>("MenuConfig") ?? new Guid[0]; }
            set { cookieContainer.SetValue("MenuConfig", value, DateTime.Now.AddDays(10)); }
        }

        public string MenuCode
        {
            get { return sessionContainer.GetValue("MenuCode") ?? string.Empty; }
            set { sessionContainer.SetValue("MenuCode", value); }
        }

        public string ProductConfig
        {
            get { return cookieContainer.GetValue<string>("ProductConfig") ?? string.Empty; }
            set { cookieContainer.SetValue("ProductConfig", value, DateTime.Now.AddDays(10)); }
        }

        // TODO :: Esta información se obtiene de las rutas, no de aquí
        public string CurrentSiteViewName
        {
            get { return sessionContainer.GetValue("currentSiteView"); }
            set { sessionContainer.SetValue("currentSiteView", value); }
        }

        public string CurrentTheme
        {
            get { return sessionContainer.GetValue("currentTheme"); }
            set { sessionContainer.SetValue("currentTheme", value); }
        }

        /// <summary>
        /// Módulos a los que tiene acceso el usuario actual
        /// </summary>
        public string AllowedModules
        {
            get { return sessionContainer.GetValue("Modules"); }
            set { sessionContainer.SetValue("Modules", value); }
        }

        public void UpdateSettings()
        {
            // TODO :: Debería funcionar como el resto
            this.FileCategoryCodeGenerator = this.configurationService.GetStringValue("Network", "FileCategoryCodeGenerator");
            this.DownloadsCodeGenerator = this.configurationService.GetStringValue("Network", "DownloadsCodeGenerator");
        }
    }
}
