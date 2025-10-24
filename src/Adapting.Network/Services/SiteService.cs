using System.Threading;
using Adapting.Core.Web.Settings;

namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;    

    using Adapting.Common.Licensing;
    using Adapting.Common.Providers;
    using Adapting.Core.Web.Extensions;    

    using Common.Attributes;
    using Common.Culture;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Util;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Membership;
    using Core.Portal;

    using Core.Web.Providers;

    using File = Adapting.Core.Contents.File;

    [Service]
    public class SiteService : ISiteService
    {
        private IRepository<Menu> MenuRepository { get; set; }
        private IRepository<MenuEntry> MenuEntryRepository { get; set; }
        private IRepository<ActionMenuEntry> ActionMenuEntryRepository { get; set; }
        private IRepository<SiteView> SiteViewRepository { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IContentService ContentService { get; set; }
        private IRepository<MetaTagListElement> MetaTagListElements { get; set; }
        public ContentPresentationProvider PresentationProvider { get; set; }
        private IRepository<FriendlyRoute> FriendlyRoutesRepository { get; set; }
        private IRepository<MetaTagListElement> MetaTagListElementRepository;

        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        public SiteService(IRepository<Menu> menuRepository, IRepository<MenuEntry> menuEntryRepository, IRepository<SiteView> siteViewRepository, IRepository<ActionMenuEntry> actionMenuEntryRepository, IRepository<MetaTagListElement> metaTagListElements, IRepository<FriendlyRoute> friendlyRoutesRepository, IRepository<MetaTagListElement> metaTagListElementRepository)
        {
            this.MenuRepository = menuRepository;
            this.MenuEntryRepository = menuEntryRepository;
            this.SiteViewRepository = siteViewRepository;
            this.ActionMenuEntryRepository = actionMenuEntryRepository;
            this.MetaTagListElements = metaTagListElements;
            this.FriendlyRoutesRepository = friendlyRoutesRepository;
            this.MetaTagListElementRepository = metaTagListElementRepository;
        }

        public MenuEntry DuplicateMenuEntries(ActionMenuEntry menu, MenuEntry parent)
        {
            
            var actionEntry = new ActionMenuEntry();
            actionEntry.ActionName = menu.ActionName;
            actionEntry.ControllerName = menu.ControllerName;
            actionEntry.LinkType = menu.LinkType;
            actionEntry.Module = menu.Module;
            actionEntry.StaticContent = menu.StaticContent;
            actionEntry.Url = menu.Url;
            var cloneMenuEntry = (MenuEntry)actionEntry;
            cloneMenuEntry.Active = menu.Active;
            cloneMenuEntry.Code = menu.Code + "_Copia";
            cloneMenuEntry.FriendlyUrl = menu.FriendlyUrl;
            cloneMenuEntry.HasFriendlyUrl = menu.HasFriendlyUrl;
            cloneMenuEntry.Name = new CultureString(menu.Name.ToXmlString());
            cloneMenuEntry.Parameters = menu.Parameters;
            cloneMenuEntry.Parent = parent;
            cloneMenuEntry.Position = GetMaxMenuEntryPosition(parent) + 1;
            cloneMenuEntry.ShowInSiteMap = menu.ShowInSiteMap;
            cloneMenuEntry.Target = menu.Target;
            
            cloneMenuEntry.ViewRoles = new List<Role>();
            foreach (var role in menu.ViewRoles)
            {
                cloneMenuEntry.ViewRoles.Add(role);
            }
            SaveMenuEntry(cloneMenuEntry);
            parent.AddMenuEntry(cloneMenuEntry);
            UpdateMenuEntry(parent);
            foreach (var child in menu.ChildEntries)
            {
                cloneMenuEntry.AddMenuEntry(DuplicateMenuEntries(child,cloneMenuEntry));
            }
            SaveMenuEntry(cloneMenuEntry);
            return cloneMenuEntry;
        }

        public void ChangeStateMasive(ActionMenuEntry menu, bool state)
        {
                foreach (var child in menu.ChildEntries)
                {
                    child.Active = state;
                    SaveMenuEntry(child);
                }

        }

        public void ChangeMenuPositions(Menu menu1, Menu menu2)
        {
            if (menu1 != null && menu2 != null && menu1.Position > 0 && menu2.Position > 0)
            {
                int aux = menu1.Position;
                menu1.Position = menu2.Position;
                menu2.Position = aux;

                MenuRepository.SaveOrUpdate(menu1);
                MenuRepository.SaveOrUpdate(menu2);
            }
        }

        public MenuEntry GetMenuEntry(Guid id)
        {
            return this.MenuEntryRepository.Get(id);
        }

        public MenuEntry GetMenuEntry(string code)
        {
            return (from menu in this.FindAllMenuEntries()
                    where !string.IsNullOrEmpty(menu.Code) && menu.Code.ToLower() == code.ToLower()
                   select menu).FirstOrDefault();
        }

        public Boolean GetMenuEntryDuplicate(string code)
        {
            var aux =  (from menu in this.FindAllMenuEntries()
                    where !string.IsNullOrEmpty(menu.Code) && menu.Code.ToLower() == code.ToLower()
                    select menu);
            return aux.Count() > 1;
        }

        public MenuEntry SaveMenuEntry(MenuEntry menuEntry)
        {
            return this.MenuEntryRepository.SaveOrUpdate(menuEntry);
        }

        public MenuEntry UpdateMenuEntry(MenuEntry menuEntry)
        {
            return this.MenuEntryRepository.SaveOrUpdate(menuEntry);
        }
        
        public void DeleteMenuEntry(MenuEntry menuEntry)
        {
            if (menuEntry != null)
            {
                var e = new DeleteEventArgs();

                OnDeletingMenuEntryValidation(menuEntry, e);

                if (e.Cancel)
                {
                    throw new OperationNotPossibleException(e.Message);
                }

                OnBeforeDeletingMenuEntry(menuEntry, e);

                if (e.Cancel)
                {
                    throw new OperationNotPossibleException(e.Message);
                }

                if (menuEntry.Parent != null)
                {
                    menuEntry.Parent.RemoveMenuEntry(menuEntry);
                }
                this.MenuEntryRepository.Delete(menuEntry);
            }
        }


        public void DeleteMenuEntry(Guid id)
        {
            var menuEntry = MenuEntryRepository.Get(id);
            
            this.DeleteMenuEntry(menuEntry);
        }

        public IList<MenuEntry> FindAllMenuEntries()
        {
            return (from entry in this.MenuEntryRepository.FindAll() select entry).ToList();
        }

        public IList<MenuEntry> FindAllMenuEntriesByParent(MenuEntry parent)
        {
            return MenuEntryRepository.FindAll().Where(x => x.Parent == parent).ToList();
        }

        public IQueryable<MenuEntry> FindMenuEntriesByStaticContent(StaticContent staticContent)
        {
            return ActionMenuEntryRepository.FindAll().Where(x => x.StaticContent.Id == staticContent.Id);
        }

        public Menu GetMenu(int id)
        {
            return this.MenuRepository.Get(id);
        }

        public Menu GetMenu(string code)
        {
            return this.MenuRepository.FindAll().FirstOrDefault(m => m.Code == code);
        }

        public Menu GetFirstModuleMenu(string moduleName)
        {
            return (from menu in this.FindAllMenus()
                    where menu.ModuleName == moduleName
                    select menu).OrderBy(x => x.Position).FirstOrDefault();
        }

        public MetaTagListElement GetListElement(int id)
        {
            return this.MetaTagListElements.Get(id);
        }

        public Menu GetMenu(MenuEntry entry)
        {
            // Subimos por la jerarquía hasta obtener el RootMenuEntry
            while (entry.Parent != null)
            {
                entry = entry.Parent;
            }

            if (entry is RootMenuEntry)
            {
                // Devolvemos el menú de ese RootMenuEntry
                return (from menu in this.FindAllMenus()
                        where menu.RootEntry.Id == entry.Id
                        select menu).ToList()[0];
            }

            return this.GetMainMenu();
        }

        public Menu GetMainMenu()
        {
            return this.MenuRepository.Get(1);
        }

        public Menu SaveMenu(Menu menu)
        {
            return this.MenuRepository.SaveOrUpdate(menu);
        }

        public Menu UpdateMenu(Menu menu)
        {
            return this.MenuRepository.SaveOrUpdate(menu);
        }
        
        public void DeleteMenu(Menu menu)
        {
            var e = new DeleteEventArgs();

            OnDeletingMenuValidation(menu, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingMenu(menu, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            menu.SiteView.Menus.Remove(menu);

            SiteViewRepository.SaveOrUpdate(menu.SiteView);

            MenuRepository.Delete(menu);
        }

        
        public void DeleteMenu(int id)
        {
            var menu = this.MenuRepository.Get(id);

            this.DeleteMenu(menu);
        }

        public IQueryable<Menu> GetMenus()
        {
            return this.MenuRepository.FindAll().OrderBy(x => x.SiteView).ThenBy(x => x.Code);
        }

        public IQueryable<Menu> FindAllMenus()
        {
            return this.MenuRepository.FindAll().OrderBy(m => m.SiteView).ThenBy(m => m.Code);
        }

        public IQueryable<Menu> GetMenusBySiteView(SiteView siteView)
        {
            return this.MenuRepository.FindAll().Where(x => x.SiteView == siteView).OrderBy(x => x.Position);
        }

        public IQueryable<Menu> FindMenusByStaticContent(StaticContent staticContent)
        {
            return this.MenuRepository.FindAll().Where(x => x.StaticContent.Id == staticContent.Id);
        }

        public Menu GetPreviousMenu(Menu menu)
        {
            var previous = MenuRepository.FindOne(x => x.SiteView == menu.SiteView && x.Position == menu.Position - 1);

            return previous;
        }

        public Menu GetNextMenu(Menu menu)
        {
            var next = MenuRepository.FindOne(x => x.SiteView == menu.SiteView && x.Position == menu.Position + 1);

            return next;
        }

        public Menu GetLastMenu(Menu menu)
        {
            var query = from f in MenuRepository.FindAll()
                        where f.SiteView == menu.SiteView
                        select f.Position;

            var last = (from m in MenuRepository.FindAll()
                        where m.SiteView == menu.SiteView && m.Position == query.Max()
                        select m).FirstOrDefault();

            return last;
        }

        public SiteView GetSiteView(int id)
        {
            return this.SiteViewRepository.Get(id);
        }

        public SiteView GetSiteView(Menu menu)
        {
            SiteView siteView = null;

            IList<SiteView> siteViews = (from view in this.SiteViewRepository.FindAll() select view).ToList();

            foreach (var site in siteViews)
            {
                foreach (var m in site.Menus)
                {
                    if (menu == m)
                    {
                        siteView = site;
                        break;
                    }
                }
            }

            return siteView;
        }

        public SiteView SaveSiteView(SiteView siteView)
        {
            return this.SiteViewRepository.SaveOrUpdate(siteView);
        }

        public SiteView UpdateSiteView(SiteView siteView)
        {
            return this.SiteViewRepository.SaveOrUpdate(siteView);
        }

        public SiteView GetSiteViewByName(string search)
        {
            return this.SiteViewRepository.FindOne(x => x.Name == search);
        }

        public Menu CreateAndSaveMenuCopy(Menu menu)
        {
            var siteview = menu.SiteView;

            var menuCopy = menu.Clone() as Menu;
            var lastMenu = GetLastMenu(menu);
            menuCopy.Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name,menu.Name.SingleString + "-Copia");
            menuCopy.Code = menu.Code + "-Copia";
            menuCopy.Position = lastMenu.Position + 1;
            var rootMenuentry = menu.RootEntry as RootMenuEntry;
            RootMenuEntry root;
            //algunos menus traen el root con error, con esto lo que se trata es que las copias 
            //no hereden esa falla
            if (rootMenuentry == null)
            {
                root = new RootMenuEntry { Active = false, Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, "Root" + menuCopy.Name), Parent = null, Position = 0 };
                SaveMenuEntry(root);
                menuCopy.RootEntry = root;
                this.MenuRepository.SaveOrUpdate(menuCopy);
                RecursiveCopy(menu.RootEntry, root);
            }
            else
            {
                root = rootMenuentry.Clone() as RootMenuEntry;
                SaveMenuEntry(root);
                menuCopy.RootEntry = root;
                this.MenuRepository.SaveOrUpdate(menuCopy);
                RecursiveCopy(rootMenuentry, root);
            }

            this.SaveMenuEntry(root);

            siteview.Menus.Add(menuCopy);
            this.SiteViewRepository.SaveOrUpdate(siteview);
            return menuCopy;
        }

        public SiteView CreateAndSaveSiteViewCopy(SiteView siteView)
        {
            var copy = siteView.Clone() as SiteView;
            
            ReCodeSite(copy);

            copy.DateCreated = DateTime.Now;
            copy.DateModified = DateTime.Now;
            
            this.SiteViewRepository.SaveOrUpdate(copy);

            if (siteView.Logo != null)
            {
                var repository = RepositoryService.GetRepository(NetworkModule.SiteViewLogoRepository);

                var clonedLogo = siteView.Logo.Clone() as File;

                if (clonedLogo != null)
                {
                    var stream = repository.GetContent(clonedLogo.Path);

                    if (stream != null)
                    {
                        clonedLogo.Path = clonedLogo.Id + "_" + clonedLogo.Name;
                        clonedLogo.Code = clonedLogo.Code + "_" + DateTime.Now.Ticks;

                        if (clonedLogo.Code.Length > 60)
                        {
                            clonedLogo.Code = clonedLogo.Code.Shorten(60).Sanitize();
                        }

                        repository.SaveContent(stream, clonedLogo);

                        ContentService.SaveFile(clonedLogo);
                    }

                    copy.Logo = clonedLogo;
                }
            }


            foreach (var role in siteView.Roles)
            {
                copy.Roles.Add(role);
            }

            this.SiteViewRepository.SaveOrUpdate(copy);

            foreach (var menu in siteView.Menus)
            {
                var menuCopy = menu.Clone() as Menu;

                this.MenuRepository.SaveOrUpdate(menuCopy);

                var rootMenuentry = menu.RootEntry as RootMenuEntry;

                if (rootMenuentry == null)
                {
                    continue;
                }

                var rootMenuentryCopy = rootMenuentry.Clone() as RootMenuEntry;
                this.SaveMenuEntry(rootMenuentryCopy);

                menuCopy.RootEntry = rootMenuentryCopy;
                this.MenuRepository.SaveOrUpdate(menuCopy);

                RecursiveCopy(rootMenuentry, rootMenuentryCopy);

                this.SaveMenuEntry(rootMenuentryCopy);

                copy.Menus.Add(menuCopy);
                this.SiteViewRepository.SaveOrUpdate(copy);
            }

            //Duplicamos tambien los metawords

            foreach (var metaword in siteView.MetaKeyWords)
            {
                var metawordCopy = metaword.Clone();
                
                copy.MetaKeyWords.Add(metawordCopy as MetaTagListElement);
            }

            return this.SiteViewRepository.SaveOrUpdate(copy);
        }

        public MenuEntry RecursiveCopy(MenuEntry rootMenuentry, MenuEntry menuentryCloned)
        {
            foreach (var entry in ActionMenuEntryRepository.FindAll().Where(x=> x.Parent == rootMenuentry))
            {
                var copy = entry.Clone() as ActionMenuEntry;

                if (entry.ViewRoles != null)
                {
                    foreach (var role in entry.ViewRoles)
                    {
                        copy.ViewRoles.Add(role);
                    }
                }

                this.SaveMenuEntry(copy);

                menuentryCloned.AddMenuEntry(copy);
                this.SaveMenuEntry(menuentryCloned);

                RecursiveCopy(entry, copy);

                this.SaveMenuEntry(copy);
            }

            return menuentryCloned;
        }

        public void ReCodeSite(SiteView siteView)
        {
            var name = siteView.Name;

            var domain = siteView.Domain;

            do
            {
                name = string.Format("{0}(Copia)", name);

            } while (this.GetSiteViewByName(name) != null);

            do
            {
                domain = string.Format("{0}(Copia)", domain);

            } while (this.GetSiteViewByDomain(domain) != null);

            siteView.Name = name;
            siteView.Domain = domain;

        }

        public SiteView GetSiteViewByDomain(string domain)
        {
            return (from s in this.SiteViewRepository.FindAll()
                    where s.Domain == domain
                    select s).FirstOrDefault();
        }

        public SiteView GetDefaultSiteView()
        {
            return (from s in this.SiteViewRepository.FindAll()
                    where s.IsDefault
                    select s).SingleOrDefault();
        }

        public void DeleteSiteView(SiteView siteView)
        {
            this.SiteViewRepository.Delete(siteView);
        }

        public void DeleteSiteView(int id)
        {
            this.SiteViewRepository.Delete(this.SiteViewRepository.Get(id));
        }

        public IList<SiteView> FindAllSiteViews()
        {
            return (from view in this.SiteViewRepository.FindAll() select view).ToList();
        }

        public SiteView GetCurrentSiteView()
        {
            var url = System.Web.HttpContext.Current.Request.Url;
            var finddomain = "";
            var result = GetDefaultSiteView();

            if (GlobalSettings.Current.SiteViewMode == SiteView.PathMode)
            {
                finddomain = url.Segments[1].Replace("/","");
            }
            else
            {
                finddomain = url.AbsoluteUri.Split('.')[0];
            }

            foreach (var site in FindAllSiteViews())
            {
                if (finddomain != site.Domain) continue;
                result = site;
                break;
            }
            return result;
        }

        public IList<SiteView> FindSiteViewByName(string search)
        {
            return (from siteView in this.SiteViewRepository.FindAll()
                    where siteView.Name == search
                    select siteView).ToList();
        }

        public IList<SiteView> FindSiteViewByRole(Role role)
        {
            return (from siteView in this.SiteViewRepository.FindAll()
                    where siteView.Roles.Contains(role)
                    select siteView).ToList();
        }

        public IList<FriendlyRoute> SaveFriendlyUrls<T>(T entity) where T : IHasFriendlyUrl
        {
            //Primero hay q convertir el cultureString en un listado entradas en la tabla de enrutamiento.
            var urls = new List<FriendlyRoute>();

            var sanizeUrls = this.SanitazeFriendlyUrls(entity.FriendlyUrl);

            var content = entity as StaticContent;

            if (content != null)
            {

                //Cremaos las rutas amigables si es un contenido.
                var friendlyContent = content as IHasFriendlyUrl;

                if (friendlyContent != null)
                {
                    var contentPresentation = this.PresentationProvider.GetContentPresentation(content);

                    if (contentPresentation != null)
                    {
                        urls = contentPresentation.CreateFriendlyRoute(content, sanizeUrls, false, string.Empty).ToList();
                    }
                }

            }

            var menu = entity as MenuEntry;
            //Aqui tenemos que crear las rutas amigables si es un menu.

            var entry = menu as ActionMenuEntry;

            if (entry != null)
            {
                //Creamos las rutas amigables si es 
                foreach (var url in sanizeUrls)
                {
                    if (string.IsNullOrEmpty(url.Value))
                    {
                        continue;
                    }

                    var friendlyRoute = new FriendlyRoute
                    {
                        Area = entry.ActionName,
                        Controller = entry.ControllerName,
                        Action = entry.ActionName,
                        Culture = url.Key,
                        Url = url.Value,
                        RouteValues = entry.Parameters,
                        MenuEntry = entry
                    };

                    if (!string.IsNullOrEmpty(entry.Module))
                    {
                        friendlyRoute.Area = entry.Module == "Core" ? "Network" : entry.Module;
                    }

                    urls.Add(friendlyRoute);
                }
            }

            if (urls.Count <= 0)
            {
                //Si no tengo rutas q guardar, primero borro las q pueden existir

                if (content != null)
                {
                    var contentUrls = this.FriendlyRoutesRepository.FindAll().Where(x => x.Content == content);

                    if (contentUrls.Count() > 0)
                    {
                        foreach (var url in contentUrls)
                        {
                            this.FriendlyRoutesRepository.Delete(url);
                        }
                    }
                }

                if (menu != null)
                {
                    var menuUrls = this.FriendlyRoutesRepository.FindAll().Where(x => x.MenuEntry == menu);

                    if (menuUrls.Count() > 0)
                    {
                        foreach (var url in menuUrls)
                        {
                            this.FriendlyRoutesRepository.Delete(url);
                        }
                    }
                }

                return urls;
            }

            foreach (var friendlyRoute in urls)
            {
                var routes = this.FriendlyRoutesRepository.FindAll();

                FriendlyRoute route = null;

                if (content != null)
                {
                    route = (from r in routes
                             where r.Culture == friendlyRoute.Culture && r.Content == content
                             select r).SingleOrDefault();
                }

                if (menu != null)
                {
                    route = (from r in routes
                             where r.Culture == friendlyRoute.Culture && r.MenuEntry == menu
                             select r).SingleOrDefault();
                }


                if (route != null)
                {
                    route.Action = friendlyRoute.Action;
                    route.Controller = friendlyRoute.Controller;
                    route.Area = friendlyRoute.Area;
                    route.RouteValues = friendlyRoute.RouteValues;

                    if (friendlyRoute.Content != null)
                    {
                        route.Content = friendlyRoute.Content;
                    }

                    route.Url = friendlyRoute.Url;

                    this.FriendlyRoutesRepository.SaveOrUpdate(route);
                }
                else
                {
                    this.FriendlyRoutesRepository.SaveOrUpdate(friendlyRoute);
                }

                if (entry != null)
                {
                    entry.HasFriendlyUrl = true;

                    this.MenuEntryRepository.SaveOrUpdate(entry);
                }

            }
            return urls;

        }

        /// <summary>
        /// Borra las rutas amigables a un determinado contenido estático
        /// </summary>
        /// <param name="content"></param>
        public void DeleteFriendlyUrls(StaticContent content)
        {
            var contentUrls = this.FriendlyRoutesRepository.FindAll().Where(x => x.Content == content);

            if (contentUrls.Count() > 0)
            {
                foreach (var url in contentUrls)
                {
                    this.FriendlyRoutesRepository.Delete(url);
                }
            }
        }

        
        /// <summary>
        /// Borra las rutas amigables a un determinado contenido estático
        /// </summary>
        /// <param name="menu">Menú del que se quiera borra las rutas amigables</param>
        public void DeleteFriendlyUrls(MenuEntry menu)
        {
            if (menu != null)
            {
                var menuUrls = this.FriendlyRoutesRepository.FindAll().Where(x => x.MenuEntry == menu);

                if (menuUrls.Count() > 0)
                {
                    foreach (var url in menuUrls)
                    {
                        this.FriendlyRoutesRepository.Delete(url);
                    }
                }
            }
        }

        /// <summary>
        /// Valida las urls amigables relacionadas a una entidad
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="urls"></param>
        /// <param name="isValid"></param>
        /// <returns></returns>
        public IEnumerable<string> ValidateFriendlyUrls<T>(T entity, CultureString urls, out bool isValid) where T : IHasFriendlyUrl
        {
            var languages = new List<string>();

            isValid = true;

            if (urls == null)
            {
                return new List<string>();
            }

            var sanizeUrls = this.SanitazeFriendlyUrls(urls);

            foreach (var sanitazeUrl in sanizeUrls)
            {
                var url = sanitazeUrl.Value;

                if (!string.IsNullOrEmpty(url))
                {
                    var savedUrl = this.GetRoute(url);

                    if (savedUrl != null)
                    {
                        var isvalid = true;
                        var content = entity as StaticContent;

                        if (content != null)
                        {
                            if (savedUrl.Content != null)
                            {
                                if (savedUrl.Content != content)
                                {
                                    isvalid = false;
                                }
                            }
                            else
                            {
                                isvalid = false;
                            }
                        }


                        var menu = entity as MenuEntry;

                        if (menu != null)
                        {
                            if (savedUrl.MenuEntry != null)
                            {
                                if (savedUrl.MenuEntry != menu)
                                {
                                    isvalid = false;
                                }
                            }
                            else
                            {
                                isvalid = false;
                            }
                        }

                        if (!isvalid)
                        {
                            isValid = false;
                            languages.Add(sanitazeUrl.Key);
                        }


                    }
                }
            }

            return languages;

        }

        public FriendlyRoute GetRoute(string url, string culture)
        {
            var allroutes = this.FriendlyRoutesRepository.FindAll();

            var route = (from r in allroutes where r.Culture == culture && r.Url == url select r).SingleOrDefault();

            return route;
        }

        /// <summary>
        /// Obtiene la instancia de la ruta amigable que corresponde a la url.
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public FriendlyRoute GetRoute(string url)
        {
            var allroutes = this.FriendlyRoutesRepository.FindAll();

            return allroutes.Where(x => x.Url == url).FirstOrDefault();
        }

        /// <summary>
        /// Obtiene todas las rutas amigables de un contenido
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public IList<FriendlyRoute> GetFriendlyRoutes(StaticContent content)
        {
            var routes = this.FriendlyRoutesRepository.FindBySpec(new { Content = content });

            return routes.ToList();
        }

        /// <summary>
        /// Obtiene todas las rutas amigables de una entrada de menú
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public IList<FriendlyRoute> GetFriendlyRoutes(MenuEntry entry)
        {
            var allroutes = this.FriendlyRoutesRepository.FindBySpec(new { MenuEntry = entry });

            return allroutes.ToList();
        }

        internal IDictionary<string, string> SanitazeFriendlyUrls(CultureString url)
        {
            var urlDictionary = new Dictionary<string, string>();

            foreach (var language in url.Languages)
            {
                string strUrl = url.ToString(language);


                if (string.IsNullOrEmpty(strUrl))
                {
                    continue;
                }

                strUrl = strUrl.TrimStart('/');

                strUrl = strUrl.TrimEnd('/');

                var strarr = strUrl.Split('/');

                var sb = new StringBuilder();

                foreach (var s in strarr)
                {
                    var sanitaze = s.SanitizeUrl();

                    sb.AppendFormat("{0}/", sanitaze);
                }

                urlDictionary.Add(language, sb.ToString().TrimEnd('/'));
            }

            return urlDictionary;
        }

        /// <summary>
        /// Devuelve la posición más alta de las hijas. 
        /// Al dar de alta una entrada de menú se le asociará como posición el resultado de esta función + 1
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        public int GetMaxMenuEntryPosition(MenuEntry parent)
        {
            if (parent.ChildEntries.Count() > 0)
            {
                return parent.ChildEntries.Max(e => e.Position);
            }
            return 0;
        }

        /// <summary>
        /// Obtienen la posición máxima de los menús que contiene el siteView
        /// </summary>
        /// <param name="siteView"></param>
        /// <returns></returns>
        public int GetMaxMenuPosition(SiteView siteView)
        {
            var menus = GetMenusBySiteView(siteView).ToList();
            
            if (menus.Any())
            {
                return menus.Max(x => x.Position);
            }

            return 0;
        }

        /// <summary>
        /// A partir de una entrada padre, devuelve la entrada de menú según la posición indicada
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public MenuEntry GetMenuEntryByPosition(MenuEntry parent, int position)
        {
            var query = (from en in parent.ChildEntries
                         where en.Position == position
                         select en).ToList();

            return query.Count > 0 ? query[0] : null;
        }


        public bool IsFriendlyUrl(ControllerContext controllerContext)
        {
            var friendlyUrl = (string)controllerContext.RequestContext.RouteData.Values["FriendlyUrl"];

            return !string.IsNullOrEmpty(friendlyUrl);        
        }

        public void SetSiteViewAsDefault(SiteView siteView)
        {
            if (siteView == null) return;
            
            foreach (var site in this.FindAllSiteViews())
            {
                if (site == siteView)
                {                   
                    site.IsDefault = true;

                    this.UpdateSiteView(site);                    
                }
                else
                {
                    if (site.IsDefault)
                    {
                        site.IsDefault = false;

                        this.UpdateSiteView(site);
                    }
                }
            }
        }

        public bool UpadateSiteThemeColorTemplate(string themePath, Color softColor, Color strongColor)
        {
            var themeConfigPath = System.IO.Path.Combine(themePath, "theme.config");

            var colorTemplatePath = System.IO.Path.Combine(themePath, "color-template.css");

            // Valido si existe plantilla de color para este tema y el fichero de configuración
            if (!System.IO.Directory.Exists(themePath) || !System.IO.File.Exists(colorTemplatePath) || !System.IO.File.Exists(themeConfigPath))
            {
                return false;
            }

            // Obtengo configuración del tema actual
            var numGradientsValue = ThemeExtensions.GetThemeConfigurationEntry(themePath, "color-gradients");

            int numGradients;
            int.TryParse(numGradientsValue, out numGradients);

            // Calculo degradados
            var gradients = this.GetGradients(softColor, strongColor, numGradients);

            // Creo color.css a partir de la plantilla
            var colorCssContent = System.IO.File.ReadAllText(colorTemplatePath);

            int i = 1;
            foreach (var gradient in gradients)
            {
                var colorValue = string.Format("#" + gradient.Name.Substring(2, 6));

                colorCssContent = colorCssContent.Replace("{gradient" + i + "}", colorValue);

                i += 1;
            }

            // Guardo nuevo fichero
            var colorPath = colorTemplatePath.Replace("-template", string.Empty);
            using (var colorCss = new StreamWriter(colorPath))
            {
                colorCss.Write(colorCssContent);

                colorCss.Flush();
            }

            return true;
        }

        /// <summary>
        /// Calcula basandose en degradados los N colores comprendidos entre dos colores dados
        /// </summary>
        /// <param name="softColor">Color inicial</param>
        /// <param name="strongColor">Color final</param>
        /// <param name="numGradients">Número de colores que se quieren</param>
        /// <returns>Enumerable con los coloroes</returns>
        internal IEnumerable<Color> GetGradients(Color softColor, Color strongColor, int numGradients)
        {
            var gradients = new List<Color>();
            
            for (int i = 0; i < numGradients-1; i++)
            {
                var rAverage = softColor.R + ((strongColor.R - softColor.R) * i / numGradients);
                var gAverage = softColor.G + ((strongColor.G - softColor.G) * i / numGradients);
                var bAverage = softColor.B + ((strongColor.B - softColor.B) * i / numGradients);

                gradients.Add(Color.FromArgb(rAverage, gAverage, bAverage));
            }

            // El último color será el indicado
            gradients.Add(strongColor);

            return gradients;
        }
       
        /// <summary>
        /// Aplico el filtro si no es una ruta amigable y no me viene ningún parámetro por request y hay un filtro en la sesión
        /// </summary>
        /// <param name="controllerContext"></param>
        /// <param name="isFilterInSession"></param>
        /// <returns></returns>
        public bool ApplySessionFilter(ControllerContext controllerContext, bool isFilterInSession)
        {
            return !IsFriendlyUrl(controllerContext) &&
                    controllerContext.HttpContext.Request.Form.AllKeys.Length == 0 &&
                    controllerContext.HttpContext.Request.QueryString.AllKeys.Length == 0 && 
                    isFilterInSession;
        }

        /// <summary>
        /// LICENSE::Sitios_Web_Max -> Validación de la licencia para el número máximo de sitios web permitidos
        /// </summary>
        /// <returns></returns>
        public bool IsMaxWebSitesLicenceExceeded()
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);

                if (license.MaxWebSites == -1)
                {
                    return false; // No hay límite de sitios web
                }

                var numSiteViews = this.SiteViewRepository.FindAll().Count();

                return license.MaxWebSites <= numSiteViews;
            }
            catch (LicenseException)
            {
                return true;
            }
        }

        #region Eventos
            public static event EventHandler<DeleteEventArgs> DeletingMenuValidation;

            public void OnDeletingMenuValidation(Menu menu, DeleteEventArgs e)
            {
                if (DeletingMenuValidation != null)
                {
                    DeletingMenuValidation(menu, e);
                }
            }


            public static event EventHandler<DeleteEventArgs> BeforeDeletingMenu;

            public void OnBeforeDeletingMenu(Menu menu, DeleteEventArgs e)
            {
                if (BeforeDeletingMenu != null)
                {
                    BeforeDeletingMenu(menu, e);
                }
            }


            public static event EventHandler<DeleteEventArgs> DeletingMenuEntryValidation;

            public void OnDeletingMenuEntryValidation(MenuEntry menuEntry, DeleteEventArgs e)
            {
                if (DeletingMenuEntryValidation != null)
                {
                    DeletingMenuEntryValidation(menuEntry, e);
                }
            }


            public static event EventHandler<DeleteEventArgs> BeforeDeletingMenuEntry;

            public void OnBeforeDeletingMenuEntry(MenuEntry menuEntry, DeleteEventArgs e)
            {
                if (BeforeDeletingMenuEntry != null)
                {
                    BeforeDeletingMenuEntry(menuEntry, e);
                }
            }
        #endregion
    }
}