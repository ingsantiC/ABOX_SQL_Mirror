namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class VideoFieldTests
    {

        [Test]
        public void Validate_EmptyValue_IsEmpty()
        {
            var field = new VideoField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_EmptyCompulsoryValue_IsNotEmpty()
        {
            var field = new VideoField() { Compulsory = true };

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_AnyValue_IsEmpty()
        {
            var field = new VideoField() { Compulsory = true };

            var result = field.ValidateValue("video.wmv");

            Assert.That(result, Is.Empty);
        }
    }
}
