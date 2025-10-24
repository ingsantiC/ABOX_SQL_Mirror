namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Util;
    using Models.Membership;
    using Network.Controllers;    
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class OrganizationsControllerFixture : NetworkBaseControllerFixture
    {
        private OrganizationsController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<OrganizationsController>());

            SetupResult
                .For(ConfigurationServiceMock.GetConfigurationEntry(String.Empty, String.Empty)).IgnoreArguments()
                .Return(new ConfigurationEntry { Value = "1" });

            Mocks.Replay(ConfigurationServiceMock);

            controller = Container.Resolve<OrganizationsController>();

            Builder.InitializeController(controller);
            
            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CreateOrganizationActionTest()
        {
            var organization = this.GetOrganization(this.Form);

            var model = new OrganizationFormViewModel
                            {
                                Item = organization
                            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData[MessageType.Success], controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void NewOrganizationActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationFormViewModel)));
            }
        }

        [Test]
        public void EditOrganizationActionTest()
        {
            var model = new OrganizationFormViewModel
            {
                Id = new Guid("9FCE6F4A-1BA0-4088-AD70-88F5C44E2B9E")
            };


            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationFormViewModel)));
            }
        }

        [Test]
        public void UpdateOrganizationActionTest()
        {
            var organization = this.GetOrganization(this.Form);

            var model = new OrganizationFormViewModel
            {
                Id = new Guid("9FCE6F4A-1BA0-4088-AD70-88F5C44E2B9E"),
                Item = organization,
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData[MessageType.Success], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteOrganizationTest()
        {
            var model = new OrganizationFormViewModel
                            {
                                Id = new Guid("9FCE6F4A-1BA0-4088-AD70-88F5C44E2B9E")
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
        public void ShowOrganizationActionTest()
        {
            var model = new OrganizationFormViewModel
                            {
                                Id = new Guid("9FCE6F4A-1BA0-4088-AD70-88F5C44E2B9E")
                            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationFormViewModel)));
            }
        }

        [Test]
        public void ListOrganizationActionTest()
        {
            IList<Organization> expected = UserService.FindAllOrganizations().ToList();

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(OrganizationListViewModel)));
                Assert.That(((OrganizationListViewModel)result.ViewData.Model).Items.ToList(), Is.EqualTo(expected));
            }
        }

        private Organization GetOrganization(NameValueCollection values)
        {
            var organization = UserService.GetOrganization("org1");

            values["name"] = organization.Name;
            values["organizationType"] = organization.OrganizationType.Id.ToString();
            values["code"] = organization.Code;

            return organization;
        }
    }
}
