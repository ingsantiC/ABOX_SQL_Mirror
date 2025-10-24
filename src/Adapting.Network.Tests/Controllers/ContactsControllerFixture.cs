namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Network.Controllers;
    using Adapting.Network.Models;
    using Castle.MicroKernel.Registration;
    using NUnit.Framework;

    [TestFixture]
    public class ContactsControllerFixture : NetworkBaseControllerFixture
    {
        private ContactController controller;

        [SetUp]
        public void CaseFolderTypeControllerFixtureSetup()
        {
            Container.Register(Component.For<ContactController>());

            controller = Container.Resolve<ContactController>();
            
            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewContactActionTest()
        {
            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(ContactFormViewModel)));
            }
        }

        [Test]
        public void EditContactActionTest()
        {
            var model = new ContactFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(ContactFormViewModel)));
                Assert.That((result.ViewData.Model as ContactFormViewModel).Item.FirstName, Is.EqualTo("Contacto"));
            }
        }

        [Test]
        public void SaveContactActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new ContactFormViewModel
            {
                Id = guid,
                Item = UserService.GetContact(guid)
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
        public void DeleteContactTest()
        {
            var guid = Guid.NewGuid();
            var model = new ContactFormViewModel
            {
                Id = guid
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
        public void ShowCaseFolderTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new ContactFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(ContactFormViewModel)));
                Assert.That((result.ViewData.Model as ContactFormViewModel).Item.FirstName, Is.EqualTo("Contacto"));
            }
        }

        [Test]
        public void ListCaseFolderTypesActionTest()
        {
            
            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(ContactListViewModel)));
                Assert.That((result.ViewData.Model as ContactListViewModel).Items.ToList(), Is.EqualTo(UserService.FindAllContact()));
            }
        }
    }
}
