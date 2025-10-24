namespace Adapting.Document.Tests.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Windsor;
    using Core.Metadata;
    using Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ImportSerializerFixture
    {

        protected CompositionContainer container;
        protected CompositionBatch batch;
        protected ImportProvider importProvider;
        
        protected MockRepository mocks;

        public IDocumentService documentService;
        public ICustomFieldService customFieldService;

        private IWindsorContainer windsorContainer;

        [ImportMany]
        public IEnumerable<Lazy<IImportSerializer, ISerializerMetadata>> ImportSerializers { get; set; }

        [SetUp]
        public void Setup()
        {            
            batch = new CompositionBatch();

            batch.AddPart(this);            

            importProvider = new ImportProvider();

            mocks = new MockRepository();

            windsorContainer = new WindsorContainer();

            var locator = new WindsorServiceLocator(windsorContainer);

            ServiceLocator.SetLocatorProvider(() => locator);

            documentService = mocks.DynamicMock<IDocumentService>();
            customFieldService = mocks.DynamicMock<ICustomFieldService>();

            windsorContainer.Kernel.Register(Component.For<IDocumentService>().Instance(documentService));
            windsorContainer.Kernel.Register(Component.For<ICustomFieldService>().Instance(customFieldService));
        }
    }
}