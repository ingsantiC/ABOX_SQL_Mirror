namespace Adapting.Network.Tests.Core
{
    using Adapting.Common;
    using NUnit.Framework;

    [TestFixture]
    public class CommonExceptionFixture
    {
        [Test]
        [ExpectedException(typeof(CommonException), ExpectedMessage = "Test Message")]
        public void SimpleMessage()
        {
            throw new CommonException("Test Message");
        }

        [Test]
        [ExpectedException(typeof(CommonException), ExpectedMessage = "Test Message")]
        public void SimpleBuiltMessage()
        {
            throw new CommonException("{0} {1}", "Test", "Message");
        }
    }
}
