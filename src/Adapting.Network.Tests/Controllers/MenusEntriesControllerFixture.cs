namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Network.Web.Controllers;
    using Network.Web.Models.Portal;
    using Castle.MicroKernel.Registration;
    using NUnit.Framework;

    [TestFixture]
    public class MenuEntriesControllerFixture : NetworkBaseControllerFixture
    {
        private MenuEntriesController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<MenuEntriesController>());

            controller = Container.Resolve<MenuEntriesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CreateMenuEntryActionTest()
        {
            var menuEntry = this.GetMenuEntry(this.Form);

            this.Form["target"] = "_blank";
            this.Form["url"] = "www.adapting.com";
            this.Form["es-ES-name"] = "Entry";
            this.Form["en-GB-name"] = "Entry";
            this.Form["type"] = "External";

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Create(this.Form);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void NewMenuEntryActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuEntryViewModel)));
            }
        }

        [Test]
        public void EditMenuEntryActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(Guid.NewGuid()) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuEntryViewModel)));
            }
        }

        [Test]
        public void UpdateMenuEntryActionTest()
        {
            var menuEntry = this.GetMenuEntry(this.Form);

            this.Form["es-ES-name"] = "test";
            this.Form["en-GB-name"] = "test";

            this.Form["menuId"] = "1";
            this.Form["target"] = "_blank";
            this.Form["url"] = "www.adapting.com";
            this.Form["type"] = "External";

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                Builder.InitializeController(controller);

                var result = controller.Update(Guid.NewGuid(), this.Form);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteMenuEntryTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(Guid.NewGuid()) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowMenuEntryActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(Guid.NewGuid()) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuEntryViewModel)));
            }
        }

        [Test]
        public void ListMenuEntryActionTest()
        {
            IList<MenuEntry> expected = SiteService.FindAllMenuEntries();

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo() { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuEntryViewModel)));
                Assert.That(((MenuEntryViewModel)result.ViewData.Model).Items, Is.EqualTo(expected));
            }
        }

        private MenuEntry GetMenuEntry(NameValueCollection values)
        {
            var menuEntry = SiteService.GetMenuEntry(Guid.Empty);

            values["es-ES-name"] = menuEntry.Name.SingleString;
            values["menuId"] = "1";
            values["parentId"] = "00D16069-D31C-4172-9F73-8BF2DE17AF17";

            return menuEntry;
        }
    }
}
