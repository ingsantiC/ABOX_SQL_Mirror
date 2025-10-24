namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class NifFieldTests
    {
        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new NifField();

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithOkCif_IsEmpty()
        {
            var field = new NifField();

            var result = field.ValidateValue("24375385P");

            Assert.IsNullOrEmpty(result);
        }

        [Test]
        public void Validate_WithWrongCif_IsNotEmpty()
        {
            var field = new NifField();

            var result = field.ValidateValue("24375385F");

            Assert.IsNotNullOrEmpty(result);
        }
    }
}
