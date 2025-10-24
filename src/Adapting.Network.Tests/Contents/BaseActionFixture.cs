namespace Adapting.Network.Tests.Contents
{
    using Adapting.Core.Metadata;
    using NUnit.Framework;
    using Rhino.Mocks;

    public abstract class BaseActionFixture
    {
        protected ICustomFieldService service;
        protected MockRepository mocks;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            service = mocks.StrictMock<ICustomFieldService>();
        }

        [TearDown]
        public void Teardown()
        {
            // Do nothing because of X and Y.
        }
    }
}
