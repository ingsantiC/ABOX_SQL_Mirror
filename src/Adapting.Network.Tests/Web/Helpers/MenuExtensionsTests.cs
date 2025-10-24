namespace Adapting.Network.Tests.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Providers;
    using Adapting.Core.Web.Settings;

    using Castle.MicroKernel.Registration;
    
    using Common.Culture;
    
    using Network.Web.Helpers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class MenuExtensionsTests : ComplexTestBase
    {
        private MockRepository mock;
        private ISiteService siteService;

        private ICoreSettings CoreSettings { get; set; }

        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();
            siteService = mock.DynamicMock<ISiteService>();
            this.Container.Kernel.Register(Component.For<ISiteService>().Instance(siteService));

            CoreSettings = mock.DynamicMock<ICoreSettings>();

            Container.Kernel.Register(Component.For<ICoreSettings>().Instance(this.CoreSettings));
        }

        [Test]
        public void GenerateLinkWithActionMenuEntry()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var entry = new ActionMenuEntry { ActionName = "Test", Active = true, ControllerName = "Test", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Test</value></string>") };

            var result = helper.MenuEntryLink(entry);

            Assert.IsNotEmpty(result);
            //// Assert.IsTrue(result.Contains("Test/Test"));
        }

        [Test]
        public void GenerateLinkWithUrlMenuEntry()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var entry = new ActionMenuEntry { Url = "http://localhost",LinkType = MenuLinkType.External,Target = "_blank", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Test</value></string>") };

            var result = helper.MenuEntryLink(entry);

            Assert.IsNotEmpty(result);
            Assert.IsTrue(result.Contains(entry.Url));
            Assert.IsTrue(result.Contains(entry.Target));
        }

        [Test]
        public void GenerateLinkWithUnknownMenuEntryShouldReturnEmptyString()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var mocks = new MockRepository();

            var entry = mocks.DynamicMock<MenuEntry>();

            using (mocks.Record())
            {
                SetupResult.For(entry.Name).Return(new CultureString("<string default=\"es\"><value lang=\"es\">Test</value></string>"));
            }

            using (mocks.Playback())
            {
                var result = helper.MenuEntryLink(entry);

                Assert.IsNotNull(result);
                Assert.IsEmpty(result);
            }
        }

        [Test]
        public void LeftMenu_WithOneLevel_ReturnsListItem()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var mocks = new MockRepository();

            var role = new Role {Code = "r1"};

            var entry = new RootMenuEntry
                            {
                                ViewRoles = new List<Role> {role},
                                Name = new CultureString("es-ES", "root")
                            };

            entry.AddMenuEntry(new ActionMenuEntry
                                   {
                                       ViewRoles = new List<Role> { role },
                                       Name = new CultureString("es-ES", "leaf")
                                   });

            //var user = new User();
            var user = new GenericPrincipal(new GenericIdentity("user"), new[] {"r1"});

            using (mocks.Record())
            {
                Expect.Call(CoreSettings.MenuConfig).Return(new Guid[]{Guid.NewGuid()});
            }

            using (mocks.Playback())
            {
                var result = MenuExtensions.LeftMenu(helper, user, entry);

                Assert.IsNotNull(result);
                Assert.That(result, Is.EqualTo("<li id=\"rootmenuEntry-00000000-0000-0000-0000-000000000000\"><a class=\"nodespliega\" href=\"\" onclick=\"javascript:onBeforeRedirect(&quot;00000000-0000-0000-0000-000000000000&quot;);\">leaf</a></li>"));
            }
        }

        [Test]        
        public void LeftMenu_WithTwoEntriesWithPermission_ReturnsTwoEntries()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var role1 = new Role { Code = "r1" };
            var role2 = new Role { Code = "r2" };

            var rootEntry = new RootMenuEntry
            {
                ViewRoles = new List<Role> { role1 },
                Name = new CultureString("es-ES", "root")
            };

            rootEntry.AddMenuEntry(new ActionMenuEntry
            {
                ViewRoles = new List<Role> { role1 },
                Name = new CultureString("es-ES", "leaf1")
            });

            rootEntry.AddMenuEntry(new ActionMenuEntry
            {
                ViewRoles = new List<Role> { role2 },
                Name = new CultureString("es-ES", "leaf2")
            });

            rootEntry.AddMenuEntry(new ActionMenuEntry
            {
                ViewRoles = new List<Role> { role1 },
                Name = new CultureString("es-ES", "leaf3")
            });

            //var user = new User();
            var user = new GenericPrincipal(new GenericIdentity("user"), new[] { "r1" });

            using (mock.Record())
            {
                Expect.Call(CoreSettings.MenuConfig).Return(new [] { Guid.NewGuid() });
            }

            using (mock.Playback())
            {
                var result = MenuExtensions.LeftMenu(helper, user, rootEntry);

                Assert.IsNotNull(result);

                Assert.That(result, Is.EqualTo("<li id=\"rootmenuEntry-00000000-0000-0000-0000-000000000000\"><a class=\"nodespliega\" href=\"\" onclick=\"javascript:onBeforeRedirect(&quot;00000000-0000-0000-0000-000000000000&quot;);\">leaf1</a></li><li id=\"rootmenuEntry-00000000-0000-0000-0000-000000000000\"><a class=\"nodespliega\" href=\"\" onclick=\"javascript:onBeforeRedirect(&quot;00000000-0000-0000-0000-000000000000&quot;);\">leaf3</a></li>"));
            }
        }
        
        [Test]
        public void LeftMenu_WithTwoLevel_ReturnsNestedList()
        {                   
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            helper.ViewContext.HttpContext.Request.BackToRecord(BackToRecordOptions.None);
            SetupResult.For(helper.ViewContext.HttpContext.Request.RawUrl).Return("http://www.adapting.com/");
            helper.ViewContext.HttpContext.Request.Replay();

            var moduleProvider = mock.DynamicMock<IModuleProvider>();

            this.Container.Kernel.Register(Component.For<IModuleProvider>().Instance(moduleProvider));

            var role = new Role {Code = "r1"};

            var entry = new RootMenuEntry
                            {
                                ViewRoles = new List<Role> {role},
                                Name = new CultureString("es-ES", "Menu")
                            };

            var actionMenuEntry = new ActionMenuEntry
                                      {
                                          ControllerName = "Users",
                                          ActionName = "List",
                                          Parent = entry,
                                          ViewRoles = new List<Role> {role},
                                          Name = new CultureString("es-ES", "SubMenu")
                                      };

            actionMenuEntry.AddMenuEntry(new ActionMenuEntry
                                             {
                                                 ViewRoles = new List<Role> {role},
                                                 Name = new CultureString("es-ES", "leaf")
                                             });

            entry.AddMenuEntry(actionMenuEntry);

            //var user = new User();
            var user = new GenericPrincipal(new GenericIdentity("user"), new[] { "r1" });

            using (mock.Record())
            {
                Expect.Call(CoreSettings.MenuConfig).Return(new Guid[] { Guid.NewGuid() });
            }

            using (mock.Playback())
            {
                var result = MenuExtensions.LeftMenu(helper, user, entry);

                Assert.IsNotNull(result);
                Assert.That(result, Is.EqualTo("<li id=\"rootmenuEntry-00000000-0000-0000-0000-000000000000\"><a href=\"\" onclick=\"javascript:onBeforeRedirect(&quot;00000000-0000-0000-0000-000000000000&quot;);\">SubMenu</a><a href=\"javascript:DisplayMenu('00000000-0000-0000-0000-000000000000');\" class=\"despliega\">&nbsp;</a><ul style=\"display:none;\"><li class=\"\" id=\"li00000000-0000-0000-0000-000000000000\"><a href=\"\">leaf</a></li></ul></li>"));
            }
        }

        [Test]
        public void IsMenuEntryVisible_UserNotRegisteredWithPublicMenuEntry_True()
        {
            var role = new Role() { Code = Role.All };

            var user = new GenericPrincipal(new GenericIdentity("user"), new string[]{});

            var entry = new RootMenuEntry
                            {
                                ViewRoles = new List<Role> { role },
                                Name = new CultureString("es-ES", "Menu")
                            };

            Assert.IsTrue(MenuExtensions.IsMenuEntryVisible(user, entry, false));
        }

        [Test]
        public void IsMenuEntryVisible_UserRegisteredWithPublicMenuEntry_True()
        {
            var role = new Role() { Code = Role.All };
            
            var user = new GenericPrincipal(new GenericIdentity("user"), new string[] { Role.Admin });

            var entry = new RootMenuEntry
            {
                ViewRoles = new List<Role> { role },
                Name = new CultureString("es-ES", "Menu")
            };

            Assert.IsTrue(MenuExtensions.IsMenuEntryVisible(user, entry, false));
        }

        [Test]
        public void IsMenuEntryVisible_PassiveUserWithPrivateMenuEntry_False()
        {            
            var roleAdmin = new Role() { Code = Role.Admin };

            var user = new GenericPrincipal(new GenericIdentity("user"), new string[] { Role.Passive });

            var entry = new RootMenuEntry
            {
                ViewRoles = new List<Role> { roleAdmin },
                Name = new CultureString("es-ES", "Menu")
            };

            Assert.IsFalse(MenuExtensions.IsMenuEntryVisible(user, entry, false));
        }

        [Test]
        public void IsMenuEntryVisible_PassiveUserWithAllowedMenuEntry_True()
        {
            var rolePassive = new Role() { Code = Role.Passive };

            var user = new GenericPrincipal(new GenericIdentity("user"), new string[] { Role.Passive });

            var entry = new RootMenuEntry
            {
                ViewRoles = new List<Role> { rolePassive },
                Name = new CultureString("es-ES", "Menu")
            };

            Assert.IsTrue(MenuExtensions.IsMenuEntryVisible(user, entry, false));
        }
    }
}
