namespace Adapting.Common.Tests.Validation
{
    using System;
    using Common.Validation;
    using NUnit.Framework;

    [TestFixture]
    public class ValidDateValidatorTests
    {
        [Test]
        public void IsValid_WithInRangeData_IsTrue()
        {
            DateTime? date;
            var val = new ValidDateValidator();

            date = new DateTime(1900, 1, 1);
            Assert.That(val.IsValid(date, null), Is.True);

            date = new DateTime(2099, 1, 1);
            Assert.That(val.IsValid(date, null), Is.True);
        }

        [Test]
        public void IsValid_WithOutOfRangeData_IsFalse()
        {
            DateTime? date;
            var val = new ValidDateValidator();

            date = new DateTime(1899, 1, 1);
            Assert.That(val.IsValid(date, null), Is.False);

            date = new DateTime(2100, 1, 1);
            Assert.That(val.IsValid(date, null), Is.False);
        }
        
        [Test]
        public void IsValid_WithNullDate_IsFalse()
        {
            DateTime? date = null;
            var val = new ValidDateValidator();

            Assert.That(val.IsValid(date, null), Is.False);
        }
    }
}