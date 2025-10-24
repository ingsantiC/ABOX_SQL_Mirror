namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Web.Mvc;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Providers;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.ActionResults;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Serializers;
    using Adapting.Core.Workflow;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Culture;
    using Common.Data;
    using Common.Windsor;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Controllers;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class DataImporterControllerFixture
    {
        private IWindsorContainer container;
        private MockRepository Mocks;
        private DataImporterController controller;
        private IRepository<User> userRepository;
        private IRepository<Workflow> workflowRepository;

        protected SerializerProvider SerializerProvider { get; set; }

        private CompositionContainer compositionContainer;
        private CompositionBatch batch;

        [ImportMany]
        public IEnumerable<Lazy<IExportSerializer, ISerializerMetadata>> Serializers { get; set; } 
        
        [SetUp]
        public void SetupExportController()
        {
            container = new WindsorContainer();
            this.Mocks = new MockRepository();

            SerializerProvider = Mocks.DynamicMock<SerializerProvider>();
            container.Kernel.Register(Component.For<SerializerProvider>().Instance(SerializerProvider));

            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(GenericSerializer).Assembly));
            compositionContainer = new CompositionContainer(catalog);
            batch = new CompositionBatch();
            batch.AddPart(this);
            batch.AddPart(compositionContainer);
            compositionContainer.Compose(batch);
            SerializerProvider.Serializers = this.Serializers;

           
            this.userRepository = Mocks.DynamicMock<IRepository<User>>();
            this.workflowRepository = Mocks.DynamicMock<IRepository<Workflow>>();

            container.Kernel.Register(Component.For<IRepository<User>>().Instance(userRepository));
            container.Kernel.Register(Component.For<IRepository<Workflow>>().Instance(workflowRepository));
            
            var locator = new WindsorServiceLocator(container);

            ServiceLocator.SetLocatorProvider(() => locator);
            
            container.Register(Component.For<DataImporterController>());

            controller = container.Resolve<DataImporterController>();
            EntityRegistry.AddDictionary(KnowTypes.KnownTypes.ToString());

            EntityRegistry.AddDictionary(KnowTypes.ExportableTypes.ToString());
            EntityRegistry.AddDictionary(KnowTypes.ImportableTypes.ToString());
        }

        [Test]
        public void Export_PersistentObject_ReturnsXmlExportResult()
        {
            var userId = new Guid("E223070C-16B4-4A3E-B37E-DB93966D51CE");

            var expectedUser = new User { FirstName = "test", LastName = "test" };
            expectedUser.GetType().GetProperty("Id").SetValue(expectedUser, userId, null);

            var model = new ExportModel();

            using (Mocks.Record())
            {
                Expect.Call(this.userRepository.Get(userId)).Return(expectedUser);
            }

            using (Mocks.Playback())
            {
                model.Id = userId.ToString();
                model.Entity = typeof(User);
                var result = controller.Export(model) as ActionResult;

                Assert.IsAssignableFrom(typeof(XmlExportResult<User>), result);
                var actionResult = result as XmlExportResult<User>;
                Assert.AreEqual(expectedUser, actionResult.Item);
            }

        }

        [Test]
        public void Export_PersistentObjectWithTypedId_ReturnsXmlExportResult()
        {
            var id = new Guid("33A0E977-BDDA-42CB-9B96-8E6F1479D73E");
            var expectedWorkflow = new Workflow {Name = new CultureString("es", "test")};
            expectedWorkflow.GetType().GetProperty("Id").SetValue(expectedWorkflow, id, null);

            var model = new ExportModel();

            using (Mocks.Record())
            {
                Expect.Call(this.workflowRepository.Get(id)).Return(expectedWorkflow);
            }

            using (Mocks.Playback())
            {
                model.Id = id.ToString();
                model.Entity = typeof (Workflow);

                var result = controller.Export(model);

                Assert.IsAssignableFrom(typeof(XmlExportResult<Workflow>), result);
                var actionResult = result as XmlExportResult<Workflow>;
                Assert.AreEqual(expectedWorkflow, actionResult.Item);
            }
        }

        [Test]
        public void AdvancedExport_Preview_MultipleXmlExportResult()
        {
            var userId1 = new Guid("E223070C-16B4-4A3E-B37E-DB93966D51CE");
            var userId2 = new Guid("4E077201-3883-4FEB-BE67-1E96CE4ED86E");

            var expected1 = new User { FirstName = "test", LastName = "test", DateCreated = DateTime.Now.AddDays(-1)};
            expected1.GetType().GetProperty("Id").SetValue(expected1, userId1, null);

            var expected2 = new User { FirstName = "test", LastName = "test", DateCreated = DateTime.Now.AddDays(-1) };
            expected2.GetType().GetProperty("Id").SetValue(expected2, userId2, null);

            var model = new ExportModel();


            using (Mocks.Record())
            {
                Expect.Call(this.userRepository.FindAll()).Return((new List<User> { expected1, expected2}).AsQueryable());
            }

            using (Mocks.Playback())
            {
                model.Entity = typeof (User);
                model.InitDate = DateTime.Now.Date.AddDays(-2);
                model.EndDate = DateTime.Now;
                model.ListInfo = new ListInfo();

                var result = controller.AdvancedExport(model) as ViewResult;
                    

                Assert.IsAssignableFrom(typeof(ExportModel<User, Guid>),result.ViewData.Model);
                var resultModel = result.ViewData.Model as ExportModel<User, Guid>;
                Assert.Contains(expected1,resultModel.Items.ToList());
                Assert.Contains(expected2, resultModel.Items.ToList());
            }
        }

        [Test]
        public void AdvancedExport_DownloadFile_MultipleXmlExportResult()
        {
            var userId1 = new Guid("E223070C-16B4-4A3E-B37E-DB93966D51CE");
            var userId2 = new Guid("4E077201-3883-4FEB-BE67-1E96CE4ED86E");

            var expected1 = new User { FirstName = "test", LastName = "test", DateCreated = DateTime.Now.AddDays(-1) };
            expected1.GetType().GetProperty("Id").SetValue(expected1, userId1, null);

            var expected2 = new User { FirstName = "test", LastName = "test", DateCreated = DateTime.Now.AddDays(-1) };
            expected2.GetType().GetProperty("Id").SetValue(expected2, userId2, null);

            var model = new ExportModel();


            using (Mocks.Record())
            {
                Expect.Call(this.userRepository.FindAll()).Return((new List<User> { expected1, expected2 }).AsQueryable());
            }

            using (Mocks.Playback())
            {
                model.Entity = typeof(User);
                model.InitDate = DateTime.Now.Date.AddDays(-2);
                model.EndDate = DateTime.Now;
                model.ListInfo = new ListInfo();

                var result = controller.MultipleExport(model) as ActionResult;


                Assert.IsAssignableFrom(typeof(MultipleXmlExportResult<User>), result);
                var resultModel = result as MultipleXmlExportResult<User>;
                Assert.Contains(expected1, resultModel.items.ToList());
                Assert.Contains(expected2, resultModel.items.ToList());
            }
        }

    }
}
