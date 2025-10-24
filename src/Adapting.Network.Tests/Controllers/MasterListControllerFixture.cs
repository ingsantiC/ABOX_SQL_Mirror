namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Util;
    using Models.Contents;
    using Network.Controllers.CustomFields;
    using NUnit.Framework;

    public class MasterListControllerFixture : NetworkBaseControllerFixture
    {
        private MasterListsController Controller { get; set; }

        [SetUp]
        public void SetupFixture()
        {
            Container.Kernel.Register(Component.For<MasterListsController>());
          
            var urlHelper = WebTestHelpers.CreateUrlHelper(new ViewDataDictionary());

            Controller = Container.Resolve<MasterListsController>();

            Controller.Url = urlHelper;

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(Controller);

            Controller.ValueProvider = new TestValueProvider();
        }        


        [Test]
        public void CreateMasterListActionTest()
        {
            var masterList = new MasterList { Name = "Master test", Code = "test01" };

            var model = new MasterListFormViewModel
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
        public void EditMasterListActionTest()
        {
            var model = new MasterListFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = Controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MasterListFormViewModel)));                
            }
        }

        [Test]
        public void UpdateMasterListActionTest()
        {
            var masterList = CustomFieldService.GetMasterList(Guid.NewGuid());

            var model = new MasterListFormViewModel
            {
                Id = Guid.NewGuid(),
                Item = masterList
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
        public void DeleteMasterListTest()
        {
            var model = new MasterListFormViewModel
            {
                Id = Guid.NewGuid()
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
        public void ShowMasterListActionTest()
        {
            var model = new MasterListFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = Controller.Show(model) as ViewResult;

                Assert.That(result != null);
                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MasterListFormViewModel)));
            }
        }

        [Test]
        public void ListMasterListActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result != null);
                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(MasterListListViewModel)));
            }
        }
    }
}
