namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Specialized;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Util;
    using Models.Membership;
    using Network.Controllers;
    using Network.Web.Controllers;
    using Network.Web.Models.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class OrganizationTypesControllerFixture : NetworkBaseControllerFixture
    {
        private OrganizationTypesController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<OrganizationTypesController>());

            controller = Container.Resolve<OrganizationTypesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CreateOrganizationTypeActionTest()
        {
            OrganizationType organizationType = this.GetOrganizationType(this.Form);

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var model = new OrganizationTypeFormViewModel();
                model.Item = new OrganizationType();
                model.Item.Code = "testcode";
                model.Item.Name = new CultureString("es","TestName");
                model.Item.Description = "description";

                var result = controller.Save(model) as RedirectToRouteResult;

        
                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData[MessageType.Success], controller.Resource("Messages, NewOK"), "Mensaje esperado");

            }
        }

        [Test]
        public void NewOrganizationTypeActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationTypeFormViewModel)));
            }
        }

        [Test]
        public void EditOrganizationTypeActionTest()
        {
            OrganizationType organizationType = UserService.GetOrganizationType(new Guid());

            var model = new OrganizationTypeFormViewModel() {Id = organizationType.Id};

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                

                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationTypeFormViewModel)));
                Assert.That((result.ViewData.Model as OrganizationTypeFormViewModel).Item.Code, Is.EqualTo("code1"));
            }
        }

        [Test]
        public void UpdateOrganizationTypeActionTest()
        {
           
            OrganizationType organizationType = UserService.GetOrganizationType(new Guid());

           

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var model = new OrganizationTypeFormViewModel() { Id = new Guid("79F0A0C9-5C10-4DE2-97DD-C267657141E3") };
                model.Item = new OrganizationType();
                model.Item.Name = new CultureString("es", "test");

                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"],controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteOrganizationTypeTest()
        {
            OrganizationType organizationType = UserService.GetOrganizationType(new Guid());

            var model = new OrganizationTypeFormViewModel() { Id = organizationType.Id };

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
        public void ShowOrganizationTypeActionTest()
        {
            var model = new OrganizationTypeFormViewModel() { Id = Guid.Empty };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationTypeFormViewModel)));
            }
        }

        [Test]
        public void ListOrganizationTypeActionTest()
        {
           
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo() { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationTypeListViewModel)));
                Assert.That(((OrganizationTypeListViewModel)result.ViewData.Model).Items.ToList(), Is.EqualTo(UserService.FindAllOrganizationTypes().ToList()));
            }
        }

        private OrganizationType GetOrganizationType(NameValueCollection values)
        {
            OrganizationType organizationType = UserService.GetOrganizationType(new Guid());

            values["es-ES-name"] = organizationType.Name.ToString(Thread.CurrentThread.CurrentCulture.Name);
            values["en-GB-name"] = string.Empty;
            values["code"] = organizationType.Code;

            return organizationType;
        }
    }
}
