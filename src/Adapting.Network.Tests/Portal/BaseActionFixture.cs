namespace Adapting.Network.Tests.Portal
{
    using Adapting.Core.Portal;
    using NUnit.Framework;
    using Rhino.Mocks;

    public abstract class BaseActionFixture
    {
        protected ISiteService service;
        protected MockRepository mocks;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            service = mocks.StrictMock<ISiteService>();
        }

        [TearDown]
        public void Teardown()
        {
            // Do nothing because of X and Y.
        }
    }
}
