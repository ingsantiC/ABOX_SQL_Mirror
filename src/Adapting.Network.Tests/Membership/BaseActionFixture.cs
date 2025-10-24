namespace Adapting.Network.Tests.Membership
{
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using NUnit.Framework;
    using Rhino.Mocks;

    public abstract class BaseActionFixture
    {
        protected IUserService userService;
        protected ICustomFieldService customFieldService;
        protected MockRepository mocks;

        [SetUp]
        public virtual void Setup()
        {
            mocks = new MockRepository();

            userService = mocks.StrictMock<IUserService>();
            customFieldService = mocks.StrictMock<ICustomFieldService>();
        }

        [TearDown]
        public void Teardown()
        {
            // Do nothing because of X and Y.
        }
    }
}
