namespace Adapting.Document.Tests.Web.Binders
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Culture;
    using Common.Windsor;
    using Core.Contents;
    using Core.Metadata;
    using Core.TestHelpers.Web;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Core.Workflow;
    using Document.Models;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using TestServices;
    using Document.Domain;
    using Document.Binders;

    [TestFixture]
    public class DocumentFormViewModelBinderFixture
    {
        private IFilteredModelBinder binder;
        private Controller controller;
        private ModelBindingContext context;
        private TestValueProvider valueProvider;
        private IContentService contentService;

        protected IServiceLocator Locator { get; set; }

        protected IWindsorContainer Container { get; private set; }

        protected MockRepository Mocks { get; private set; }

        private IDocumentSettings DocumentSettings { get; set; }

        [SetUp]
        public void Init()
        {
            var mocks = new MockRepository();

            contentService = mocks.DynamicMock<IContentService>();

            binder = new DocumentFormViewModelBinder
                         {
                             DocumentService = new TestDocumentService(),
                             WorkflowService = mocks.DynamicMock<IWorkflowService>(),
                             CustomFieldService = mocks.DynamicMock<ICustomFieldService>(),
                             ContentService = contentService
                         };

            controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
            valueProvider = new TestValueProvider();

            controller.ValueProvider = valueProvider;

            context = new ModelBindingContext
            {
                ModelName = "document",
                ModelState = controller.ModelState,
                ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(Document)),
                ValueProvider = valueProvider
            };

            Mocks = new MockRepository();            
                        
            Container = new WindsorContainer();
            Container.Register(Component.For<IContentService>().Instance(contentService));

            this.Locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);

            var globalSettings = mocks.DynamicMock<IGlobalSettings>();

            SetupResult.For(globalSettings.AvailableCultures).Return(new[] { "es-ES", "en-EN" });

            globalSettings.Replay();            

            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(globalSettings));

            DocumentSettings = Mocks.StrictMock<IDocumentSettings>();
            Container.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));

            var coreSettings = mocks.DynamicMock<ICoreSettings>();

            SetupResult.For(coreSettings.Culture).Return("es-ES");

            coreSettings.Replay();

            Container.Register(Component.For<ICoreSettings>().Instance(coreSettings));
        }

        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(binder.IsMatch(typeof(DocumentFormViewModel)));
        }

        [Test]
        public void CanBindEmptyDocumentFormViewModel()
        {
            var document = (DocumentFormViewModel)binder.BindModel(controller.ControllerContext, context);

            Assert.IsNotNull(document);
        }

        [Test]
        public void CanBindFullDocumentFormViewModel()
        {
            const string titleString = "<string default=\"es\"><value lang=\"es\">title</value><value lang=\"en\">title</value></string>";
            valueProvider.Add("es-ES-title", new ValueProviderResult(new CultureString(titleString), "title", CultureInfo.CurrentCulture));

            valueProvider.Add("author", new ValueProviderResult("author", "author", CultureInfo.CurrentCulture));

            const string cultureString = "<string default=\"es\"><value lang=\"es\">Descripción</value><value lang=\"en\">Description</value></string>";
            valueProvider.Add("es-ES-description", new ValueProviderResult(new CultureString(cultureString), "description", CultureInfo.CurrentCulture));
            
            valueProvider.Add("documentType", new ValueProviderResult(Guid.Empty, Guid.Empty.ToString(), CultureInfo.CurrentCulture));
            valueProvider.Add("mainFile", new ValueProviderResult(Guid.Empty, Guid.Empty.ToString(), CultureInfo.CurrentCulture));

            DocumentFormViewModel model;

            using(Mocks.Record())
            {
                Expect.Call(DocumentSettings.IsDocumentRegistryEnabled).Return(false);
            }
            using (Mocks.Playback())
            {
                model = (DocumentFormViewModel) binder.BindModel(controller.ControllerContext, context);
            }

            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Item);
            Assert.AreEqual("title", model.Item.Title.SingleString);
            Assert.AreEqual("author", model.Item.Author);
            Assert.AreEqual("description", model.Item.Description.SingleString);           
            Assert.IsInstanceOf(typeof(EntityTypeBase), model.Item.EntityType);
            //Assert.IsInstanceOf(typeof(File), model.Item.MainFile);
            //Assert.IsInstanceOf(typeof(IList<File>), model.Item.Files);
        }
    }
}