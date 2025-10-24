namespace Adapting.Network.Tests.Web.Binders
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Metadata;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Metadata;
    using Network.Web.Binders;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CustomFieldsModelBinderFixture
    {
        private IFilteredModelBinder binder;
        private Controller controller;
        private ModelBindingContext context;
        private ICustomFieldService customFieldService;
        private TestValueProvider valueProvider;

        [SetUp]
        public void Init()
        {
            var mocks = new MockRepository();

            customFieldService = mocks.DynamicMock<ICustomFieldService>();

            binder = new CustomFieldsModelBinder() { CustomFieldService = customFieldService };
            controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();

            valueProvider = new TestValueProvider();

            context = new ModelBindingContext
            {
                ModelName = "filter",
                ModelState = controller.ModelState,
                              ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(IList<FieldValue>)),
            };
        }

        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(binder.IsMatch(typeof(IList<FieldValue>)));
        }

        [Test]
        public void CanBindEmptyAccessLogFilter()
        {
            var filter = (IList<FieldValue>)binder.BindModel(controller.ControllerContext, context);

            Assert.IsNotNull(filter);
            Assert.AreEqual(0, filter.Count);
        }

        [Test]
        public void CanBindFillAccessLogFilter()
        {

            controller.Request.Form.Add("field1_1", "val1");
            controller.Request.Form.Add("field2_1", "01/01/2000");
            controller.Request.Form.Add("field3_1", "true");
            controller.Request.Form.Add("field9999_9999", "1");
      

            valueProvider.Add("field1_1", new ValueProviderResult("val1", "val1", CultureInfo.InvariantCulture));
            valueProvider.Add("field2_1", new ValueProviderResult("01/01/2000", "01/01/2000", CultureInfo.InvariantCulture));
            valueProvider.Add("field3_1", new ValueProviderResult("true", "true", CultureInfo.InvariantCulture));
            valueProvider.Add("field9999_9999", new ValueProviderResult("1", "1", CultureInfo.InvariantCulture));

            context.ValueProvider = valueProvider;
        
            customFieldService.Expect(x => customFieldService.GetField(1)).Return(new StringField());
            customFieldService.Expect(x => customFieldService.GetField(2)).Return(new DateField());
            customFieldService.Expect(x => customFieldService.GetField(3)).Return(new BooleanField());
            customFieldService.Expect(x => customFieldService.GetSchema(1)).Return(new Schema()).Repeat.Times(3);
            customFieldService.Expect(x => customFieldService.GetField(9999)).Return(new IntField());
            customFieldService.Expect(x => customFieldService.GetSchema(9999)).Return(new Schema());
            customFieldService.Replay();

            var filter = (IList<FieldValue>)binder.BindModel(controller.ControllerContext, context);

            Assert.IsNotNull(filter);

            customFieldService.VerifyAllExpectations();
        }
    }
}
