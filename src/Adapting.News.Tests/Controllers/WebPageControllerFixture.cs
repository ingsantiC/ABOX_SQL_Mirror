namespace Adapting.News.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Membership;
    using Core.Portal;
    using Core.Template;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Network.Services;
    using News.Controllers;
    using Domain;
    using Models;
    using Castle.MicroKernel.Registration;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class WebPageControllerFixture : NewsBaseControllerFixture
    {
        private WebPagesController controller;

        private ITemplateService TemplateService;
        private IContentService ContentService;
        private ISiteService SiteService { get; set; }
        private INewsSettings NewsSettings { get; set; }

        private IAuthenticationService AuthenticationService { get; set; }
        private new IUserService UserService { get; set; }

        [SetUp]
        public void WebPageTypeControllerFixtureSetup()
        {
            NewsSettings = Mocks.DynamicMock<INewsSettings>();

            TemplateService = Mocks.DynamicMock<ITemplateService>();
            ContentService = Mocks.DynamicMock<IContentService>();
            SiteService = Mocks.DynamicMock<ISiteService>();
            AuthenticationService = Mocks.DynamicMock<IAuthenticationService>();
            UserService = Mocks.DynamicMock<IUserService>();

            Container.Kernel.Register(Component.For<ITemplateService>().Instance(this.TemplateService));
            Container.Kernel.Register(Component.For<IContentService>().Instance(this.ContentService));
            Container.Kernel.Register(Component.For<INewsSettings>().Instance(this.NewsSettings));
            Container.Kernel.Register(Component.For<ISiteService>().Instance(this.SiteService));
            Container.Kernel.Register(Component.For<IAuthenticationService>().Instance(AuthenticationService));
            Container.Kernel.Register(Component.For<IUserService>().Instance(UserService));

            Container.Register(Component.For<WebPagesController>());

            controller = Container.Resolve<WebPagesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewWebPageTypeActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.FindAllNotBlockedWebPageType()).IgnoreArguments().Return(
                   new List<WebPageType>().AsQueryable());

                Expect.Call(CategoryService.FindAllCategories<WebPageCategory>()).IgnoreArguments().Return(new List<WebPageCategory>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageFormViewModel)));
            }
        }

        [Test]
        public void EditWebPageTypeActionTest()
        {
            var model = new WebPageFormViewModel
            {
                Id = Guid.NewGuid()
            };



            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.GetWebPage(Guid.Empty)).IgnoreArguments().Return(webPage);
                Expect.Call(WebManagerService.FindAllNotBlockedWebPageType()).IgnoreArguments().Return(new List<WebPageType>().AsQueryable());
                Expect.Call(CategoryService.FindAllCategories<WebPageCategory>()).IgnoreArguments().Return(new List<WebPageCategory>().AsQueryable());


            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageFormViewModel)));
                Assert.That((result.ViewData.Model as WebPageFormViewModel).Item.Body.SingleString, Is.EqualTo("Cuerpo de la página"));
            }
        }

        [Test]
        public void SaveWebPageActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new WebPageFormViewModel
            {
                Id = guid,
                Item = webPage
            };
            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.GetWebPage(Guid.Empty)).IgnoreArguments().Return(webPage);
               Expect.Call(ContentService.FindContentsByCodeExceptActualContent("code", Guid.Empty)).IgnoreArguments().
                    Return(new List<StaticContent>());
                bool isvalid;
                Expect.Call(SiteService.ValidateFriendlyUrls<IHasFriendlyUrl>(webPage, null, out isvalid)).OutRef(true).Return(new List<string>());
            }

            using (Mocks.Playback())
            {
                
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteWebPageTypeTest()
        {
            var guid = Guid.NewGuid();
            var model = new WebPageFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.GetWebPage(Guid.Empty)).IgnoreArguments().Return(webPage);
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowWebPageTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new WebPageFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.GetWebPage(Guid.Empty)).IgnoreArguments().Return(webPage);
                Expect.Call(WebManagerService.FindAllNotBlockedWebPageType()).IgnoreArguments().Return(
                    new List<WebPageType>().AsQueryable());
                Expect.Call(CategoryService.FindAllCategories<WebPageCategory>()).IgnoreArguments().Return(new List<WebPageCategory>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageFormViewModel)));
                Assert.That((result.ViewData.Model as WebPageFormViewModel).Item.Body.SingleString, Is.EqualTo("Cuerpo de la página"));
            }
        }

        [Test]
        public void ListWebPageTypesActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.FindAllWebPage()).Return(new List<WebPage>().AsQueryable());
                Expect.Call(CategoryService.FindAllCategories<WebPageCategory>()).IgnoreArguments().Return(new List<WebPageCategory>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageListViewModel)));
                Assert.That((result.ViewData.Model as WebPageListViewModel).Items.ToList(), Is.EqualTo(WebManagerService.FindAllWebPage()));
            }
        }
    }
}
