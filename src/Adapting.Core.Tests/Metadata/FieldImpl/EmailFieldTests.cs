namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class EmailFieldTests
    {
        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new EmailField();

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithGoodMail_IsEmpty()
        {
            var field = new EmailField() {DefaultValue = "abc@abc.com"};

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithRandomMail_IsNotEmpty()
        {
            var field = new EmailField() { DefaultValue = "sd@sdd.sdsf@" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithEmptyValue_IsEmpty()
        {
            var field = new EmailField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsoryValue_IsNotEmpty()
        {
            var field = new EmailField() {Compulsory = true};

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithGoodValue_IsEmpty()
        {
            var field = new EmailField();

            var result = field.ValidateValue("asdas@asdasd.com");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithBadValue_IsNotEmpty()
        {
            var field = new EmailField();

            var result = field.ValidateValue("asdas@asdasd@.com");

            Assert.That(result, Is.Not.Empty);
        }
    }
}
