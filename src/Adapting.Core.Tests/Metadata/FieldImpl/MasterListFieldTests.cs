namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using System;
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class MasterListFieldTests
    {

        [Test]
        public void Validate_WithEmptyValue_IsEmpty()
        {
            var field = new MasterListField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsoryValue_IsNotEmpty()
        {
            var field = new MasterListField() {Compulsory = true};

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithListValue_IsEmpty()
        {
            var field = new MasterListField() { Compulsory = true };

            var result = field.ValidateValue("a");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithServeralListValues_IsEmpty()
        {
            var field = new MasterListField() { Compulsory = true };

            var result = field.ValidateValue("a,b,c");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithServeralListAndEmptyValues_IsNotEmpty()
        {
            var field = new MasterListField() { Compulsory = true };

            var result = field.ValidateValue("a,,c");

            Assert.That(result, Is.Not.Empty);
        }
    }
}
