namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class IntFieldTests
    {
        [Test]
        public void Validate_WithoutConstraints_DoesntAddMessages()
        {
            var field = new IntField() { };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithGoodConstraints_DoesntAddMessages()
        {
            var field = new IntField() { MinValue = "1", MaxValue = "3", DefaultValue = "2" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithBadConstraints_AddsMessages()
        {
            var field = new IntField() { MinValue = "1", MaxValue = "2", DefaultValue = "3" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithBadValues_AddsMessages()
        {
            var field = new IntField() { MinValue = "x", MaxValue = "y", DefaultValue = "z" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public void Validate_WithInvertedValues_AddsMessages()
        {
            var field = new IntField() { MinValue = "3", MaxValue = "1", DefaultValue = "2" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new IntField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsory_IsNotEmpty()
        {
            var field = new IntField() { Compulsory = true };

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithValidValue_IsEmpty()
        {
            var field = new IntField();

            var result = field.ValidateValue("2334");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithInvalidValue_IsNotEmpty()
        {
            var field = new IntField();

            var result = field.ValidateValue("xyz");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithUpperOutOfRangeValue_IsNotEmpty()
        {
            var field = new IntField() { MaxValue = "2" };

            var result = field.ValidateValue("3");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithLowerOutOfRangeValue_IsNotEmpty()
        {
            var field = new IntField() { MinValue = "-1" };

            var result = field.ValidateValue("-2");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithOutOfRangeValue_IsNotEmpty()
        {
            var field = new IntField() { MinValue = "2", MaxValue = "3" };

            var result = field.ValidateValue("4");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithInRangeValue_IsEmpty()
        {
            var field = new IntField() { MinValue = "2", MaxValue = "4" };

            var result = field.ValidateValue("3");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithBoundaryRangeValue_IsEmpty()
        {
            var field = new IntField() { MinValue = "2", MaxValue = "3" };

            var result = field.ValidateValue("2") + field.ValidateValue("3");

            Assert.That(result, Is.Empty);
        }
    }
}
