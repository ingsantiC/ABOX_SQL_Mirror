namespace Adapting.Core.Tests.Web.Binding
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Windsor;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Core.Contents;
    using Core.Metadata;
    using Core.TestHelpers.Web;
    using Core.Web.Binding;
    using Core.Web.Metadata;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using TestHelpers;

    [TestFixture]
    public class ModelBindingHelperFixture
    {
        private ModelBindingHelper helper;
        private ModelBindingContext context;
        private TestValueProvider valueProvider;

        protected IServiceLocator Locator { get; set; }

        protected IWindsorContainer Container { get; private set; }

        protected MockRepository Mocks { get; private set; }

        private IGlobalSettings GlobalSettings { get; set; }

        [SetUp]
        public void Init()
        {
            var controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
            this.valueProvider = new TestValueProvider();

            this.context = new ModelBindingContext
                          {
                              ModelName = "test",
                              ModelState = controller.ModelState,
                              ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(string)),
                              ValueProvider = valueProvider
                          };

            this.helper = new ModelBindingHelper(this.context);

            this.Mocks = new MockRepository();

            this.Container = new WindsorContainer();

            this.Locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);

            this.GlobalSettings = this.Mocks.DynamicMock<IGlobalSettings>();            
            
            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(GlobalSettings));
        }

        [TearDown]
        public void CleanUp()
        {
            //ValueProviders.Providers.Remove(this.valueProvider);
        }

        [Test]
        public void CanBindText()
        {
            this.valueProvider.Add("text", new ValueProviderResult("test", "test", CultureInfo.CurrentCulture));

            var result = this.helper.BindText("text");
            var fake = this.helper.BindText("notfound");

            Assert.AreEqual("test", result);
            Assert.IsEmpty(fake);
        }

        [Test]
        public void CanBindGuid()
        {
            var guid = Guid.NewGuid();
            this.valueProvider.Add("guid", new ValueProviderResult(guid, guid.ToString(), CultureInfo.CurrentCulture));

            var result = this.helper.BindGuid("guid");
            var fake = this.helper.BindText("notfound");

            Assert.AreEqual(guid, result);
            Assert.IsEmpty(fake);
        }

        [Test]
        public void CanBindCultureString()
        {
            var cultureString = new CultureString("<string default=\"es\"><value lang=\"es\">Traducir</value><value lang=\"en\">Translate</value></string>");

            this.valueProvider.Add("es-ES-cultureString", new ValueProviderResult(cultureString, "Traducir", CultureInfo.CurrentCulture));
            this.valueProvider.Add("en-EN-cultureString", new ValueProviderResult(cultureString, "Translate", CultureInfo.CurrentCulture));
            
            using (Mocks.Record())
            {
                Expect.Call(this.GlobalSettings.AvailableCultures).Return(new[] {"es-ES", "en-EN"});
            }
            using(Mocks.Playback())
            {
                var result = this.helper.BindCultureString("cultureString");
                var fake = this.helper.BindCultureString("notfound");

                Assert.AreEqual(cultureString.ToString(), result.ToString());
                Assert.IsFalse(fake.Languages.Any());
            }
        }

        [Test]
        public void BindCultureString_WithoutDefaultLanguageValue_DefaultLanguageIsNotNull()
        {
            var cultureString = new CultureString("<string default=\"fr\"><value lang=\"fr\"></value><value lang=\"en\">Translate</value></string>");

            //this.valueProvider.Add("es-ES-cultureString", new ValueProviderResult(cultureString, "Traducir", CultureInfo.CurrentCulture));
            this.valueProvider.Add("en-EN-cultureString", new ValueProviderResult(cultureString, "Translate", CultureInfo.CurrentCulture));

            using (Mocks.Record())
            {
                Expect.Call(this.GlobalSettings.AvailableCultures).Return(new[] {"es-ES", "en-EN"});
            }
            using (Mocks.Playback())
            {
                var result = this.helper.BindCultureString("cultureString");
                var fake = this.helper.BindCultureString("notfound");

                var expectedCultureString = new CultureString("<string default=\"fr\"><value lang=\"fr\">Translate</value><value lang=\"en\">Translate</value></string>");

                Assert.AreNotEqual(cultureString.ToString(), result.ToString());
                Assert.IsFalse(fake.Languages.Any());
                Assert.AreEqual(expectedCultureString.ToString(), result.ToString());
            }                        
        }


        [Test]
        public void BindCultureString_IsDiferentUserLanguageToDefaultLanguageAndDefaultLanguageIsEmpty_DefaultLanguageValueIsEqualToUserLanguageValue()
        {            
            var cultureString = new CultureString("<string default=\"fr\"><value lang=\"en\">Translate</value></string>");

            this.valueProvider.Add("es-ES-cultureString", new ValueProviderResult(cultureString, "Traducir", CultureInfo.CurrentCulture));
            this.valueProvider.Add("fr-cultureString", new ValueProviderResult(cultureString, "en frances", CultureInfo.CurrentCulture));

             using (Mocks.Record())
            {
                Expect.Call(this.GlobalSettings.AvailableCultures).Return(new[] {"en-EN","fr"});
            }
             using (Mocks.Playback())
             {
                 var result = this.helper.BindCultureString("cultureString");
                 var fake = this.helper.BindCultureString("notfound");

                 var expectedCultureString = new CultureString("<string default=\"fr\"><value lang=\"fr\">en frances</value><value lang=\"es\">Traducir</value><value lang=\"en\">Traducir</value></string>");

                 Assert.AreNotEqual(cultureString.ToString(), result.ToString());
                 Assert.IsFalse(fake.Languages.Any());
                 Assert.AreEqual(expectedCultureString.ToString(), result.ToString());
             }
        }

        [Test]
        public void CanBindCheckbox()
        {
            this.valueProvider.Add("cb", new ValueProviderResult(new[] { "true", "false" }, "true,false", CultureInfo.CurrentCulture));

            var result = this.helper.BindBool("cb");
            var fake = this.helper.BindBool("notfound");

            Assert.IsTrue(result);
            Assert.IsFalse(fake);
        }

        [Test]
        public void CanBindNullableDateTime()
        {
            this.valueProvider.Add("date", new ValueProviderResult(new DateTime(2000, 1, 1), "01/01/2000", CultureInfo.CurrentCulture));

            var result = this.helper.BindNullableDateTime("date");
            var fake = this.helper.BindNullableDateTime("notfound");

            Assert.IsTrue(result.HasValue);
            Assert.AreEqual(new DateTime(2000, 1, 1), result.Value);
            Assert.IsFalse(fake.HasValue);
            Assert.IsNull(fake);
        }

        [Test]
        public void CanBindCheckboxList()
        {
            var service = MockRepository.GenerateMock<ICustomFieldService>();

            this.valueProvider.Add("cblist", new ValueProviderResult(new[] { "1", "2" }, "1,2", CultureInfo.CurrentCulture));

            service.Expect(x => service.GetField(1)).Return(new StringField());

            var result = this.helper.BindIdList("cblist", x => service.GetField(x));
            var fake = this.helper.BindIdList("notfound", x => service.GetField(x));

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(0, fake.Count);
        }

        [Test]
        public void CanBindIdDropDownList()
        {
            var service = MockRepository.GenerateMock<ICustomFieldService>();    

            this.valueProvider.Add("ddlist", new ValueProviderResult("1", "1", CultureInfo.CurrentCulture));

            service.Expect(x => service.GetField(1)).Return(new StringField());

            var result = this.helper.BindEntityById("ddlist", x => service.GetField(x));
            var fake = this.helper.BindEntityById("notfound", x => service.GetField(x));

            Assert.IsNotNull(result);
            Assert.IsNull(fake);
        }

        [Test]
        public void CanBindGuidDropDownList()
        {
            var service = MockRepository.GenerateMock<IContentService>();

            this.valueProvider.Add("ddlist", new ValueProviderResult(Guid.Empty, Guid.Empty.ToString(), CultureInfo.CurrentCulture));

            service.Expect(x => service.GetContent(Guid.Empty)).Return(new TestContent());
            service.Replay();

            var result = this.helper.BindEntityByGuid("ddlist", x => service.GetContent(x));
            var fake = this.helper.BindEntityByGuid("notfound", x => service.GetContent(x));

            Assert.IsNotNull(result);
            Assert.IsNull(fake);

            service.VerifyAllExpectations();
        }

        [Test]
        public void BindDateAndTime()
        {
            var expectedDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 8, 10, 0);

            this.valueProvider.Add("name_hour", new ValueProviderResult(8, "8", CultureInfo.CurrentCulture));
            this.valueProvider.Add("name_minute", new ValueProviderResult(10, "10", CultureInfo.CurrentCulture));
            this.valueProvider.Add("name",new ValueProviderResult(DateTime.Now.ToShortDateString(),DateTime.Now.ToShortDateString(),CultureInfo.CurrentCulture));


            var result =helper.BindDateAndTime("name");

            Assert.IsNotNull(result);
            Assert.AreEqual(result, expectedDateTime);
        }
    }
}