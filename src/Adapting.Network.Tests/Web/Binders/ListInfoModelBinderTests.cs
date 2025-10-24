namespace Adapting.Network.Tests.Web.Binders
{
    using System.Web.Mvc;
    using Adapting.Core.TestHelpers;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using Network.Web.Binders;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ListInfoModelBinderTests : ComplexTestBase
    {
        private ListInfoModelBinder binder;
        private TestController controller;
        private ModelBindingContext context;

        private MockRepository mocks { get; set; }

        private IGlobalSettings GlobalSettings { get; set; }

        [SetUp]
        public void Init()
        {
            mocks = new MockRepository();

            GlobalSettings = mocks.StrictMock<IGlobalSettings>();

            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));

            binder = new ListInfoModelBinder();
            controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();

            controller.ValueProvider = new TestValueProvider();

            context = new ModelBindingContext
            {
                ModelName = "listInfo",
                ModelState = controller.ModelState,
                ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(ListInfo)),
                ValueProvider = controller.ValueProvider
            };
        }

        [Test]
        public void DefaultAssignation()
        {
            Assert.IsTrue(binder.IsMatch(typeof(ListInfo)));
        }

        [Test]
        public void CanBindWithDefaultData()
        {            
            using (mocks.Record())
            {
                Expect.Call(GlobalSettings.PageSize).IgnoreArguments().Return(25);             
            }
            using (mocks.Playback())
            {
                var listInfo = (ListInfo)binder.BindModel(controller.ControllerContext, context);

                Assert.IsNotNull(listInfo);
                Assert.AreEqual(1, listInfo.Page);
                Assert.AreEqual(25, listInfo.PageSize);
                Assert.AreEqual(null, listInfo.SortColumn);
                Assert.IsFalse(listInfo.SortAscending);
            }
        }

        [Test]
        public void CanBindWithExtraInformation()
        {
            var queryString = controller.ControllerContext.HttpContext.Request.QueryString;

            queryString.Add("page", "10");
            queryString.Add("pageSize", "50");
            queryString.Add("orderBy", "Name,true");

            var listInfo = (ListInfo)binder.BindModel(controller.ControllerContext, context);

            Assert.IsNotNull(listInfo);
            Assert.AreEqual(10, listInfo.Page);
            Assert.AreEqual(50, listInfo.PageSize);
            Assert.AreEqual("Name", listInfo.SortColumn);
            Assert.IsTrue(listInfo.SortAscending);
        }
    }
}
