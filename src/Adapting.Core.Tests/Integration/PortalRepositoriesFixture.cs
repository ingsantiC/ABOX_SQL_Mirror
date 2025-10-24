namespace Adapting.Core.Tests.Integration
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Common.Data;
    using Common.Culture;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Portal;
    using System;

    [Category("NHibernate")]
    [TestFixture]
    public class PortalRepositoriesFixture : CoreRepositoryFixtureBase
    {
        private IRepository<SiteView> siteViewRepository;
        private IRepository<MenuEntry> menuEntryRepository;
        private IRepository<Menu> menuRepository;
        private IRepository<Role> roleRepository;
        private IRepository<MetaTagListElement> listElementsRepository;
        private IRepository<FriendlyRoute> friendlyRoutesRepository;
        private IRepository<File> fileRepository;
 
        private Guid entryId;

        private RootMenuEntry menuEntryRoot;
        private ActionMenuEntry menuEntry1;
        private ActionMenuEntry menuEntry2;
        private ActionMenuEntry menuEntry3;
        private ActionMenuEntry menuEntry4;
        private ActionMenuEntry menuEntry5;

        protected override void Setup()
        {
            this.siteViewRepository = ServiceLocator.Current.GetInstance<IRepository<SiteView>>();
            this.menuEntryRepository = ServiceLocator.Current.GetInstance<IRepository<MenuEntry>>();
            this.menuRepository = ServiceLocator.Current.GetInstance<IRepository<Menu>>();
            this.roleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
            this.listElementsRepository = ServiceLocator.Current.GetInstance<IRepository<MetaTagListElement>>();
            this.friendlyRoutesRepository = ServiceLocator.Current.GetInstance<IRepository<FriendlyRoute>>();
            this.fileRepository = ServiceLocator.Current.GetInstance<IRepository<File>>();

        }

        [Test]
        public void SiteViewHasRoles()
        {
            var siteView = this.siteViewRepository.FindAll().ToList()[0];

            Assert.AreEqual(1, siteView.Roles.Count);
        }

        [Test]
        public void CanDeleteSiteViewWithCascade()
        {
            var menu1 = new Menu { Code = "Menú 1", Name = new CultureString("es", "Menú 1"), ModuleName = "Network" };
            var root = new RootMenuEntry { Active = true, Name = new CultureString("<string default=\"es\"><value lang=\"es\">Root</value></string>"), Parameters = "" };
            var entry1 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Gestión Usuarios</value></string>"), Parameters = "" };
            var entry2 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Ayuda</value></string>"), Position = 1, Parameters = "" };
            var entry3 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Alta usuario</value></string>"), Position = 2, Parameters = "" };
            var entry4 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Listado usuarios</value></string>") };
            var entry5 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Borrar usuarios</value></string>") };

            root.ChildEntries = new List<ActionMenuEntry> { entry1 };
            entry1.ChildEntries = new List<ActionMenuEntry> { entry2, entry3 };
            entry2.ChildEntries = new List<ActionMenuEntry> { entry4, entry5 };

            this.menuRepository.SaveOrUpdate(menu1);
            this.menuEntryRepository.SaveOrUpdate(entry5);
            this.menuEntryRepository.SaveOrUpdate(entry4);
            this.menuEntryRepository.SaveOrUpdate(entry3);
            this.menuEntryRepository.SaveOrUpdate(entry2);
            this.menuEntryRepository.SaveOrUpdate(entry1);
            this.menuEntryRepository.SaveOrUpdate(root);

            menu1.RootEntry = root;
            this.menuRepository.SaveOrUpdate(menu1);

            var site2 = new SiteView { Name = "Menú 2", Domain = "myDomain", Theme = "Tema2", MetaTitle = new CultureString("es","title"),MetaDescription = new CultureString("es","description")};
            site2.Menus.Add(menu1);
            site2.Roles.Add(this.roleRepository.FindAll().FirstOrDefault());
            this.siteViewRepository.SaveOrUpdate(site2);
            FlushAndEvict(site2);

            var sites = this.siteViewRepository.FindAll().ToList();
            var menus = this.menuRepository.FindAll().ToList();
            var menuEntries = this.menuEntryRepository.FindAll().ToList();

            Assert.AreEqual(2, sites.Count());
            Assert.AreEqual(2, menus.Count());
            Assert.AreEqual(12, menuEntries.Count());

            var site1 = sites[1];

            this.siteViewRepository.Delete(site1);
            FlushAndEvict(site1);

            Assert.AreEqual(1, this.siteViewRepository.FindAll().Count());
            Assert.AreEqual(1, this.menuRepository.FindAll().Count());
            Assert.AreEqual(6, this.menuEntryRepository.FindAll().Count());

            var site = this.siteViewRepository.FindAll().SingleOrDefault();
            this.siteViewRepository.Delete(site);
            FlushAndEvict(site);
        }

        [Test]
        public void TestMenuEntryRepository()
        {
            var menuEntryRepository = ServiceLocator.Current.GetInstance<IRepository<MenuEntry>>();
            var actionMenuEntryRepository = ServiceLocator.Current.GetInstance<IRepository<ActionMenuEntry>>();

            IList<MenuEntry> menuEntries = menuEntryRepository.FindAll().ToList();
            IList<ActionMenuEntry> actionMenuEntry = actionMenuEntryRepository.FindAll().ToList();

            var menuEntry = menuEntryRepository.Get(entryId);

            Assert.AreEqual(6, menuEntries.Count);
            Assert.AreEqual("Root", menuEntry.Name.SingleString);
            Assert.AreEqual(5, actionMenuEntry.Count);

            Assert.IsNotNull(menuEntries[0].Name);
        }


        [Test]
        public void CanDeleteMenuEntries()
        {
            var menuEntries = this.menuEntryRepository.FindAll().ToList();

            Assert.AreEqual(6, menuEntries.Count());

            var menux = menuEntryRepository.Get(menuEntry2.Id);
            menux.Parent.RemoveMenuEntry(menux);
            menuEntryRepository.Delete(menux);

            Assert.AreEqual(3, this.menuEntryRepository.FindAll().Count());
        }

        [Test]
        public void CanDeleteRootMenuEntry()
        {
            var entryRoot = menuEntryRepository.Get(entryId);

            var menu = menuRepository.FindOne(x => x.RootEntry == entryRoot);
            menu.RootEntry = null;
            menuRepository.SaveOrUpdate(menu);
            FlushAndEvict(menu);

            menuEntryRepository.Delete(entryRoot);

            Assert.AreEqual(0, menuEntryRepository.FindAll().ToList().Count);
        }

        [Test]
        public void CanDeleteMenu()
        {
            var menus = this.menuRepository.FindAll().ToList();

            Assert.AreEqual(1, menus.Count);

            var menu = menus[0];

            var menuRootMenuEntry = menu.RootEntry;

            menu.RootEntry = null;

            menuEntryRepository.Delete(menuRootMenuEntry);

            menuRepository.Delete(menu);

            FlushAndEvict(menu);

            Assert.AreEqual(0, menuRepository.FindAll().ToList().Count);
        }


        [Test]
        public void TestMenuRepository()
        {
            var menuRepository = ServiceLocator.Current.GetInstance<IRepository<Menu>>();

            IList<Menu> menus = menuRepository.FindAll().ToList();
            Menu menu1 = menuRepository.Get(1);

            Assert.AreEqual(1, menus.Count);
            Assert.IsNotNull(menus[0].RootEntry);
            Assert.IsNotNull(menu1);
            Assert.AreEqual(1, menus[0].RootEntry.ChildEntries.Count);
            Assert.AreEqual(2, menus[0].RootEntry.ChildEntries[0].ChildEntries.Count);
            Assert.AreEqual(2, menus[0].RootEntry.ChildEntries[0].ChildEntries[0].ChildEntries.Count);
            Assert.AreEqual(0, menus[0].RootEntry.ChildEntries[0].ChildEntries[0].ChildEntries[0].ChildEntries.Count);
            Assert.AreEqual(0, menus[0].RootEntry.ChildEntries[0].ChildEntries[0].ChildEntries[1].ChildEntries.Count);
            Assert.AreEqual(0, menus[0].RootEntry.ChildEntries[0].ChildEntries[1].ChildEntries.Count);

            //menuRepository.Delete(menu1);
        }

        [Test]
        public void TestSiteViewHasMenus()
        {
            var siteView = new SiteView() {Name = "site1", Theme = "AdminBlue", Domain = "admin", DateCreated = DateTime.Now, DateModified = DateTime.Now, Roles = new List<Role>(), IsDefault = false, IsProtected = false, Cultures = new List<CultureInfo>(), MetaDescription = new CultureString("desc"), MetaKeyWords = new List<MetaTagListElement>(), MetaTitle = new CultureString("title")};

            siteViewRepository.SaveOrUpdate(siteView);

            var role1 = new Role() { Code = "role1", Name = "Role1" };

            roleRepository.SaveOrUpdate(role1);
            this.FlushAndEvict(role1);

            var menu1 = new Menu() { Code = "menu1", Name = new CultureString("menu1"), SiteView = siteView, ModuleName = "core", ViewRoles = new List<Role>() { role1 } };
            var menu2 = new Menu() { Name = new CultureString("menu2") };

            var menuSaved = menuRepository.SaveOrUpdate(menu1);
            this.FlushAndEvict(siteView);
            this.FlushAndEvict(menuSaved);

            var siteViewSaved = siteViewRepository.FindOne(x => x.Name == "site1");

            Assert.AreEqual(siteViewSaved.Menus.Count, 1);
        }

        [Test]
        public void CanSetTitleDescriptionAndKeywordsFixture()
        {
            var site = this.siteViewRepository.FindAll().FirstOrDefault();

            site.MetaTitle = new CultureString("es", "Titulo SEO Modificado");
            site.MetaDescription = new CultureString("es", "Descripción SEO Modificado");

            var keyword1 = new MetaTagListElement() { Position = 1, Value = new CultureString("es", "Value 1") };
            var keyword2 = new MetaTagListElement() { Position = 2, Value = new CultureString("es", "Value 2") };

            site.MetaKeyWords.Add(keyword1);
            site.MetaKeyWords.Add(keyword2);


            this.siteViewRepository.SaveOrUpdate(site);
            this.FlushAndEvict(site);

            var siteSaved = this.siteViewRepository.FindAll().FirstOrDefault();

            Assert.AreEqual(siteSaved.MetaTitle.SingleString, "Titulo SEO Modificado");
            Assert.AreEqual(siteSaved.MetaDescription.SingleString, "Descripción SEO Modificado");
            Assert.AreEqual(2,site.MetaKeyWords.Count);
        }

        [Test]
        public void CanCreateFriendlyRouteFixture()
        {
            var staticContent1 = new File
            {
                Code = "sc1",
                Name = "File1",
                MimeType = "",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = "Descripción 1",
                RepositoryName = "Temp"
            };

            this.fileRepository.SaveOrUpdate(staticContent1);
            this.FlushAndEvict(staticContent1);

            var total = this.friendlyRoutesRepository.FindAll().Count();

            var route = new FriendlyRoute()
                            {
                                Action = "Render",
                                Controller = "File",
                                Content = staticContent1,
                                Area = "News",
                                Culture = "es",
                                Url = "Actualidad/Ultimas-noticias-deportes"
                            };

            this.friendlyRoutesRepository.SaveOrUpdate(route);

            Assert.AreEqual(total + 1, this.friendlyRoutesRepository.FindAll().Count());

        }

        [Test]
        public void GetFriendlyRouteFixture()
        {
            var staticContent1 = new File
            {
                Code = "sc1",
                Name = "File1",
                MimeType = "",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = "Descripción 1",
                RepositoryName = "Temp"
            };

            this.fileRepository.SaveOrUpdate(staticContent1);
            this.FlushAndEvict(staticContent1);

            var route = new FriendlyRoute()
            {
                Action = "Render",
                Controller = "File",
                Content = staticContent1,
                Area = "News",
                Culture = "es",
                Url = "Actualidad/Ultimas-noticias-deportes"
            };

            this.friendlyRoutesRepository.SaveOrUpdate(route);
            this.FlushAndEvict(route);

            var r = this.friendlyRoutesRepository.FindBySpec(new {Url = "Actualidad/Ultimas-noticias-deportes"}).FirstOrDefault();

            Assert.IsNotNull(r);
            Assert.AreEqual(route,r);
        }

        /// <summary>
        /// menu1 -> root -> entry1 -> entry2  -> entry4
        ///                         |         |-> entry5
        ///                         -> entry3
        /// </summary>
        protected override void CreateTestData()
        {
            var menuEntryRepository = ServiceLocator.Current.GetInstance<IRepository<MenuEntry>>();
            var menuRepository = ServiceLocator.Current.GetInstance<IRepository<Menu>>();
            var siteViewRepository = ServiceLocator.Current.GetInstance<IRepository<SiteView>>();
            var roleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();

            var tipo1 = new BaseContentType
                                        {
                                            Name = "Tipo1",
                                            Parent = null
                                        };

            //MenuEntry menuRoot = new RootMenuEntry
            menuEntryRoot = new RootMenuEntry
                                 {
                                     Active = true,
                                     Name = new CultureString("<string default=\"es\"><value lang=\"es\">Root</value></string>"),
                                     Parameters = ""
                                 };

            //menu1.RootEntry = root;

            menuEntry1 = new ActionMenuEntry
                            {
                                Active = true,
                                Name = new CultureString("<string default=\"es\"><value lang=\"es\">Gestión Usuarios</value></string>"),
                                Parameters = ""
                            };

            menuEntryRoot.ChildEntries = new List<ActionMenuEntry> { menuEntry1 };

            menuEntry2 = new ActionMenuEntry
                             {
                                 Active = true,
                                 Name = new CultureString("<string default=\"es\"><value lang=\"es\">Ayuda</value></string>"),
                                 //Parent = entry1,
                                 Position = 1,
                                 Parameters = "",
                                 ActionName = "View"
                             };

            menuEntry1.ChildEntries = new List<ActionMenuEntry> { menuEntry2 };

            menuEntry3 = new ActionMenuEntry
                             {
                                 Active = true,
                                 Name = new CultureString("<string default=\"es\"><value lang=\"es\">Alta usuario</value></string>"),
                                 //Parent = entry1,               
                                 Position = 2,
                                 Parameters = ""
                             };

            menuEntry1.ChildEntries.Add(menuEntry3);

            menuEntry4 = new ActionMenuEntry
                             {
                                 Active = true,
                                 Name = new CultureString("<string default=\"es\"><value lang=\"es\">Listado usuarios</value></string>"),
                                 //Parent = entry2,
                                 ControllerName = "TestController",
                                 Position = 3,
                                 Parameters = "orderby=name"
                             };

            menuEntry2.ChildEntries = new List<ActionMenuEntry> { menuEntry4 };

            menuEntry5 = new ActionMenuEntry
                             {
                                 Active = true,
                                 Name = new CultureString("<string default=\"es\"><value lang=\"es\">Borrar usuarios</value></string>"),
                                 //Parent = entry2,                
                                 ActionName = "Delete",
                                 Parameters = ""
                             };

            menuEntry2.ChildEntries.Add(menuEntry5);



            menuEntryRepository.SaveOrUpdate(menuEntry5);
            this.FlushAndEvict(menuEntry5);
            menuEntryRepository.SaveOrUpdate(menuEntry4);
            this.FlushAndEvict(menuEntry4);
            menuEntryRepository.SaveOrUpdate(menuEntry3);
            this.FlushAndEvict(menuEntry3);
            menuEntryRepository.SaveOrUpdate(menuEntry2);
            this.FlushAndEvict(menuEntry2);
            menuEntryRepository.SaveOrUpdate(menuEntry1);
            this.FlushAndEvict(menuEntry1);

            menuEntryRepository.SaveOrUpdate(menuEntryRoot);
            this.FlushAndEvict(menuEntryRoot);

            entryId = menuEntryRoot.Id;

            var roleAll = new Role() { Code = Role.All, Name = "Todos"};
            roleRepository.SaveOrUpdate(roleAll);
            this.FlushAndEvict(roleAll);
            
            var menu1 = new Menu
            {
                Name = new CultureString("es", "Menú 1"),
                ViewRoles = new List<Role>() { roleAll },
                Code = "Menú 1",
                ModuleName = "Network",
                RootEntry = menuEntryRoot

            };

            menuRepository.SaveOrUpdate(menu1);
            this.FlushAndEvict(menu1);


            var role1 = new Role { Name = "role1", Code = "R1" };
            roleRepository.SaveOrUpdate(role1);
            this.FlushAndEvict(role1);

            var site1 = new SiteView { Name = "Menú 1", Domain = "myDomain", Theme = "Tema1" };
            site1.MetaTitle = new CultureString("es", "Titulo SEO");
            site1.MetaDescription = new CultureString("es", "Descripción SEO");

            site1.Roles.Add(role1);
            site1.Menus.Add(menu1);
            siteViewRepository.SaveOrUpdate(site1);
            this.FlushAndEvict(site1);
        }
    }
}