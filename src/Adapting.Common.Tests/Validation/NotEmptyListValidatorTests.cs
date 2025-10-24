namespace Adapting.Common.Tests.Validation
{
    using System.Collections.Generic;
    using Common.Validation;
    using NUnit.Framework;

    [TestFixture]
    public class NotEmptyListValidatorTests
    {
        [Test]
        public void IsValid_WithNullList_IsFalse()
        {
            IList<object> list = null;
            var val = new NotEmptyListValidator();

            Assert.That(val.IsValid(list, null), Is.False);
        }

        [Test]
        public void IsValid_WithEmptyList_IsFalse()
        {
            var list = new List<object>();
            var val = new NotEmptyListValidator();

            Assert.That(val.IsValid(list, null), Is.False);
        }

        [Test]
        public void IsValid_WithGoodList_IsTrue()
        {
            var list = new List<object>() {"123"};
            var val = new NotEmptyListValidator();
            Assert.That(val.IsValid(list, null), Is.True);
        }
    }
}
