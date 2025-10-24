namespace Adapting.Document.Tests.Workflow.Actions
{
    using System;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Culture;
    using Common.Windsor;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Document.Domain;
    using Document.Services;
    using Document.Workflow;
    using Document.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;

    [TestFixture]
    public class ActiveVersionActionFixture
    {
        private IWindsorContainer Container;

        protected MockRepository Mocks { get; private set; }

        public IDocumentService DocumentService { get; set; }


        [SetUp]
        public void Init()
        {
            Container = new WindsorContainer(new XmlInterpreter());

            Mocks = new MockRepository();

            DocumentService = Mocks.StrictMock<IDocumentService>();
            Container.Kernel.Register(Component.For<IDocumentService>().Instance(DocumentService));

            // Registramos en el contenedor todos los métodos que implementen IWorkflowAction           
            Container.Register(Component.For(typeof (IWorkflowAction)).ImplementedBy(typeof (ActiveVersionAction)).Named("ActiveVersionAction"));
            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);
        } 

        [Test]
        public void CanActiveVersionAction()
        {
            var versionSerieId = Guid.NewGuid();

            var documentV4 = new Document { VersionSerieId = versionSerieId, VersionLabel = "4.0", DateCreated = DateTime.Now.AddDays(-1), IsArchived = false};

            var context = new WorkflowContextBase("Pending", "Approve")
            {
                Comments = new CultureString("<string default=\"es\"><value lang=\"es\"></value></string>"),
                Content = documentV4
            };

            var action = new ActiveVersionAction();

            var actionParams = new List<WorkflowActionParam>();

            using(Mocks.Record())
            {
                Expect.Call(()=> DocumentService.ActivateVersion(context.Content as Document));
            }

            using(Mocks.Playback())
            {
                action.Execute(context, actionParams);
            }
        }
    }
}
