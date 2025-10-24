namespace Adapting.Core.Tests.Metadata
{
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class FieldTests
    {
        [Test]
        public void ValidateFile_WithValidFile_ReturnsEmpty()
        {
            var field = new FileField();

            var result = field.ValidateFile("file.pdf", "pdf,xls,doc".Split(','));

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void ValidateFile_WithInvalidFile_ReturnsMessage()
        {
            var field = new FileField();

            var result = field.ValidateFile("file.pdf", "xls,doc".Split(','));

            Assert.That(result, Is.Not.Empty);
        }
    }
}
