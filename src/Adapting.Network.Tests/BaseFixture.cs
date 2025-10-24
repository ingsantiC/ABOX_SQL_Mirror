namespace Adapting.Network.Tests
{
    using Common.Data;
    using Common.Interfaces;
    using Adapting.Core.Contents;
    using Adapting.Core.TestHelpers;
    using Castle.MicroKernel.Registration;
    using Network.Services;
    using NUnit.Framework;

    public abstract class BaseFixture : ComplexTestBase
    {
        [SetUp]
        public void Setup()
        {
            Container.Register(Component.For(typeof (IRepository<IModule>)).ImplementedBy(typeof (ModuleRepository)).Named("moduleRepository"));
            
            Container.Register(Component.For<IContentService>().ImplementedBy<ContentService>());
        }
    }
}
