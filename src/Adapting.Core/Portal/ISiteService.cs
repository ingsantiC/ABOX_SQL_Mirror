namespace Adapting.Core.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using System.Drawing;
    using Common.Culture;
    using Common.Interfaces;
    using Contents;
    using Interfaces;
    using Membership;

    public interface ISiteService : IService
    {
        Menu GetMenu(int id);
        Menu GetMenu(string code);
        Menu GetMenu(MenuEntry entry);
        Menu GetMainMenu();
        Menu SaveMenu(Menu menu);
        Menu UpdateMenu(Menu menu);
        void DeleteMenu(Menu menu);
        void DeleteMenu(int id);
        int GetMaxMenuPosition(SiteView siteView);
        Menu CreateAndSaveMenuCopy(Menu menu);
        
        IQueryable<Menu> GetMenus();
        IQueryable<Menu> FindAllMenus();
        IQueryable<Menu> GetMenusBySiteView(SiteView siteView);
        IQueryable<Menu> FindMenusByStaticContent(StaticContent staticContent);

        Menu GetPreviousMenu(Menu menu);
        Menu GetNextMenu(Menu menu);
        Menu GetLastMenu(Menu menu);
        void ChangeMenuPositions(Menu menu1, Menu menu2);

        MenuEntry GetMenuEntry(Guid id);
        MenuEntry GetMenuEntry(string code);
        MenuEntry SaveMenuEntry(MenuEntry menuEntry);
        MenuEntry UpdateMenuEntry(MenuEntry menuEntry);

        void DeleteMenuEntry(MenuEntry menuEntry);
        void DeleteMenuEntry(Guid id);

        IList<MenuEntry> FindAllMenuEntries();
        IList<MenuEntry> FindAllMenuEntriesByParent(MenuEntry parent);
        IQueryable<MenuEntry> FindMenuEntriesByStaticContent(StaticContent staticContent);

        SiteView GetSiteView(int id);
        SiteView GetSiteView(Menu menu);
        SiteView GetSiteViewByDomain(string domain);
        SiteView GetDefaultSiteView();
        SiteView SaveSiteView(SiteView siteView);
        SiteView UpdateSiteView(SiteView siteView);
        SiteView GetSiteViewByName(string search);
        SiteView CreateAndSaveSiteViewCopy(SiteView siteView);
        void DeleteSiteView(SiteView siteView);
        void DeleteSiteView(int id);
        IList<SiteView> FindAllSiteViews();
        IList<SiteView> FindSiteViewByName(string search);
        IList<SiteView> FindSiteViewByRole(Role role);
        SiteView GetCurrentSiteView();

        /// <summary>
        /// Guarda las urls amigables relacionadas a una entidad
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        IList<FriendlyRoute> SaveFriendlyUrls<T>(T entity) where T : IHasFriendlyUrl;


        /// <summary>
        /// Borra las rutas amigables relacionadas a un contenido estático
        /// </summary>
        /// <param name="content">Contenido del que se van a borrar las rutas amigables</param>
        void DeleteFriendlyUrls(StaticContent content);

        /// <summary>
        /// Borra las rutas amigables a un determinado contenido estático
        /// </summary>
        /// <param name="menu">Menú del que se quiera borra las rutas amigables</param>
        void DeleteFriendlyUrls(MenuEntry menu);

        /// <summary>
        /// Valida las urls amigables relacionadas a una entidad
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="urls"></param>
        /// <param name="isValid"></param>
        /// <returns></returns>
        IEnumerable<string> ValidateFriendlyUrls<T>(T entity, CultureString urls, out bool isValid) where T : IHasFriendlyUrl;

        FriendlyRoute GetRoute(string url, string culture);

        /// <summary>
        /// Obtiene la instancia de la ruta amigable que corresponde a la url.
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        FriendlyRoute GetRoute(string url);

        /// <summary>
        /// Obtiene todas las rutas amigables de un contenido
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        IList<FriendlyRoute> GetFriendlyRoutes(StaticContent content);
        /// <summary>
        /// Obtiene todas las rutas amigables de una entrada de menú
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        IList<FriendlyRoute> GetFriendlyRoutes(MenuEntry entry);
        /// <summary>
        /// Devuelve la posición más alta de las hijas. 
        /// Al dar de alta una entrada de menú se le asociará como posición el resultado de esta función + 1
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        int GetMaxMenuEntryPosition(MenuEntry parent);

        /// <summary>
        /// A partir de una entrada padre, devuelve la entrada de menú según la posición indicada
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        MenuEntry GetMenuEntryByPosition(MenuEntry parent, int position);

        Menu GetFirstModuleMenu(string moduleName);

        MetaTagListElement GetListElement(int id);

        /// <summary>
        /// Indica si la url actual es una url amigable
        /// </summary>
        /// <param name="controllerContext"></param>
        /// <returns></returns>
        bool IsFriendlyUrl(ControllerContext controllerContext);

        /// <summary>
        /// Indica si hay que aplicar el filtro de sesión
        /// </summary>
        /// <returns></returns>
        bool ApplySessionFilter(ControllerContext controllerContext, bool isFilterInSession);

        /// <summary>
        /// Marca un sitio web como sitio por defecto (el anterior lo pondrá a false)
        /// </summary>
        /// <param name="siteView">Sitio web a actualizar</param>
        void SetSiteViewAsDefault(SiteView siteView);

        bool UpadateSiteThemeColorTemplate(string themeName, Color softColor, Color strongColor);

        /// <summary>
        /// Valida si por licencia se ha excedido el número máximo de sitios web
        /// </summary>
        /// <returns></returns>
        bool IsMaxWebSitesLicenceExceeded();

        /// <summary>
        /// crea un clon de una entrada de menu incluyendo sus hijos
        /// </summary>
        /// <param name="menu">Menu que se desea clonar</param>
        /// <param name="parent">Padre del menu a clonar</param>
        /// <returns></returns>
        MenuEntry DuplicateMenuEntries(ActionMenuEntry menu, MenuEntry parent);

        void ChangeStateMasive(ActionMenuEntry menu, bool state);

        /// <summary>
        /// verifica que el codigo no este duplicado
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        Boolean GetMenuEntryDuplicate(string code);
    }
}