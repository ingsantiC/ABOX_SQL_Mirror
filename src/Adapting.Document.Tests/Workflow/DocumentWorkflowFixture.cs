namespace Adapting.Document.Tests.Workflow
{
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Culture;
    using Common.Windsor;
    using Common.XML;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Document.Controllers;
    using Document.Workflow;
    using Document.Workflow.Guards;
    using Document.Workflow.Actions;
    using Guards;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Document.Domain;
    using File = Core.Contents.File;

    [TestFixture]
    public class DocumentWorkflowFixture
    {
        private XmlStateMachine StateMachine;

        private IWindsorContainer Container;

        [SetUp]
        public void Init()
        {
            Container = new WindsorContainer(new XmlInterpreter());

            Container.Register(Component.For<DocumentsController>());

            // Registramos en el contenedor todos los métodos que implementen IWorkflowMethod
            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(SendMailAction)).Named("SendMailAction"));
            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(CreateTaskAction)).Named("CreateTaskAction"));

            // Registramos guardas
            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(CompareMetadataValueGuard)).Named("CompareMetadataValueGuard"));
            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(IsNotADocumentDraftGuard)).Named("IsNotADocumentDraftGuard"));

            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(TestTrueGuard)).Named("TestTrueGuard"));

            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);
        }

        [Test]
        public void CanArchiveDocument()
        {
            var workflowFile = new File { Name = "workflowTest", Path = "TestItems\\workflowTest.xml", MimeType = "text/xml" };

            var documentType = new DocumentType
                                   {
                                       Workflow = new Workflow { WorkflowFile = workflowFile }
                                   };

            var document = new Document
            {
                WorkflowState = "Approved",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Albarán 3252</value></string>"),
                EntityType = documentType
            };

            StateMachine = new XmlStateMachine(document, documentType.Workflow.WorkflowFile.Path);

            var context = new WorkflowContextBase("Approved", "Archive") { Content = document };

            this.StateMachine.Send(1, this.StateMachine.GetParams(context));

            Assert.AreEqual(1, StateMachine.CurrentStateID);
            Assert.AreEqual("Approved", document.WorkflowState);

            // Al publicar un documento se envia un email
            this.StateMachine.Execute();

            Assert.AreEqual(2, StateMachine.CurrentStateID);
            Assert.AreEqual("Archived", document.WorkflowState);
        }

        // Testing Guards
        [Test]
        public void CanNotArchiveADraftDocument()
        {
            var workflowFile = new File { Name = "workflowTest", Path = "TestItems\\workflowWithGuardsTest.xml", MimeType = "text/xml" };

            var documentType = new DocumentType
            {
                Workflow = new Workflow { WorkflowFile = workflowFile }
            };

            var document = new Document
            {
                WorkflowState = "Approved",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Albarán 984541</value></string>"),
                EntityType = documentType,
                MainFile = null
            };

            StateMachine = new XmlStateMachine(document, documentType.Workflow.WorkflowFile.Path);

            var context = new WorkflowContextBase("Approved", "Archive") { Content = document };

            this.StateMachine.Send(1, this.StateMachine.GetParams(context));

            Assert.AreEqual(1, StateMachine.CurrentStateID);
            Assert.AreEqual("Approved", document.WorkflowState);

            // Antes de ejecutar se comprobara automáticamente la guarda, impidiendo cambiar de estado
            this.StateMachine.Execute();

            Assert.AreEqual(1, StateMachine.CurrentStateID);
            Assert.AreEqual("Approved", document.WorkflowState);
        }

        // Testing Guards
        [Test]
        public void CanArchiveANotDraftDocument()
        {
            var workflowFile = new File { Name = "workflowTest", Path = "TestItems\\workflowTest.xml", MimeType = "text/xml" };

            var documentType = new DocumentType
            {
                Workflow = new Workflow { WorkflowFile = workflowFile }
            };

            var document = new Document
            {
                WorkflowState = "Approved",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Albarán 984541</value></string>"),
                EntityType = documentType,
                MainFile = new File()
            };

            StateMachine = new XmlStateMachine(document, documentType.Workflow.WorkflowFile.Path);

            var context = new WorkflowContextBase("Approved", "Archive") { Content = document };

            this.StateMachine.Send(1, this.StateMachine.GetParams(context));

            Assert.AreEqual(1, StateMachine.CurrentStateID);
            Assert.AreEqual("Approved", document.WorkflowState);

            // Antes de ejecutar se comprobara automáticamente la guarda, y permitirá cambiar de estado porque no es un borrador
            this.StateMachine.Execute();

            Assert.AreEqual(2, StateMachine.CurrentStateID);
            Assert.AreEqual("Archived", document.WorkflowState);
        }

        [Test]
        public void CanValidateXmlWithXsd()
        {
            var result = XMLValidator.Validate("TestItems\\workflowTest.xml", "TestItems\\workflowTest.xsd", "urn:workflow-configuration");

            Assert.That(result.Message, Is.Empty);
            Assert.That(result.Result, Is.EqualTo(XmlValidationResult.Ok));
        }

        [Test]
        public void CanNotValidateXmlWithXsd()
        {
            var result = XMLValidator.Validate("TestItems\\invalidworkflowTest.xml", "TestItems\\workflowTest2.xsd", "urn:workflow-configuration");

            Assert.That(result.Message, Is.Empty);
            Assert.That(result.Result, Is.EqualTo(XmlValidationResult.XsdFileNotFound));
        }
    }
}
