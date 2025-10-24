namespace Adapting.Common.Tests.Validation
{
    using Common.Culture;
    using Common.Validation;
    using NUnit.Framework;

    [TestFixture]
    public class NotEmptyCultureStringValidatorTests
    {
        [Test]
        public void IsValid_WithValidCultureString_Validates()
        {
            var cs = new CultureString("es", "Text");
            var validator = new NotEmptyCultureStringValidator();

            Assert.That(validator.IsValid(cs, null), Is.True);
        }

        [Test]
        public void IsValid_WithEmptyCultureString_Validates()
        {
            var cs = new CultureString("es", string.Empty);
            var validator = new NotEmptyCultureStringValidator();

            Assert.That(validator.IsValid(cs, null), Is.False);
        }

        [Test]
        public void IsValid_WithNullCultureString_Validates()
        {
            CultureString cs = null;
            var validator = new NotEmptyCultureStringValidator();

            Assert.That(validator.IsValid(cs, null), Is.False);
        }
    }
}
