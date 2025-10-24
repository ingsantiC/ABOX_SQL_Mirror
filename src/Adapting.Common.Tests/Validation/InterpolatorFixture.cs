namespace Adapting.Common.Tests.Validation
{
    using System.Globalization;
    using System.Linq;
    using System.Threading;
    using NHibernate.Validator.Constraints;
    using NHibernate.Validator.Engine;
    using NUnit.Framework;

    [TestFixture]
    public class InterpolatorFixture
    {
        private ValidatorEngine ve;

        [SetUp]
        public void Setup()
        {
            this.ve = new ValidatorEngine();

            this.ve.Configure();
        }

        [Test]
        public void Validate_WithDefaultCulture_GetsCorrectMessage()
        {
            var o = new ValidatedObject();
            
            o.LengthTested = string.Empty;

            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            var errors = this.ve.Validate(o);

            Assert.That(errors.Count(), Is.GreaterThan(0));

            var error = errors[0];

            Assert.That(error.Message, Is.EqualTo("Length must be between 5 and 25."));
        }

        [Test]
        public void Validate_WithSpecifiedCulture_GetsCorrectMessage()
        {
            var o = new ValidatedObject();

            o.LengthTested = string.Empty;

            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");

            var errors = this.ve.Validate(o);
            var error = errors[0];

            Assert.That(error.Message, Is.EqualTo("La longitud debe estar entre 5 y 25."));
        }

        [Test]
        public void Validate_WithCorrectValue_StillPasses()
        {
            var o = new ValidatedObject();

            o.LengthTested = "12345";

            Assert.That(this.ve.IsValid(o));

            o.LengthTested = "1234567890123456789012345";

            Assert.That(this.ve.IsValid(o));
        }
    }

    public class ValidatedObject
    {
        [Length(5, 25)]
        public string LengthTested { get; set; }
    }
}