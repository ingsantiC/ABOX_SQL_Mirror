namespace Adapting.Core.Tests.Web.Helpers
{
    using System;
    using Core.Web.Helpers;
    using NUnit.Framework;
    using Portal;

    [TestFixture]
    public class SiteViewHelperTests
    {
        [Test]
        public void GetSiteViewKeyFromUrl_InPathModeWithoutPath_GetsEmpty()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://localhost"), SiteView.PathMode, "");
            
            Assert.That(domain, Is.Empty);
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InPathModeWithPath_GetsFolder()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://localhost/ecm"), SiteView.PathMode, "");

            Assert.That(domain, Is.EqualTo("ecm"));
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InPathModeWithDomainAndLongPath_GetsFolder()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://subdomain.adapting.com/ecm2"), SiteView.PathMode, "");

            Assert.That(domain, Is.EqualTo("ecm2"));
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InDomainModeWithoutDomain_GetsEmpty()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://localhost"), SiteView.DomainMode, "");

            Assert.That(domain, Is.Empty);
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InDomainModeWithLocalSubdomain_GetsSubdomain()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://admin.localhost"), SiteView.DomainMode, "");

            Assert.That(domain, Is.EqualTo("admin"));
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InDomainModeWithWwwSubdomain_GetsSubdomain()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://www.adapting.com"), SiteView.DomainMode, "");

            Assert.That(domain, Is.EqualTo("www"));
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InDomainModeWithAdminSubdomain_GetsSubdomain()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://admin.adapting.com"), SiteView.DomainMode, "");

            Assert.That(domain, Is.EqualTo("admin"));
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InDomainModeWithLongAdminSubdomain_GetsSubdomain()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://admin.demo.adapting.com"), SiteView.DomainMode, "");

            Assert.That(domain, Is.EqualTo("admin"));
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InDomainModeWithoutSubdomainAndBaseUrl_GetsSubdomain()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://demo.adapting.com"), SiteView.DomainMode, "demo.adapting.com");

            Assert.That(domain, Is.Empty);
        }

        [Test]
        public void GetSiteViewKeyFromUrl_InDomainModeWithSubdomainAndBaseUrl_GetsSubdomain()
        {
            var domain = SiteViewHelpers.GetSiteViewKeyFromUrl(new Uri("http://admin.demo.adapting.com"), SiteView.DomainMode, "demo.adapting.com");

            Assert.That(domain, Is.EqualTo("admin"));
        }

        [Test]
        public void GetSiteViewUrl_InPathModeWithLocalhost_GetsUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://localhost/Page/That/Exists.aspx?param=value"), SiteView.PathMode, "", "");

            Assert.That(url, Is.EqualTo("http://localhost/"));
        }

        [Test]
        public void GetSiteViewUrl_InPathModeWithLocalhostAndDomain_GetsUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://localhost/Page/That/Exists?param=value"), SiteView.PathMode, "abox", "");

            Assert.That(url, Is.EqualTo("http://localhost/abox/"));
        }

        [Test]
        public void GetSiteViewUrl_InPathModeWithDomainAndPathAndPort_GetsUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://www.adapting.com:8080/Page.aspx"), SiteView.PathMode, "abox", "");

            Assert.That(url, Is.EqualTo("http://www.adapting.com:8080/abox/"));
        }

        [Test]
        public void GetSiteViewUrl_InDomainModeWithLocalhostAndPath_GetsUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://localhost/Page.aspx"), SiteView.DomainMode, "abox", "");

            Assert.That(url, Is.EqualTo("http://abox/"));
        }

        [Test]
        public void GetSiteViewUrl_InDomainModeWithDomainAndPath_GetsUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://www.adapting.com/Page.aspx"), SiteView.DomainMode, "abox", "");

            Assert.That(url, Is.EqualTo("http://abox.adapting.com/"));
        }

        [Test]
        public void GetSiteViewUrl_InDomainModeWithDomainAndPathAndPort_GetsUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://www.adapting.com:8080/Page.aspx"), SiteView.DomainMode, "abox", "");

            Assert.That(url, Is.EqualTo("http://abox.adapting.com:8080/"));
        }

        [Test]
        public void GetSiteViewUrl_InDomainModeWithLongDomainAndPath_GetsUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://subdomain1.demo.adapting.com/Page.aspx"), SiteView.DomainMode, "subdomain2", "");

            Assert.That(url, Is.EqualTo("http://subdomain2.demo.adapting.com/"));
        }

        [Test]
        public void GetSiteViewUrl_InDomainModeWithShortDomainAndPathAndBaseDomain_GetsLongUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://demo.adapting.com/Page.aspx"), SiteView.DomainMode, "subdomain2", "demo.adapting.com");

            Assert.That(url, Is.EqualTo("http://subdomain2.demo.adapting.com/"));
        }

        [Test]
        public void GetSiteViewUrl_InDomainModeWithShortDomainAndPathAndBaseDomain_GetsShortUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://demo.adapting.com/Page.aspx"), SiteView.DomainMode, "subdomain2", "adapting.com");

            Assert.That(url, Is.EqualTo("http://subdomain2.adapting.com/"));
        }

        [Test]
        public void GetSiteViewUrl_InDomainModeWitoutDomainAndPathAndBaseDomain_GetsLongUrl()
        {
            var url = SiteViewHelpers.GetSiteViewUrl(new Uri("http://prueba.demo.adapting.com:8080/Page.aspx"), SiteView.DomainMode, "", "demo.adapting.com");

            Assert.That(url, Is.EqualTo("http://demo.adapting.com:8080/"));
        }
    }
}
