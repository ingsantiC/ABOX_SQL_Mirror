namespace Adapting.Network.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Interfaces;
    using Common.Providers;
    using Network.Web.Controllers;
    using Models.Portal;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class EventLogControllerFixture : NetworkBaseControllerFixture
    {
        private EventLogController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<EventLogController>());

            controller = Container.Resolve<EventLogController>();

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            EntityRegistry.AddDictionary(KnowTypes.AuditableTypes.ToString());

            //Registra las entidades auditables
            var assembly = typeof (User).Assembly;

            var auditableEntities = from t in assembly.GetTypes()
                                    where t.GetInterfaces().Contains(typeof(IAuditable))
                                    select t;


            foreach (var entity in auditableEntities)
            {

                EntityRegistry.AddType(KnowTypes.AuditableTypes, entity.Name, "Core", entity);
            }
        }        


        [Test]
        public void ListEventLogActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(this.CoreSettings.AllowedModules).Return("");
                Expect.Call(AuditService.FindAllEventLogEntries()).Return(new List<EventLog>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo()) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(EventLogListViewModel)));
            }
        }
    }
}
