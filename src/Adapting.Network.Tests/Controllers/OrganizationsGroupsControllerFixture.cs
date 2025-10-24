namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Specialized;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Models.Membership;
    using Network.Controllers;
    using Castle.MicroKernel.Registration;
    using NUnit.Framework;

    [TestFixture]
    public class OrganizationGroupsControllerFixture : NetworkBaseControllerFixture
    {
        private OrganizationGroupsController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<OrganizationGroupsController>());

            controller = Container.Resolve<OrganizationGroupsController>();

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewWebPageTypeActionTest()
        {
            using (Mocks.Record())
            {
               
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationGroupFormViewModel)));
            }
        }

        [Test]
        public void EditWebPageTypeActionTest()
        {
            var model = new OrganizationGroupFormViewModel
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
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationGroupFormViewModel)));
                Assert.That((result.ViewData.Model as OrganizationGroupFormViewModel).Item.Name, Is.EqualTo("organization group1"));
            }
        }

        [Test]
        public void SaveWebPageActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new OrganizationGroupFormViewModel
            {
                Id = guid,
                Item = organizationGroup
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
        public void DeleteWebPageTypeTest()
        {
            var guid = Guid.NewGuid();
            var model = new OrganizationGroupFormViewModel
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
        public void ShowWebPageTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new OrganizationGroupFormViewModel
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
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationGroupFormViewModel)));
                Assert.That((result.ViewData.Model as OrganizationGroupFormViewModel).Item.Name, Is.EqualTo("organization group1"));
            }
        }

        [Test]
        public void ListWebPageTypesActionTest()
        {
            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationGroupListViewModel)));
                Assert.That((result.ViewData.Model as OrganizationGroupListViewModel).Items.ToList(), Is.EqualTo(UserService.FindAllOrganizationGroups()));
            }
        }

        private OrganizationGroup GetOrganizationGroup(NameValueCollection values)
        {
            OrganizationGroup organizationGroup = UserService.GetOrganizationGroup("group1");

            values["code"] = organizationGroup.Code;
            values["name"] = organizationGroup.Name;
            values["listOrganizations"] = "E2829000-395F-455C-B883-6FFC850739A2,";

            return organizationGroup;
        }
    }
}
