namespace Adapting.Core.Tests.Metadata.FieldImpl
{
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Windsor;
    using Core.Web.Metadata;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CurrencyFieldTests
    {
        protected IServiceLocator Locator { get; set; }

        protected IWindsorContainer Container { get; private set; }

        public MockRepository Mocks { get; private set; }

        public IGlobalSettings GlobalSettings { get; set; }

        [SetUp]
        public void SetUpFixture()
        {
            this.Mocks = new MockRepository();

            this.Container = new WindsorContainer();
            
            this.Locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);

            GlobalSettings = Mocks.StrictMock<IGlobalSettings>();

            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));
        }

        [Test]
        public void Validate_WithInvalidDefaultValue_FailsAndAddsMessage()
        {
            using (Mocks.Record())
            {
                //Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField {DefaultValue = "no currency value"};

                var result = field.ValidateDefinition();

                Assert.That(result.Count, Is.EqualTo(1));
            }
        }

        [Test]
        public void FormatValue_InvalidValue_Return0()
        {            
            var field = new CurrencyField();

            var result = field.ViewValue(null, "invalid quantity",null);

            Assert.AreEqual("invalid quantity", result.ToString());
        }

        [Test]
        public void FormatValue_SpanishCulture_ValidValue()
        {            
            using (Mocks.Record())
            {
                Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES").Repeat.Twice();
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField();

                var value = field.ViewValue(null, "1245,5999",null);

                Assert.IsTrue(value.ToString().EndsWith("€"));

                Assert.AreEqual("1.245,60 €", value.ToString());

                value = field.ViewValue(null, "0,126",null);

                Assert.AreEqual("0,13 €", value.ToString());
            }
        }

        [Test]
        public void FormatValue_UnitedStateCulture_ValidValue()
        {            
            using (Mocks.Record())
            {
                Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("en-US").Repeat.Times(3);
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField();

                var value = field.ViewValue(null, "1245,5999",null);

                Assert.IsTrue(value.ToString().StartsWith("$"));

                Assert.AreEqual("$1,245.60", value.ToString());

                value = field.ViewValue(null, "0,126",null);

                Assert.AreEqual("$0.13", value.ToString());

                value = field.ViewValue(null, "126",null);

                Assert.AreEqual("$126.00", value.ToString());
            }
        }

        [Test]
        public void FormatValue_UnitedKingdomCulture_ValidValue()
        {
            using (Mocks.Record())
            {
                Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("en-GB").Repeat.Twice();
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField();

                var value = field.ViewValue(null, "1245,5999",null);

                Assert.IsTrue(value.ToString().StartsWith("£"));

                Assert.AreEqual("£1,245.60", value.ToString());

                value = field.ViewValue(null, "0,126",null);

                Assert.AreEqual("£0.13", value.ToString());
            }
        }

        [Test]
        public void Validate_WithGoodConstraints_DoesntAddMessages()
        {
            
            using (Mocks.Record())
            {
                //Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("en-US");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField {MinValue = "0,23", MaxValue = "12", DefaultValue = "8,549"};

                var result = field.ValidateDefinition();

                Assert.That(result, Is.Empty);
            }
        }

        [Test]
        public void Validate_WithBadConstraints_AddsMessages()
        {
            using (Mocks.Record())
            {
                //Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField {MinValue = "1,0", MaxValue = "2", DefaultValue = "3,0"};

                var result = field.ValidateDefinition();

                Assert.That(result.Count, Is.EqualTo(1));
            }
        }

        [Test]
        public void Validate_WithIncorrectDefaultValue_AddsMessages()
        {
            var field = new CurrencyField { MinValue = "1,0", MaxValue = "2", DefaultValue = "klj" };

                var result = field.ValidateDefinition();

                Assert.That(result.Count, Is.EqualTo(1));
            
        }

        [Test]
        public void Validate_WithBadValues_AddsMessages()
        {
            using (Mocks.Record())
            {
                //Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField {MinValue = "x", MaxValue = "y", DefaultValue = "z"};

                var result = field.ValidateDefinition();

                Assert.That(result.Count, Is.EqualTo(3));
            }
        }

        [Test]
        public void Validate_WithInvertedValues_AddsMessages()
        {
            using (Mocks.Record())
            {
                //Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField { MinValue = "2", MaxValue = "1", DefaultValue = "1,4" };

                var result = field.ValidateDefinition();

                Assert.That(result.Count, Is.EqualTo(1));
            }
        }

        [Test]
        public void Validate_WithEmpty_HasNoErrorMessages()
        {
            using (Mocks.Record())
            {
                //Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField();

                var result = field.ValidateValue(string.Empty);

                Assert.That(result, Is.Empty);
            }
        }

        [Test]
        public void Validate_WithEmptyCompulsory_HasErrorMessages()
        {
            using (Mocks.Record())
            {
                //Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField {Compulsory = true};

                var result = field.ValidateValue(string.Empty);

                Assert.That(result, Is.Not.Empty);
            }
        }


        [Test]
        public void Validate_WithUpperOutOfRangeValue_HasNoErrorMessages()
        {            
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField { MaxValue = "1,3" };

                var result = field.ValidateValue("1,4");

                Assert.That(result, Is.Not.Empty);
            }
        }

        [Test]
        public void Validate_WithLowerOutOfRangeValue_HasNoErrorMessages()
        {            
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField { MinValue = "1,2" };

                var result = field.ValidateValue("1,1");

                Assert.That(result, Is.Not.Empty);
            }
        }

        [Test]
        public void Validate_WithOutOfRangeValue_HasErrorMessages()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField {MinValue = "1,2", MaxValue = "1,3"};

                var result = field.ValidateValue("1,4");

                Assert.That(result, Is.Not.Empty);
            }
        }

        [Test]
        public void Validate_WithInRangeValue_HasNoErrorMessages()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField {MinValue = "1,2", MaxValue = "1,3"};

                var result = field.ValidateValue("1,25");

                Assert.That(result, Is.Empty);
            }
        }

        [Test]
        public void FormatValueWithoutSymbol_SpanishCulture_ValidValue()
        {            
            using (Mocks.Record())
            {
                Expect.Call(GlobalSettings.CurrencyCulture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var field = new CurrencyField();                

                var value = field.FormatValueWithoutSymbol("1245,5999"); 
               
                Assert.AreEqual("1.245,60", value);
            }
        }
    }
}