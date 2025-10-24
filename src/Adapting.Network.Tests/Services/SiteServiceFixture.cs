namespace Adapting.Network.Tests.Services
{
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;
    using Common.Data;
    using Adapting.Core.Portal;
    using Common.Culture;
    using Common.Util;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class SiteServiceFixture
    {
        private MockRepository mocks;

        private IRepository<Menu> menuRepository;
        private IRepository<MenuEntry> menuEntryRepository;
        private IRepository<ActionMenuEntry> actionMenuEntryRepository;
        private IRepository<SiteView> siteViewRepository;
        private IRepository<FriendlyRoute> friendlyRoutesRepository;
        private IRepository<MetaTagListElement> metaTagListElementRepository;
        private SiteService service;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            menuRepository = mocks.StrictMock<IRepository<Menu>>();
            menuEntryRepository = mocks.StrictMock<IRepository<MenuEntry>>();
            siteViewRepository = mocks.StrictMock<IRepository<SiteView>>();
            actionMenuEntryRepository = mocks.StrictMock<IRepository<ActionMenuEntry>>();
            this.friendlyRoutesRepository = mocks.StrictMock<IRepository<FriendlyRoute>>();
            this.metaTagListElementRepository = mocks.StrictMock<IRepository<MetaTagListElement>>();

            service = new SiteService(menuRepository, menuEntryRepository, siteViewRepository, actionMenuEntryRepository, null, this.friendlyRoutesRepository,metaTagListElementRepository);
        }

        [Test]
        public void CanFindMenuTest()
        {
            IList<Menu> expectedMenus = new List<Menu>();

            var expectedMenu1 = new Menu { Code = "Menu1" };
            var expectedMenu2 = new Menu { Code = "Menu2" };

            expectedMenus.Add(expectedMenu1);
            expectedMenus.Add(expectedMenu2);

            using (mocks.Record())
            {
                Expect.Call(menuRepository.FindAll()).Return(expectedMenus.AsQueryable());
                Expect.Call(menuRepository.Get(1)).Return(expectedMenu1);
                Expect.Call(menuRepository.Get(2)).Return(expectedMenu2);
            }

            using (mocks.Playback())
            {
                var menus = service.FindAllMenus();
                Menu menu1 = service.GetMainMenu();
                Menu menu2 = service.GetMenu(2);

                Assert.AreEqual(expectedMenus, menus);
                Assert.AreEqual(expectedMenus[0], menu1);
                Assert.AreEqual(expectedMenus[1], menu2);
            }
        }

        [Test]
        public void CanCreateGetAndDeleteMenus()
        {
            var site1 = new SiteView { Name = "site1" };

            var rootEntry = new RootMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry1</value></string>"), Active = true };

            var m1 = new Menu { Code = "Menu1", SiteView = site1, RootEntry = rootEntry };
            var m2 = new Menu { Code = "Menu2", SiteView = site1, RootEntry = rootEntry };

            m1.GetType().GetProperty("Id").SetValue(m1, 1, null);
            m2.GetType().GetProperty("Id").SetValue(m2, 2, null);

            var menus = new List<Menu> { m1, m2 };

            using (mocks.Record())
            {
                Expect.Call(menuRepository.SaveOrUpdate(m1)).Return(m2);
                Expect.Call(menuRepository.Get(1)).IgnoreArguments().Return(m2).Repeat.Twice();

                Expect.Call(() => menuRepository.Delete(m1)).IgnoreArguments().Repeat.Twice();

                Expect.Call(siteViewRepository.SaveOrUpdate(site1)).IgnoreArguments().Repeat.Twice();
            }

            using (mocks.Playback())
            {
                var menu1 = service.SaveMenu(m1);
                var menu2 = service.GetMenu(menu1.Id);
                service.DeleteMenu(menu1.Id);
                service.DeleteMenu(menu1);

                Assert.AreNotEqual(menu1, m1);
                Assert.AreEqual(menu2, menu1);
            }
        }

        [Test]
        public void CanFindMenuEntriesTest()
        {
            IList<MenuEntry> expectedMenuEntries = new List<MenuEntry>();

            expectedMenuEntries.Add(new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Menu1</value></string>") });
            expectedMenuEntries.Add(new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">Menu2</value></string>") });

            using (mocks.Record())
            {
                Expect.Call(menuEntryRepository.FindAll()).Return(expectedMenuEntries.AsQueryable());
            }

            using (mocks.Playback())
            {
                IList<MenuEntry> entries1 = service.FindAllMenuEntries();

                Assert.AreEqual(expectedMenuEntries, entries1);
            }
        }

        [Test]
        public void CanCreateGetUpdateAndDeleteMenuEntries()
        {
            var me1 = new RootMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry1</value></string>"), Active = true };
            var me2 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry2</value></string>"), Parent = me1, Active = true };

            using (mocks.Record())
            {
                Expect.Call(menuEntryRepository.SaveOrUpdate(me1)).Return(me2);
                Expect.Call(menuEntryRepository.Get(1)).IgnoreArguments().Return(me2).Repeat.Twice();
                Expect.Call(() => menuEntryRepository.Delete(me2)).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                MenuEntry entry1 = service.SaveMenuEntry(me1);
                MenuEntry entry2 = service.GetMenuEntry(entry1.Id);

                service.DeleteMenuEntry(entry1.Id);
                service.DeleteMenuEntry(entry1);

                Assert.AreNotEqual(entry1, me1);
                Assert.AreEqual(entry2, entry1);
            }
        }


        [Test]
        public void CanFindSiteViewTest()
        {
            IList<SiteView> expectedSiteViews = new List<SiteView>();

            var expectedSiteView1 = new SiteView { Name = "SiteView1" };
            var expectedSiteView2 = new SiteView { Name = "SiteView2" };

            expectedSiteViews.Add(expectedSiteView1);
            expectedSiteViews.Add(expectedSiteView2);

            using (mocks.Record())
            {
                Expect.Call(siteViewRepository.FindAll()).Return(expectedSiteViews.AsQueryable());
                Expect.Call(siteViewRepository.Get(1)).Return(expectedSiteView1);
                Expect.Call(siteViewRepository.Get(2)).Return(expectedSiteView2);
            }

            using (mocks.Playback())
            {
                IList<SiteView> siteViews = service.FindAllSiteViews();
                SiteView siteView1 = service.GetSiteView(1);
                SiteView siteView2 = service.GetSiteView(2);

                Assert.AreEqual(expectedSiteViews, siteViews);
                Assert.AreEqual(expectedSiteViews[0], siteView1);
                Assert.AreEqual(expectedSiteViews[1], siteView2);
            }
        }

        [Test]
        public void CanGetMenuByMenuEntry()
        {
            var me1 = new RootMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry1</value></string>"), Active = true };
            var me2 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry2</value></string>"), Parent = me1, Active = true };
            var me3 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry3</value></string>"), Parent = me2, Active = true };

            var expected = new Menu { Code = "Menu1", RootEntry = me1 };

            var menus = new List<Menu> { expected };

            using (mocks.Record())
            {
                Expect.Call(menuRepository.FindAll()).Return(menus.AsQueryable());
            }

            using (mocks.Playback())
            {
                var menu = service.GetMenu(me3);

                Assert.AreEqual(expected, menu);
            }
        }


        [Test]
        public void CanCreateGetAndDeleteSiteViews()
        {
            var m1 = new Menu { Code = "Menu1" };
            var m2 = new Menu { Code = "Menu2" };
            IList<Menu> menus = new List<Menu> { m1, m2 };

            var s1 = new SiteView { Name = "Site1", Theme = "tema1" };
            var s2 = new SiteView { Name = "Site2", Theme = "tema2" };

            s1.GetType().GetProperty("Id").SetValue(s1, 1, null);
            s2.GetType().GetProperty("Id").SetValue(s2, 2, null);

            foreach (Menu menu in menus)
            {
                s1.Menus.Add(menu);
            }

            using (mocks.Record())
            {
                Expect.Call(siteViewRepository.SaveOrUpdate(s1)).Return(s2);
                Expect.Call(siteViewRepository.Get(1)).IgnoreArguments().Return(s2).Repeat.Twice();
                Expect.Call(() => siteViewRepository.Delete(s2)).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                SiteView site1 = service.SaveSiteView(s1);
                SiteView site2 = service.GetSiteView(site1.Id);
                service.DeleteSiteView(site1.Id);
                service.DeleteSiteView(site1);

                Assert.AreNotEqual(site1, s1);
                Assert.AreEqual(site2, site1);
                Assert.AreEqual(2, s1.Menus.Count);
                Assert.AreEqual("tema2", site2.Theme);
            }
        }

        [Test]
        public void CanGetMenuEntryByPosition()
        {
            var menu = new Menu { Code = "Menu1" };

            var me1 = new RootMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry1</value></string>"), Active = true };
            var me2 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry2</value></string>"), Parent = me1, Active = true };
            var me3 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry3</value></string>"), Position = 1, Parent = me2, Active = true };
            var me4 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry4</value></string>"), Position = 2, Parent = me2, Active = true };
            var me5 = new ActionMenuEntry { Name = new CultureString("<string default=\"es\"><value lang=\"es\">entry5</value></string>"), Position = 3, Parent = me2, Active = true };

            menu.RootEntry = me1;
            me1.ChildEntries.Add(me2);
            me2.ChildEntries.Add(me3);
            me2.ChildEntries.Add(me4);
            me2.ChildEntries.Add(me5);

            using (mocks.Record())
            {

            }
            using (mocks.Playback())
            {
                MenuEntry entry = service.GetMenuEntryByPosition(me2, 2);

                Assert.AreEqual("entry4", entry.Name.SingleString);
            }
        }

        /// <summary>
        /// Le paso un culturestring con 3 idiomas y tiene que sacar un listado con 3 rutas amigables.
        /// </summary>
        [Test]
        public void CreateFiendlyRoutesFromCultureStringFixture()
        {

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var values = new Dictionary<string, string>();

                var stringval = "Проверить URL";
                var expectedString = stringval.SanitizeUrl();

                values.Add("es", "una url de prueba");
                values.Add("en-US", "a test url");
                values.Add("de", "ein Test url");
                values.Add("ru-RU", stringval);

                var content = new TestFriendlyContent();

                content.FriendlyUrl = new CultureString(values, "es");

                var urls = service.SanitazeFriendlyUrls(content.FriendlyUrl);

                Assert.AreEqual(4, urls.Count);
                Assert.IsTrue(urls.ContainsKey("ru-RU"));
                Assert.AreEqual(urls["ru-RU"], expectedString);
            }

        }

        /// <summary>
        /// El objetivo de este test es pasarle una ruta de varios niveles separados por "/" con caracteres raros y optener una ruta amigable q no rompa el funcionamiento de Abox
        /// </summary>
        [Test]
        public void CreateFriendlyRoutes_SubLevelsUrl_ReturnsUrl()
        {
            using (mocks.Record())
            {
                
            }

            using (mocks.Playback())
            {
                var values = new Dictionary<string, string>();

                var level1 = "primer nivel";
                var level2 = "ª!·$%&(level  2)";
                var level3 = "ein Test url";

                var url = string.Format("{0}/{1}/{2}", level1, level2, level3);

                var sanitizeUrl = string.Format("{0}/{1}/{2}", level1.SanitizeUrl(),
                                                level2.SanitizeUrl(), level3.SanitizeUrl());


                values.Add("es", url);
                values.Add("en",string.Empty);

                var content = new TestFriendlyContent();

                content.FriendlyUrl = new CultureString(values, "es");

                var urls = service.SanitazeFriendlyUrls(content.FriendlyUrl);

                Assert.AreEqual(2, urls.Count);
                Assert.IsTrue(urls.ContainsKey("es"));
                Assert.AreEqual(urls["en"], sanitizeUrl);
            }
        }

        [Test]
        public void UpadateSiteThemeColorTemplate()
        {
            var themePath = "TestItems/Themes/Admin/";

            var themeConfig = themePath + "theme.config";

            var colorTemplatePath = themePath + "color-template.css";

            var softColor = System.Drawing.ColorTranslator.FromHtml("#111111");

            var strongColor = System.Drawing.ColorTranslator.FromHtml("#222222");

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var templateContent = System.IO.File.ReadAllText(colorTemplatePath);

                Assert.IsTrue(templateContent.Contains("{gradient1}"));
                
                Assert.IsTrue(service.UpadateSiteThemeColorTemplate(themePath, softColor, strongColor));

                var colorCssContent = System.IO.File.ReadAllText(colorTemplatePath.Replace("-template", string.Empty));

                Assert.IsFalse(colorCssContent.Contains("{gradient1}"));                

            }            
        }

        [Test]
        public void GetGradients_TwoGradients_SameColors()
        {
            var softColor = System.Drawing.ColorTranslator.FromHtml("#111111");

            var strongColor = System.Drawing.ColorTranslator.FromHtml("#222222");

            var gradients = new List<Color>();

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                gradients = service.GetGradients(softColor, strongColor, 2).ToList();
            }

            Assert.IsTrue(gradients.Count == 2);

            Assert.AreEqual(gradients[0].Name, softColor.Name);
            Assert.AreEqual(gradients[1].Name, strongColor.Name);
        }

        [Test]
        public void GetGradients_ThreeGradients_Colors()
        {
            var softColor = System.Drawing.ColorTranslator.FromHtml("#111111");

            var strongColor = System.Drawing.ColorTranslator.FromHtml("#888888");

            var gradients = new List<Color>();

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                gradients = service.GetGradients(softColor, strongColor, 3).ToList();
            }

            Assert.IsTrue(gradients.Count == 3);

            Assert.AreEqual(gradients[0].Name, softColor.Name);
            
            //Assert.AreEqual(gradients[1].Name, "ff222222");

            Assert.AreEqual(gradients[2].Name, strongColor.Name);
        }

        [TearDown]
        public void Teardown()
        {
            mocks.VerifyAll();
        }


        private class TestFriendlyContent : StaticContent, IHasFriendlyUrl
        {
            public override string Reference
            {
                get { return "staticcontent"; }
            }

            /// <summary>
            /// Ruta amigable en varios idiomas.
            /// </summary>
            public CultureString FriendlyUrl { get; set; }

            /// <summary>
            /// Determina si el contenido tiene una ruta amigable relacionada.
            /// </summary>
            public bool HasFriendlyUrl { get; set; }
        }
    }
}
