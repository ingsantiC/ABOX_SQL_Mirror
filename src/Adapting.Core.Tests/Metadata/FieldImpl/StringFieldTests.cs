namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class StringFieldTests
    {
        [Test]
        public void Validate_WithEmpty_DoesntAddMessage()
        {
            var field = new StringField();

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithNegativeLength_Adds2Messages()
        {
            var field = new StringField() {MinValue = "-1", MaxValue = "-1"};

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public void Validate_WithInconsistentLength_Adds1Message()
        {
            var field = new StringField() { MinValue = "10", MaxValue = "5" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithSameLength_DoesntAddMessage()
        {
            var field = new StringField() { MinValue = "10", MaxValue = "10" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new StringField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsory_IsNotEmpty()
        {
            var field = new StringField() { Compulsory = true };

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithinRange_IsEmpty()
        {
            var field = new StringField() { MinValue = "5", MaxValue = "10"};

            Assert.That(field.ValidateValue("12345"), Is.Empty);
            Assert.That(field.ValidateValue("1234567890"), Is.Empty);
        }

        [Test]
        public void Validate_OutOfRange_IsNotEmpty()
        {
            var field = new StringField() { MinValue = "5", MaxValue = "10" };

            Assert.That(field.ValidateValue("123"), Is.Not.Empty);
            Assert.That(field.ValidateValue("12345678901"), Is.Not.Empty);
        }

        [Test]
        public void Validate_MaximumAndMinimumValues_MustBeStrings()
        {
            var field = new StringField() {DefaultValue = "abcd", MinValue = "5,2", MaxValue = "2.5"};

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public void Validate_DefaultValue_IsWithinMinimumConstraints()
        {
            var field = new StringField() { DefaultValue = "abcd", MinValue = "5", MaxValue = "6" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_DefaultValue_IsWithinMaximumConstraints()
        {
            var field = new StringField() { DefaultValue = "abcd", MinValue = "0", MaxValue = "3" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_DefaultValue_ConstraintEdges()
        {
            var field = new StringField() { DefaultValue = "abcd", MinValue = "4", MaxValue = "4" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(0));
        }

    }
}
