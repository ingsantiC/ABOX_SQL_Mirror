namespace Adapting.Network.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Net;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Models.Portal;
    using Network.Controllers;
    using NUnit.Framework;
    using Network.Web.Controllers;
    using Rhino.Mocks;

    [TestFixture]
    public class MenusControllerFixture : NetworkBaseControllerFixture
    {
        private MenusController controller;
        private WebRequest webRequest;

        [SetUp]
        public void SetupFixture()
        {
            webRequest = Mocks.DynamicMock<WebRequest>();

            Container.Kernel.Register(Component.For(typeof (WebRequest)).Named("WebRequest").Instance(webRequest));
            
            Container.Register(Component.For<MenusController>());

            SetupResult
                .For(ConfigurationServiceMock.GetConfigurationEntry("Core", "defaultSiteView"))
                .Return(new ConfigurationEntry { Value = "site1" });

            Mocks.Replay(ConfigurationServiceMock);

            this.controller = Container.Resolve<MenusController>();

            this.Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CreateMenuActionTest()
        {
            MenuFormViewModel model;
            
            using (Mocks.Record())
            {
                model = this.GetModel();
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.Resource("Messages, NewOK"), controller.TempData["success"], "Mensaje esperado");
            }
        }

        [Test]
        public void NewMenuActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                controller.Request.QueryString.Add("siteviewId", "1");
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuFormViewModel)));
            }
        }

        [Test]
        public void EditMenuActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(new MenuFormViewModel{ Id = 1}) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuFormViewModel)));
            }
        }

        [Test]
        public void UpdateMenuActionTest()
        {
            var model = this.GetModel();

            model.Id = 1;
            model.Item.Code = "Test";

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.Resource("Messages, EditOK"), controller.TempData["success"], "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteMenuTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(new MenuFormViewModel {Id = 1}) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowMenuActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(new MenuFormViewModel {Id = 1}) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuFormViewModel)));
            }
        }

        [Test]
        public void ListMenuActionTest()
        {
            IEnumerable<Menu> expected = SiteService.GetMenus();

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var binder = new MvcContrib.TestHelper.TestControllerBuilder();

                binder.InitializeController(controller);

                controller.Request.QueryString.Add("siteview", "0");

                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MenuListViewModel)));
                Assert.That(((MenuListViewModel) result.ViewData.Model).Items, Is.EqualTo(expected));
            }
        }

        private Menu GetMenu(NameValueCollection values)
        {
            var menu = SiteService.GetMenu(1);

            values["code"] = menu.Code;
            values["name"] = menu.Name.SingleString;
            
            var route = menu.DefaultRoute.Split('/');
            values["controllerName"] = route[0];

            var action = route[1].Split('?');
            values["actionName"] = action[0];
            values["parameters"] = action[1];

            return menu;
        }

        private MenuFormViewModel GetModel()
        {
            var menu = SiteService.GetMenu(1);

            var route = menu.DefaultRoute.Split('/');
            var controllerName = route[0];

            var actionName = route[1].Split('?')[0];
            var parameters = route[1].Split('?')[1];
            
            var model = new MenuFormViewModel
                            {
                                SiteViewId = 1,
                                Item = menu,
                                ActionName = actionName,
                                ControllerName = controllerName,
                                Parameters = parameters
                            };

            return model;
        }
    }
}
