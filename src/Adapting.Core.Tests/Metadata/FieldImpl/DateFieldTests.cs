namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using System;
    using System.Globalization;
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class DateFieldTests
    {
        [Test]
        public void MinDate_WithInvariantFormattedDate_ReturnsDateTime()
        {
            var field = new DateField() {MinValue = "31/12/2009"};

            var date = field.MinDate;

            Assert.That(date.HasValue);
            Assert.That(date.Value.Day, Is.EqualTo(31));
        }

        [Test]
        public void MaxDate_WithInvariantFormattedDate_ReturnsDateTime()
        {
            var field = new DateField() { MaxValue = "31/12/2009" };

            var date = field.MaxDate;

            Assert.That(date.HasValue);
            Assert.That(date.Value.Day, Is.EqualTo(31));
        }

        [Test]
        public void Validate_WithConsistentValues_DoesntAddMessages()
        {
            var field = new DateField() {MinValue = "01/12/2009", MaxValue = "31/12/2009", DefaultValue = "15/12/2009"};

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithOutOfRangeDefaultValues_AddsMessages()
        {
            var field = new DateField() { MinValue = "01/12/2009", MaxValue = "31/12/2009", DefaultValue = "15/11/2009" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithMinValue_DoesntAddMessages()
        {
            var field = new DateField() { MinValue = "30/12/2009" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithMaxValue_DoesntAddMessages()
        {
            var field = new DateField() { MaxValue = "31/12/2009" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithInvalidValues_AddsMessages()
        {
            var field = new DateField() { MinValue = "30/12/2009", MaxValue = "29/12/2009", DefaultValue = "31/01/2010" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithEqualDates_DoesntAddMessages()
        {
            var field = new DateField() { MinValue = "31/12/2009", MaxValue = "31/12/2009", DefaultValue = "31/12/2009" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithInvertedDates_AddsMessages()
        {
            var field = new DateField() { MinValue = "31/12/2009", MaxValue = "30/12/2009", DefaultValue = "31/12/2009" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new DateField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsory_IsNotEmpty()
        {
            var field = new DateField() { Compulsory = true };

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithCurrentCultureDate_IsEmpty()
        {
            var field = new DateField();

            var result = field.ValidateValue(DateTime.Now.ToShortDateString());

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithNotMatchingCultureDate_IsNotEmpty()
        {
            var field = new DateField();

            var result = field.ValidateValue(new DateTime(2009, 12, 31).ToString(CultureInfo.InvariantCulture));

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithOutOfRangeDate_IsNotEmpty()
        {
            var field = new DateField() { MinValue = "01/12/2009", MaxValue = "31/12/2009" };

            var result = field.ValidateValue("01/11/2009");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithInRangeDate_IsEmpty()
        {
            var field = new DateField() { MinValue = "01/12/2009", MaxValue = "31/12/2009" };

            var result = field.ValidateValue("01/12/2009");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithInUpperRangeDate_IsEmpty()
        {
            var field = new DateField() { MinValue = "01/12/2009", MaxValue = "31/12/2009" };

            var result = field.ValidateValue("31/12/2009");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithInvalidDates_ContainsErrors()
        {
            var field = new DateField() { DefaultValue = "54/22/34", MinValue = "21/21/2009", MaxValue = "34/19/2009" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(3));
        }
    }
}
