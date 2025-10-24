namespace Adapting.Network.Tests.Controllers
{
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Network.Web.Controllers;
    using Network.Web.Models.Portal;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;

    [TestFixture]
    public class AccessLogControllerFixture : NetworkBaseControllerFixture
    {
        private AccessLogController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<AccessLogController>());
            
            this.AuditService.Expect(x => x.FindAllAccessLogEntries()).Repeat.Any().Return(new List<AccessLog>
                                                                                               {
                                                                                                   new AccessLog(),
                                                                                                   new AccessLog()
                                                                                               });

            this.controller = Container.Resolve<AccessLogController>();

            this.Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void ListAccessLogActionTest()
        {
            using (Mocks.Record())
            {
                //To do something
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo() { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(AccessLogViewModel)));
            }
        }
    }
}

