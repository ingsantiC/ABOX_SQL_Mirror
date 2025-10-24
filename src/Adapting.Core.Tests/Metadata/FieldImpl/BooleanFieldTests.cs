namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class BooleanFieldTests
    {
        [Test]
        public void Validate_WithoutValue_IsEmpty()
        {
            var field = new BooleanField();

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void Validate_WithStringValue_WorksAndDoesntAddMessage()
        {
            var field = new BooleanField() {DefaultValue = "true"};

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void Validate_WithNumericValue_FailsAndAddsMessage()
        {
            var field = new BooleanField() { DefaultValue = "1" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new BooleanField();
            
            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsory_IsNotEmpty()
        {
            var field = new BooleanField() {Compulsory = true};

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithBooleanString_IsEmpty()
        {
            var field = new BooleanField();

            var result = field.ValidateValue("false");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithArbitraryString_IsNotEmpty()
        {
            var field = new BooleanField();

            var result = field.ValidateValue("test");

            Assert.That(result, Is.Not.Empty);
        }
    }
}
