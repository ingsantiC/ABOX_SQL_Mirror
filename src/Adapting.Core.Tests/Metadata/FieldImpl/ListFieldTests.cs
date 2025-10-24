namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class ListFieldTests
    {

        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new ListField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsory_IsNotEmpty()
        {
            var field = new ListField {Compulsory = true};

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }
    }
}
