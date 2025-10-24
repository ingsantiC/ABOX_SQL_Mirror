namespace Adapting.Core.Tests.Web.Binding
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.TestHelpers;
    using Core.Web.Binding;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Core.Web.Settings;

    [TestFixture]
    public class SmartModelBinderFixture : ComplexTestBase
    {
        private ICookieContainer CookieContainer;
        [Test]
        public void CanUseAFilteredModelBinder()
        {
            var mocks = new MockRepository();

            var filteredBinder = mocks.DynamicMock<IFilteredModelBinder>();
            CookieContainer = mocks.DynamicMock<ICookieContainer>();

            Container.Kernel.Register(Component.For<ICookieContainer>().Instance(this.CookieContainer));

            using (mocks.Record())
            {
                filteredBinder.Expect(x => filteredBinder.IsMatch(typeof(string))).Return(true);
                filteredBinder.Expect(x => filteredBinder.BindModel(null, null)).IgnoreArguments().Return("value");
            }

            using (mocks.Playback())
            {
                var binder = new SmartModelBinder(new List<IFilteredModelBinder> { filteredBinder });

                var context = new ModelBindingContext
                                  {
                                      ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(string)),
                                  };

                var result = binder.BindModel(null, context);

                Assert.IsNotNull(result);
                Assert.IsInstanceOf(typeof(string), result);
                Assert.AreEqual("value", result);
            }

            mocks.VerifyAll();
        }
    }
}