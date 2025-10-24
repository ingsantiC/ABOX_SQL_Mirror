namespace Adapting.News.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Template;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using News.Controllers;
    using Domain;
    using Models;
    using Castle.MicroKernel.Registration;
    using NUnit.Framework;
    using Rhino.Mocks;


    [TestFixture]
    public class WebPageTypeControllerFixture : NewsBaseControllerFixture
    {
        private WebPageTypesController controller;
        protected ITemplateService TemplateService { get; set; }

        [SetUp]
        public void WebPageTypeControllerFixtureSetup()
        {
            TemplateService = Mocks.DynamicMock<ITemplateService>();
            Container.Kernel.Register(Component.For<ITemplateService>().Instance(this.TemplateService));

            Container.Register(Component.For<WebPageTypesController>());

            controller = Container.Resolve<WebPageTypesController>();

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
                Expect.Call(TemplateService.FindAllTemplatesByEntity(TemplateEntity.WebPage)).IgnoreArguments().Return(new List<Template> { template });
                Expect.Call(TemplateService.GetDefaultTemplateByEntity(TemplateEntity.WebPage)).IgnoreArguments().Return(template);
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageTypeFormViewModel)));
            }
        }

        [Test]
        public void EditWebPageTypeActionTest()
        {
            var model = new WebPageTypeFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.GetWebPageType(Guid.Empty)).IgnoreArguments().Return(webPageType);
                Expect.Call(TemplateService.FindAllTemplatesByEntity(TemplateEntity.WebPage)).IgnoreArguments().Return(new List<Template> { template });
                Expect.Call(TemplateService.GetDefaultTemplateByEntity(TemplateEntity.WebPage)).IgnoreArguments().Return(template);
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageTypeFormViewModel)));
                Assert.That((result.ViewData.Model as WebPageTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("DefaultType"));
            }
        }

        [Test]
        public void SaveWebPageTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new WebPageTypeFormViewModel
            {
                Id = guid,
                Item = webPageType
            };

            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.GetWebPageType(Guid.Empty)).IgnoreArguments().Return(webPageType);
                Expect.Call(WebManagerService.FindWebPageTypeByCodeExceptActual("code", Guid.Empty)).IgnoreArguments().
                    Return(new List<WebPageType>().AsQueryable());
                Expect.Call(WebManagerService.GetWebPageType("code")).IgnoreArguments().Return(webPageType);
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
            var model = new WebPageTypeFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.GetWebPageType(Guid.Empty)).IgnoreArguments().Return(webPageType);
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
            var model = new WebPageTypeFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(TemplateService.FindAllTemplatesByEntity(TemplateEntity.WebPage)).IgnoreArguments().Return(new List<Template> { template });
                Expect.Call(TemplateService.GetDefaultTemplateByEntity(TemplateEntity.WebPage)).IgnoreArguments().Return(template);
                Expect.Call(WebManagerService.GetWebPageType(Guid.Empty)).IgnoreArguments().Return(webPageType);
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageTypeFormViewModel)));
                Assert.That((result.ViewData.Model as WebPageTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("DefaultType"));
            }
        }

        [Test]
        public void ListWebPageTypesActionTest()
        {

            using (Mocks.Record())
            {
                Expect.Call(WebManagerService.FindAllWebPageType()).Return(
                    new List<WebPageType>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WebPageTypeListViewModel)));
                Assert.That((result.ViewData.Model as WebPageTypeListViewModel).Items.ToList(), Is.EqualTo(WebManagerService.FindAllWebPageType()));
            }
        }
    }
}
