namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Linq;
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
    using Common.Providers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class SiteViewsControllerFixture : NetworkBaseControllerFixture
    {
        private SiteViewsController controller;

        [SetUp]
        public void SetupFixture()
        {
            Mocks.BackToRecord(ConfigurationServiceMock);
            Mocks.BackToRecord(this.GlobalSettings);

            Container.Register(Component.For<SiteViewsController>());

            Mocks.Replay(ConfigurationServiceMock);

            SetupResult.For(this.GlobalSettings.AvailableCultures).Return(new[] { "es-ES", "fr" });

            controller = Container.Resolve<SiteViewsController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            controller.HttpContext.Request.BackToRecord(BackToRecordOptions.None);
            SetupResult.For(controller.HttpContext.Request.Url).Return(new Uri("http://www.adapting.com"));
            controller.HttpContext.Request.Replay();

            controller.HttpContext.Server.BackToRecord(BackToRecordOptions.None);
            SetupResult.For(controller.HttpContext.Server.MapPath("")).IgnoreArguments().Return("C:\\");
            controller.HttpContext.Server.Replay();

            FileRepositoryRegistry.AddRepository("Data", "C:\\Temp");
        }

        [Test]
        public void CreateSiteViewActionTest()
        {
            var siteView = this.GetSiteView(this.Form);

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
        public void NewSiteViewActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SiteViewViewModel)));
            }
        }

        [Test]
        public void EditSiteViewActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(1) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SiteViewViewModel)));
            }
        }

        [Test]
        public void UpdateSiteViewActionTest()
        {
            var siteView = this.GetSiteView(this.Form);

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Update(1, this.Form);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void ShowSiteViewActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(1) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SiteViewViewModel)));
            }
        }

        [Test]
        public void ListSiteViewActionTest()
        {
            IList<SiteView> expected = SiteService.FindAllSiteViews();

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SiteViewViewModel)));
                Assert.That(((SiteViewViewModel)result.ViewData.Model).Items.ToList(), Is.EqualTo(expected));
            }
        }

        private SiteView GetSiteView(NameValueCollection values)
        {
            var siteView1 = SiteService.GetSiteView(1);

            values["name"] = siteView1.Name;
            values["theme"] = siteView1.Theme;
            values["domain"] = siteView1.Domain;
            values["defaultLanguage"] = siteView1.DefaultLanguage;
            values["languagesList"] = siteView1.Languages;
            values["rolesList"] = "1,2,";
            values["title-es-ES"] = "title";
            values["description-es-ES"] = "description";
            values["title-fr"] = "title";
            values["description-fr"] = "description";
            return siteView1;
        }
    }
}
