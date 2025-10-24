namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using System;
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class FlashFieldTests
    {

        [Test]
        public void Validate_EmptyValue_IsEmpty()
        {
            var field = new FlashField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_EmptyCompulsoryValue_IsNotEmpty()
        {
            var field = new FlashField() { Compulsory = true };

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_AnyValue_IsEmpty()
        {
            var field = new FlashField() { Compulsory = true };

            var result = field.ValidateValue("1234");

            Assert.That(result, Is.Empty);
        }
    }
}
