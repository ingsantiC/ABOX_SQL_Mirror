namespace Adapting.Network.Tests.TestServices
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Common.Culture;

    public class TestSiteService : ISiteService
    {
        private Menu menu1;
        private IList<ActionMenuEntry> menuEntries;
        private ActionMenuEntry menuEntry1;
        private RootMenuEntry menuEntry2;

        private IList<Menu> menus;
        private SiteView siteView1;
        private IList<SiteView> siteViews;
        
        public TestSiteService()
        {
            menu1 = new Menu { Code = "Menu1", Name = new CultureString("es", "menu1"), ViewRoles = new List<Role>() { new Role() { Code = Role.All } }, DefaultRoute = "Home/Index?menu", ModuleName = "Network" };

            menu1.GetType().GetProperty("Id").SetValue(menu1, 1, null);

            menuEntry1 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Entry1</value></string>"), ActionName = "ListDisabledUsers" };
            menuEntry2 = new RootMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">root entry</value></string>") };

            menuEntry1.GetType().GetProperty("Id").SetValue(menuEntry1, Guid.NewGuid(), null);
            menuEntry2.GetType().GetProperty("Id").SetValue(menuEntry2, Guid.NewGuid(), null);

            siteView1 = new SiteView {Name = "SiteView1", Domain = "domain", Theme = "Theme1", DefaultLanguage = "es-ES", Languages = "es-ES,fr,en-GB"};
            siteView1.GetType().GetProperty("Id").SetValue(siteView1, 1, null);

            menus = new List<Menu> {menu1};
            menuEntries = new List<ActionMenuEntry> {menuEntry1};
            siteViews = new List<SiteView>();

            siteView1.Menus.Add(menu1);
            menu1.SiteView = siteView1;

            MenuEntry rootEntry = new RootMenuEntry();
            menu1.RootEntry = rootEntry;
            rootEntry.ChildEntries.Add(menuEntry1);
        }

        public Menu GetMenu(int id)
        {
            return menu1;
        }

        public Menu GetMenu(string code)
        {
            return menu1;
        }

        public Menu GetFirstModuleMenu(string moduleName)
        {
            return menu1;
        }

        public MetaTagListElement GetListElement(int id)
        {
            throw new NotImplementedException();
        }

        public bool IsFriendlyUrl(ControllerContext controllerContext)
        {
            return false;
        }

        public bool ApplySessionFilter(ControllerContext controllerContext, bool isFilterInSession)
        {
            return false;
        }

        public void SetSiteViewAsDefault(SiteView siteView)
        {
            
        }

        public bool UpadateSiteThemeColorTemplate(string themeName, Color softColor, Color strongColor)
        {
            return false;
        }

        public bool IsMaxWebSitesLicenceExceeded()
        {
            return false;
        }

        public MenuEntry DuplicateMenuEntries(ActionMenuEntry menu, MenuEntry parent)
        {
            throw new NotImplementedException();
        }

        public bool GetMenuEntryDuplicate(string code)
        {
            throw new NotImplementedException();
        }

        public Menu GetMenu(MenuEntry entry)
        {
            return menu1;
        }

        public Menu GetMainMenu()
        {
            throw new System.NotImplementedException();
        }

        public Menu SaveMenu(Menu menu)
        {
            menus.Add(menu);
            return menu;
        }

        public Menu UpdateMenu(Menu menu)
        {
            foreach (Menu m in menus)
            {
                if (m == menu)
                {
                    m.Code = menu.Code;
                    return m;
                }
            }
            return menu;
        }

        public void DeleteMenu(Menu menu)
        {
            foreach (Menu m in menus)
            {
                if (m == menu)
                {
                    menus.Remove(m);
                    break;
                }
            }
        }

        public void DeleteMenu(int id)
        {
            foreach (Menu m in menus)
            {
                if (m.Id == id)
                {
                    menus.Remove(m);
                    break;
                }
            }
        }

        public int GetMaxMenuPosition(SiteView siteView)
        {
            throw new NotImplementedException();
        }

        public Menu CreateAndSaveMenuCopy(Menu menu)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Menu> GetMenus()
        {
            return menus.AsQueryable();
        }

        public IQueryable<Menu> FindAllMenus()
        {
            return menus.AsQueryable();
        }

        public void ChangeMenuPositions(Menu menu1, Menu menu2)
        {
            throw new NotImplementedException();
        }

        public MenuEntry GetMenuEntry(Guid id)
        {
            return menuEntry1;
        }

        public MenuEntry GetMenuEntry(string code)
        {
            throw new NotImplementedException();
        }

        public string GetSiteViewUrl(string siteViewMode, Uri url, string siteViewDomain)
        {
            return string.Empty;
        }

        public IList<SiteView> FindSiteViewByRole(Role role)
        {
            throw new NotImplementedException();
        }

        public SiteView GetCurrentSiteView()
        {
            throw new NotImplementedException();
        }

        public IList<FriendlyRoute> SaveFriendlyUrls<T>(T entity) where T : IHasFriendlyUrl
        {
            return new List<FriendlyRoute>();
        }

        public void DeleteFriendlyUrls(StaticContent content)
        {
            throw new NotImplementedException();
        }

        public void DeleteFriendlyUrls(MenuEntry menu)
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        /// <summary>
        /// Valida las urls amigables relacionadas a una entidad
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="urls"></param>
        /// <param name="invalidLanguages"></param>
        /// <returns></returns>
        public bool ValidateFriendlyUrls<T>(T entity, CultureString urls, out IEnumerable<string> invalidLanguages) where T : IHasFriendlyUrl
        {
            invalidLanguages = new List<string>();
            return true;
        }

        /// <summary>
        /// Valida las urls amigables relacionadas a una entidad
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <param name="invalidLanguages"></param>
        /// <returns></returns>
        public bool ValidateFriendlyUrls<T>(T entity, out IEnumerable<string> invalidLanguages) where T : IHasFriendlyUrl
        {
            throw new NotImplementedException();
        }

        public FriendlyRoute GetRoute(string url, string culture)
        {
            return null;
        }

        /// <summary>
        /// Obtiene la instancia de la ruta amigable que corresponde a la url.
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public FriendlyRoute GetRoute(string url)
        {
            return null;
        }

        /// <summary>
        /// Obtiene todas las rutas amigables de un contenido
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public IList<FriendlyRoute> GetFriendlyRoutes(StaticContent content)
        {
            return new List<FriendlyRoute>();
        }

        /// <summary>
        /// Obtiene todas las rutas amigables de una entrada de menú
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public IList<FriendlyRoute> GetFriendlyRoutes(MenuEntry entry)
        {
            return new List<FriendlyRoute>();
        }


        public int GetMaxMenuEntryPosition(MenuEntry parent)
        {
            var max = 0;

            foreach (var entry in parent.ChildEntries)
            {
                if (entry.Position > max)
                {
                    max = entry.Position;
                }
            }

            return max;
        }

        public MenuEntry GetMenuEntryByPosition(MenuEntry parent, int position)
        {
            return parent.ChildEntries[position];
        }

        public MenuEntry SaveMenuEntry(MenuEntry menuEntry)
        {
            if (menuEntry is ActionMenuEntry)
            {
                menuEntries.Add((ActionMenuEntry) menuEntry);
            }
            return menuEntry;
        }

        public MenuEntry UpdateMenuEntry(MenuEntry menuEntry)
        {
            foreach (MenuEntry m in menuEntries)
            {
                if (m == menuEntry)
                {
                    m.Name = menuEntry.Name;
                    return m;
                }
            }
            return menuEntry;
        }

        public void DeleteMenuEntry(MenuEntry menuEntry)
        {
            foreach (MenuEntry m in menuEntries)
            {
                if (m == menuEntry)
                {
                    menuEntries.Remove((ActionMenuEntry)m);
                    break;
                }
            }
        }

        public void DeleteMenuEntry(Guid id)
        {
            foreach (MenuEntry m in menuEntries)
            {
                if (m.Id == id)
                {
                    menuEntries.Remove((ActionMenuEntry)m);
                    break;
                }
            }
        }

        public IList<MenuEntry> FindAllMenuEntries()
        {
            IList<MenuEntry> entries = new List<MenuEntry>();
            foreach(var entry in menuEntries)
            {
                entries.Add((MenuEntry)entry);
            }
            return entries;
        }

        public IList<MenuEntry> FindAllMenuEntriesByParent(MenuEntry parent)
        {
            throw new NotImplementedException();
        }

        public IQueryable<MenuEntry> FindMenuEntriesByStaticContent(StaticContent staticContent)
        {
            throw new NotImplementedException();
        }

        public SiteView GetSiteView(int id)
        {
            return siteView1;
        }

        public SiteView GetSiteView(Menu menu)
        {
            return siteView1;
        }

        public SiteView SaveSiteView(SiteView siteView)
        {
            siteViews.Add(siteView);
            return siteView;
        }

        public SiteView UpdateSiteView(SiteView siteView)
        {
            foreach (SiteView s in siteViews)
            {
                if (s == siteView)
                {
                    s.Name = siteView.Name;
                    return s;
                }
            }
            return siteView;
        }

        public SiteView CreateAndSaveSiteViewCopy(SiteView siteView)
        {
            throw new NotImplementedException();
        }

        public void DeleteSiteView(SiteView siteView)
        {
            foreach (SiteView s in siteViews)
            {
                if (s == siteView)
                {
                    siteViews.Remove(s);
                    break;
                }
            }
        }

        public void DeleteSiteView(int id)
        {
            foreach (SiteView s in siteViews)
            {
                if (s.Id == id)
                {
                    siteViews.Remove(s);
                    break;
                }
            }
        }

        public IList<SiteView> FindAllSiteViews()
        {
            return siteViews;
        }

        public IList<SiteView> FindSiteViewByName(string search)
        {
            throw new System.NotImplementedException();
        }        

        public void Initialize()
        {
            throw new System.NotImplementedException();
        }
        public IQueryable<Menu> GetMenusBySiteView(SiteView siteView)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<Menu> FindMenusByStaticContent(StaticContent staticContent)
        {
            throw new NotImplementedException();
        }

        public Menu GetPreviousMenu(Menu menu)
        {
            throw new NotImplementedException();
        }

        public Menu GetNextMenu(Menu menu)
        {
            throw new NotImplementedException();
        }

        public Menu GetLastMenu(Menu menu)
        {
            throw new NotImplementedException();
        }

        public SiteView GetSiteViewByName(string search)
        {
            throw new System.NotImplementedException();
        }

        public SiteView GetSiteViewByDomain(string domain)
        {
            return this.siteView1;
        }

        public SiteView GetDefaultSiteView()
        {
            throw new System.NotImplementedException();
        }

        public IList<MenuEntry> FindAllSectionMenuEntries()
        {
            throw new System.NotImplementedException();
        }

        public void ChangeStateMasive(ActionMenuEntry menu, bool state)
        {
            throw new NotImplementedException();
        }
    }
}