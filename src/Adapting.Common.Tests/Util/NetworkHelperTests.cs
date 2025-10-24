namespace Adapting.Common.Tests.Util
{
    using System.Net;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class NetworkHelperTests
    {
        private const string Loopback = "127.0.0.1";
        private const string Localhost = "localhost";

        [Test]
        public void GetIP_ForLocalIp_Works()
        {
            var ip = NetworkHelper.GetIP(Loopback);

            Assert.That(ip.Equals(IPAddress.Loopback));
        }

        [Test]
        public void GetIP_ForLocalhost_Works()
        {
            var ip = NetworkHelper.GetIP(Localhost);

            Assert.That(ip.Equals(IPAddress.Loopback));
        }

        [Test]
        public void GetMac_ForLocalIp_Works()
        {
            var mac = NetworkHelper.GetMAC(NetworkHelper.GetIP(Loopback));

            Assert.That(mac, Is.Not.Empty);
        }

        [Test]
        public void GetMac_ForLocalhost_Works()
        {
            var mac = NetworkHelper.GetMAC(NetworkHelper.GetIP(Localhost));

            Assert.That(mac, Is.Not.Empty);
        }
    }
}
