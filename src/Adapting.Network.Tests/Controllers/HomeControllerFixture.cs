namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Security.Principal;
    using System.Web;
    using System.Web.Mvc;

    using Adapting.Common.Providers;
    using Adapting.Core.Membership;
    using Castle.MicroKernel.Registration;
    using Network.Web.Controllers;
    using Network.Web.Models;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class HomeControllerFixture : NetworkBaseControllerFixture
    {
        [Test]
        public void IndexActionTest()
        {
            Container.Register(Component.For<HomeController>());

            var application = Mocks.DynamicMock<HttpApplicationStateBase>();
            SetupResult.For(application["SiteViewMap"]).Return(null);
            application.Replay();

            Builder.HttpContext.BackToRecord(BackToRecordOptions.None);
            SetupResult.For(Builder.HttpContext.Application).Return(application);
            Builder.HttpContext.User = new GenericPrincipal(new GenericIdentity("admin"), new[] { Role.All });
            Builder.HttpContext.Replay();

            Builder.HttpContext.Request.BackToRecord(BackToRecordOptions.None);
            SetupResult.For(Builder.HttpContext.Request.Url).Return(new Uri("http://localhost.ecm.com"));
            Builder.HttpContext.Request.Replay();

            var controller = Container.Resolve<HomeController>();

            Builder.InitializeController(controller);

            this.GlobalSettings.BackToRecord(BackToRecordOptions.None);

            SetupResult.For(this.GlobalSettings.SiteViewMode).Return("domain");
            SetupResult.For(this.GlobalSettings.SiteUrl).Return("");

            this.GlobalSettings.Replay();              

            EntityRegistry.AddDictionary(KnowTypes.KnownTypes.ToString());          

            

            using (Mocks.Record())
            {
                Expect.Call(AuthorizationServiceMock.HasSiteViewPermission(null, null)).IgnoreArguments().Return(true);
            }

            ViewResult result;

            using (Mocks.Playback())
            {
                result = controller.Index() as ViewResult;
            }

            Assert.That(result.ViewName, Is.Not.Empty);
            Assert.That(result.ViewData.Model as HomeViewModel, Is.Not.Null);

        }
    }
}