namespace Adapting.Network.Tests.Services
{
    using System.Collections.Generic;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class AuthenticationServiceFixture : BaseTest
    {
        private MockRepository mocks;

        private IRepository<User> userRepository;
       
        [SetUp]
        public override void Init()
        {
            base.Init();

            mocks = new MockRepository();

            userRepository = mocks.DynamicMock<IRepository<User>>();            
        }
    }
}
