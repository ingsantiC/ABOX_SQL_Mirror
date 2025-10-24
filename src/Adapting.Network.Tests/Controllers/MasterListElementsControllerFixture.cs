namespace Adapting.Network.Tests.Controllers
{
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Util;
    using Models.Contents;
    using Network.Controllers.CustomFields;
    using NUnit.Framework;

    public class MasterListElementsControllerFixture : NetworkBaseControllerFixture
    {
        private MasterListElementsController Controller { get; set; }

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<MasterListElementsController>());
            
            var urlHelper = WebTestHelpers.CreateUrlHelper(new ViewDataDictionary());

            Controller = Container.Resolve<MasterListElementsController>();

            Controller.Url = urlHelper;

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(Controller);

            Controller.ValueProvider = new TestValueProvider();
        }


        [Test]
        public void CreateMasterListElementActionTest()
        {
            var masterList = new MasterListElement { Value = new CultureString("es-ES", "Master test"), Code = "test01" };

            var model = new MasterListElementFormViewModel
            {
                Item = masterList
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(Controller.TempData[MessageType.Success], Controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void EditMasterListElementActionTest()
        {
            var masterListElement = CustomFieldService.GetMasterListElement(1);

            var model = new MasterListElementFormViewModel
                            {
                                Id = 1,
                                Item= masterListElement
                            };

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = Controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MasterListElementFormViewModel)));
            }
        }

        [Test]
        public void UpdateMasterListElementActionTest()
        {
            var masterListElement = CustomFieldService.GetMasterListElement(1);

            var model = new MasterListElementFormViewModel
            {
                Id = 1,
                Item = masterListElement
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(Controller.TempData[MessageType.Success], Controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteMasterListElementTest()
        {
            var masterListElement = CustomFieldService.GetMasterListElement(1);

            var model = new MasterListElementFormViewModel
            {
                Id = 1,
                Item = masterListElement
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowMasterListElementActionTest()
        {
            var masterListElement = CustomFieldService.GetMasterListElement(1);

            var model = new MasterListElementFormViewModel
            {
                Id = 1,
                Item = masterListElement
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = Controller.Show(model) as ViewResult;

                Assert.That(result != null);
                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MasterListElementFormViewModel)));
            }
        }

        [Test]
        public void ListMasterListElementActionTest()
        {
            using (Mocks.Record())
            {
                //Expect.Call(this.masterListElemntLisModelBinder.IsMatch(typeof (MasterListElementListViewModel))).Return
                //    (true);
                //Expect.Call(this.masterListElemntLisModelBinder.BindModel(null, null)).IgnoreArguments().Return(
                //    new MasterListElementListViewModel() {id =1, MasterList = CustomFieldService.GetMasterList(Guid.NewGuid())});
            }

            using (Mocks.Playback())
            {
                var result = Controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result != null);
                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MasterListElementListViewModel)));
            }
        }
    }
}
