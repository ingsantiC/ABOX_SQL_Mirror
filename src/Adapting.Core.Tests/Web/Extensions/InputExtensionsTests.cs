namespace Adapting.Core.Tests.Web.Extensions
{
    using System.Web.Mvc;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using NHibernate.Validator.Constraints;
    using NUnit.Framework;

    [TestFixture]
    public class InputExtensionsTests
    {
        [Test]
        public void GetInputForSimpleString()
        {
            var helper = WebTestHelpers.CreateHtmlHelper<TestModel>(new ViewDataDictionary<TestModel>());
            helper.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName("StringProperty");

            var result = helper.InputFor(x => x.StringProperty);

            Assert.AreEqual("<input id=\"StringProperty\" length=\"100\" name=\"StringProperty\" type=\"text\" value=\"\" />", result.ToString());
        }

        private class TestModel
        {
            [Length(Max = 50)]
            public string StringProperty { get; set; }

            [NotNull]
            public string RequiredStringProperty { get; set; }
        }
    }
}