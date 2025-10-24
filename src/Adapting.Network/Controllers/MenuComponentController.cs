namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Web.Mvc;
    using Core.Application;
    using Core.Portal;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Common.Attributes;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Models.Portal;
    using System.Linq;

    [Area("Components")]
    [IsProtected]
    public class MenuComponentController : CommonController<MenuComponentViewModel>
    {
        private readonly ISiteService siteService;
        private readonly IConfigurationService configurationService;

        public MenuComponentController(ISiteService siteService, IConfigurationService configurationService)
        {
            this.siteService = siteService;
            this.configurationService = configurationService;
        }

        [RequiresPermission("")]
        public ActionResult ShowLeftMenu()
        {
            var siteView = HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);

            if (siteView == null)
            {
                throw new NullReferenceException("No se ha encontrado el SiteView.");
            }

            var settings = CoreSettings.Current;

            // Si el menucode existe en el siteview se usa, sino se actualiza
            var currentMenuCode = settings.MenuCode;

            var menu = (from m in siteView.Menus
                    where m.Code == currentMenuCode
                    select m).FirstOrDefault();
                    
            var menuModule = menu != null ? menu.ModuleName : "Core";            

            // TODO :: Replantear comprobación por módulo o simplemente por SiteView y Menú 
            bool hasPermission = false;

            var allowedModules = this.HttpContext.Session["Modules"] ?? settings.AllowedModules;

            if (allowedModules != null && allowedModules.ToString().Contains(menuModule))
            {
                hasPermission = true;
            }

            if (hasPermission)
            {
                Model.Item = menu;  
            }

            return View("MenuComponent", Model);
        }
    }
}
