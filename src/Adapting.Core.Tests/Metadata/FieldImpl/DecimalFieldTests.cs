namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using System.Globalization;
    using System.Threading;
    using Core.Metadata;
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class DecimalFieldTests
    {
        [Test]
        public void CreateValue_WithRaw_IsOk()
        {
            var field = new DecimalField();
            var value = new FieldValue() {Field = field, RawValue = "23456.34"};

            Assert.That(value.RawValue, Is.EqualTo("23456.34"));
            Assert.That(value.Value, Is.EqualTo("23456,34"));
        }

        [Test]
        public void CreateValue_WithValue_IsOk()
        {
            var field = new DecimalField();
            var value = new FieldValue() { Field = field, Value = "23456,34" };

            Assert.That(value.RawValue, Is.EqualTo("23456.34"));
            Assert.That(value.Value, Is.EqualTo("23456,34"));
        }

        [Test]
        public void Validate_WithoutConstraints_DoesntAddMessages()
        {
            var field = new DecimalField(){};

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithGoodConstraints_DoesntAddMessages()
        {
            var field = new DecimalField() { MinValue = "1,0", MaxValue = "2,0", DefaultValue = "1,5"};

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
            Assert.That(field.MinDecimal, Is.EqualTo(1.0));
            Assert.That(field.MaxDecimal, Is.EqualTo(2.0));
        }

        [Test]
        public void Validate_WithGoodConstraintsInEnglish_DoesntAddMessages()
        {
            var culture = CultureInfo.CurrentCulture;

            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            var field = new DecimalField() { MinValue = "1.0", MaxValue = "2.0", DefaultValue = "1.5" };

            var result = field.ValidateDefinition();

            Assert.That(result, Is.Empty);
            Assert.That(field.MinDecimal, Is.EqualTo(1.0));
            Assert.That(field.MaxDecimal, Is.EqualTo(2.0));

            Thread.CurrentThread.CurrentCulture = culture;
        }

        [Test]
        public void Validate_WithBadConstraints_AddsMessages()
        {
            var field = new DecimalField() { MinValue = "1,0", MaxValue = "2", DefaultValue = "3,0" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(field.MinDecimal, Is.EqualTo(1.0));
            Assert.That(field.MaxDecimal, Is.EqualTo(2.0));
        }

        [Test]
        public void Validate_WithBadValues_AddsMessages()
        {
            var field = new DecimalField() { MinValue = "x", MaxValue = "y", DefaultValue = "z" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public void Validate_WithInvertedValues_AddsMessages()
        {
            var field = new DecimalField() { MinValue = "2", MaxValue = "1", DefaultValue = "1,4" };

            var result = field.ValidateDefinition();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Validate_WithEmpty_IsEmpty()
        {
            var field = new DecimalField();

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithEmptyCompulsory_IsNotEmpty()
        {
            var field = new DecimalField() { Compulsory = true };

            var result = field.ValidateValue(string.Empty);

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithValidDecimal_IsEmpty()
        {
            var field = new DecimalField();

            var result = field.ValidateValue("2334,2345");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithInvalidDecimal_IsNotEmpty()
        {
            var field = new DecimalField();

            var result = field.ValidateValue("xyz");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithUpperOutOfRangeValue_IsNotEmpty()
        {
            var field = new DecimalField() { MaxValue = "1,3" };

            var result = field.ValidateValue("1,4");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithLowerOutOfRangeValue_IsNotEmpty()
        {
            var field = new DecimalField() { MinValue = "1,2" };

            var result = field.ValidateValue("1,1");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithOutOfRangeValue_IsNotEmpty()
        {
            var field = new DecimalField() { MinValue = "1,2", MaxValue = "1,3" };

            var result = field.ValidateValue("1,4");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Validate_WithInRangeValue_IsEmpty()
        {
            var field = new DecimalField() { MinValue = "1,2", MaxValue = "1,3" };

            var result = field.ValidateValue("1,25");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void Validate_WithBoundaryRangeValue_IsEmpty()
        {
            var field = new DecimalField() { MinValue = "1,2", MaxValue = "1,3" };

            var result = field.ValidateValue("1,2") + field.ValidateValue("1,3");

            Assert.That(result, Is.Empty);
        }
    }
}
