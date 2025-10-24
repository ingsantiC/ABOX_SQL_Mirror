using System.Web.Routing;

namespace Adapting.Document.Tests.Controllers
{
    using System.Linq;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Document.Controllers;
    using Document.Domain;
    using Models;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class CaseFolderElementControllerFixture : DocumentBaseControllerFixture
    {
        private CaseFolderElementsController controller;

        [SetUp]
        public void CaseFolderElementControllerFixtureSetup()
        {
            Container.Register(Component.For<CaseFolderElementsController>());

            controller = Container.Resolve<CaseFolderElementsController>();

            Builder.InitializeController(controller);

            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()), new RouteCollection());

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewCaseFolderElementActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderElementFormViewModel)));
            }
        }

        [Test]
        public void EditCaseFolderElementActionTest()
        {
            var model = new CaseFolderElementFormViewModel
            {
                Id = 1
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderElementFormViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderElementFormViewModel).Item.Name, Is.EqualTo("DNI"));
            }
        }

        [Test]
        public void SaveCaseFolderElementActionTest()
        {
            var model = new CaseFolderElementFormViewModel
            {
                Id = 1,
                Item = DocumentService.GetCaseFolderElement(1)
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteCaseFolderElementTest()
        {
            var model = new CaseFolderElementFormViewModel
            {
                Id = 1,
                Item= new CaseFolderElement{CaseFolderType = new CaseFolderType()}
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowCaseFolderElementActionTest()
        {
            var model = new CaseFolderElementFormViewModel
            {
                Id = 1
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderElementFormViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderElementFormViewModel).Item.Name, Is.EqualTo("DNI"));
            }
        }

        [Test]
        public void ListCaseFolderElementsActionTest()
        {
            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                controller.Request.QueryString.Add("CaseFolderTypeId", Guid.Empty.ToString());

                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderElementListViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderElementListViewModel).Items.ToList(), Is.EqualTo(DocumentService.FindCaseFolderElementsByType(null)));
            }
        }
    }
}
