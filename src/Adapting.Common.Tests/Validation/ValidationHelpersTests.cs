namespace Adapting.Common.Tests.Validation
{
    using System.Collections.Generic;
    using Common.Validation;
    using NUnit.Framework;

    [TestFixture]
    public class ValidationHelpersTests
    {
        [Test]
        public void IsSupportedExtension_WithDot_IsFalse()
        {
            var result = ValidationHelpers.IsSupportedExtension(".", new List<string>());

            Assert.That(result, Is.False);
        }

        [Test]
        public void IsValidNif_WithEmpty_ReturnsFalse()
        {
            var result = ValidationHelpers.IsValidNif("");

            Assert.That(result, Is.False);
        }

        [Test]
        public void IsValidNif_WithLonger_ReturnsFalse()
        {
            var nif = "123456789A";

            var result = ValidationHelpers.IsValidNif(nif);

            Assert.That(result, Is.False);
        }

        [Test]
        public void IsValidNif_WithInvalidLetter_IsFalse([Values("12345678A")] string nif)
        {
            var result = ValidationHelpers.IsValidNif(nif);

            Assert.That(result, Is.False);
        }

        [Test]
        public void IsValidNif_WithValidLetter_IsTrue([Values("64979585P")] string nif)
        {
            var result = ValidationHelpers.IsValidNif(nif);

            Assert.That(result, Is.True);
        }

        [Test]
        public void IsValidNif_WithInvalidCif_IsFalse([Values("B123456878")]string nif)
        {
            var result = ValidationHelpers.IsValidNif(nif);

            Assert.That(result, Is.False);
        }

        [Test]
        public void IsValidNif_WithValidCif_IsTrue([Values("S2826001F", "B96822119", "F46078986", "H46746830")]string nif)
        {
            var result = ValidationHelpers.IsValidNif(nif);

            Assert.That(result, Is.True);
        }

        [Test]
        public void IsValidNif_WithValidNie_IsTrue([Values("X3646470G", "Y1689602J", "Z9259092X")] string nif)
        {
            var result = ValidationHelpers.IsValidNif(nif);

            Assert.That(result, Is.True);
        }
    }
}
