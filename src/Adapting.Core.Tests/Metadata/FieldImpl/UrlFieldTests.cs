namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class UrlFieldTests
    {
        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new UrlField();

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithGoodUrl_IsEmpty()
        {
            var field = new UrlField() { DefaultValue = "https://www.google.es" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithRandomUrl_IsNotEmpty()
        {
            var field = new UrlField() { DefaultValue = "www.google.es\\dfrd" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithEmptyValue_IsEmpty()
        {
            var field = new UrlField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsoryValue_IsNotEmpty()
        {
            var field = new UrlField() { Compulsory = true };

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithGoodValue_IsEmpty()
        {
            var field = new UrlField();

            var result = field.ValidateValue("http://www.google.es/");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithBadValue_IsNotEmpty()
        {
            var field = new UrlField();

            var result = field.ValidateValue("mailto:af@bcd.com");

            Assert.That(result, Is.Not.Empty);
        }
    }
}
