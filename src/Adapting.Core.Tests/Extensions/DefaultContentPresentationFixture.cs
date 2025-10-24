namespace Adapting.Core.Tests.Extensions
{
    using System.Security.Principal;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions.Presentations;
    using Core.Web.Models;
    using NUnit.Framework;
    using Template;
    using TestHelpers;

    [TestFixture]
    public class DefaultContentPresentationFixture
    {
        private DefaultContentPresentation presentation;
        private Controller controller;

        [SetUp]
        public void Setup()
        {
            presentation = new DefaultContentPresentation();
            this.controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
        }

        [Test]
        public void GetListPresentationFixture_Content_ReturnsHtml()
        {
            var expectedHtml =
                MvcHtmlString.Create(
                    "<div></div>");

            var result = presentation.GetListPresentation(this.controller, new RenderListViewModel<object>());

            Assert.AreEqual(expectedHtml.ToHtmlString(),result.ToHtmlString());
        }

        [Test]
        public void GetSummaryPresentation_Content_ReturnsHTML()
        {
            var expectedHtml =
                MvcHtmlString.Create(
                    "<div class=\"summaryPresentationWrapper\"><div class=\"summaryPresentationHeader\">testContentCode1</div><div class=\"summaryPresentationContent\">TestContent1</div></div>");
            var content = new TestContent { Name = "TestContent1", Code = "testContentCode1" };

            var result = presentation.GetPresentation(this.controller, content, string.Empty, new Template(), new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered }));


            Assert.AreEqual(expectedHtml.ToHtmlString(), result.ToHtmlString());
        }

        [Test]
        public void GetCompletePresentation_Content_ReturnsHTML()
        {
            var expectedHtml =
                MvcHtmlString.Create(
                    "<div class=\"summaryPresentationWrapper\"><div class=\"summaryPresentationHeader\">testContentCode1</div><div class=\"summaryPresentationContent\">TestContent1</div></div>");
            var content = new TestContent { Name = "TestContent1", Code = "testContentCode1" };

            var result = presentation.GetPresentation(this.controller, content, string.Empty, new Template(), new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered }));


            Assert.AreEqual(expectedHtml.ToHtmlString(), result.ToHtmlString());
        }
    }
}
