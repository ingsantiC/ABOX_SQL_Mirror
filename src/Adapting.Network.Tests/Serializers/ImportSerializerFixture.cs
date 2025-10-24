using System;
using System.Collections.Generic;

namespace Adapting.Network.Tests.Serializers
{
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Windsor;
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

        public IUserService userService;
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

            userService = mocks.DynamicMock<IUserService>();
            customFieldService = mocks.DynamicMock<ICustomFieldService>();

            windsorContainer.Kernel.Register(Component.For<IUserService>().Instance(userService));
            windsorContainer.Kernel.Register(Component.For<ICustomFieldService>().Instance(customFieldService));
        }
    }
}
