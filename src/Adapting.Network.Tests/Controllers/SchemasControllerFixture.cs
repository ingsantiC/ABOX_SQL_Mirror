namespace Adapting.Network.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Network.Web.Controllers.CustomFields;
    using Models.Contents;
    using NUnit.Framework;

    [TestFixture]
    public class SchemasControllerFixture : NetworkBaseControllerFixture
    {
        private SchemasController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<SchemasController>());

            controller = Container.Resolve<SchemasController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }


        [Test]
        public void CreateSchemaActionTest()
        {
            var schema = GetSchema(Form);

            var model = new SchemaFormViewModel
            {
                Item = schema
            };


            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void NewSchemaActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SchemaFormViewModel)));
            }
        }

        [Test]
        public void EditSchemaActionTest()
        {
            var model = new SchemaFormViewModel
                            {
                                Id = 1
                            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SchemaFormViewModel)));
            }
        }

        [Test]
        public void UpdateSchemaActionTest()
        {
            var schema = GetSchema(Form);

            var model = new SchemaFormViewModel
            {
                Id = 1,
                Item = schema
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
        public void DeleteSchemaTest()
        {
            var model = new SchemaFormViewModel
            {
                Id = 1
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
        public void ShowSchemaActionTest()
        {
            var model = new SchemaFormViewModel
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
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SchemaFormViewModel)));
            }
        }

        [Test]
        public void ListSchemaActionTest()
        {

            IList<Schema> expected = CustomFieldService.FindSchemasByEntityName("user");

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var binder = new MvcContrib.TestHelper.TestControllerBuilder();

                binder.InitializeController(controller);

                controller.Request.QueryString.Add("entity", "user");

                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(SchemaListViewModel)));
                Assert.That(((SchemaListViewModel)result.ViewData.Model).Items.ToList(), Is.EqualTo(expected));
            }
        }

        private Schema GetSchema(NameValueCollection values)
        {
            var schema = CustomFieldService.GetSchema(1);

            values["code"] = schema.Code;
            values["name"] = schema.Name.SingleString;
            values["hidden"] = schema.Hidden ? "true" : "false";
            values["entity"] = "user";
            values["entityType"] = "ad05bd15-e730-42b0-be69-b82776facf51";

            return schema;
        }
    }
}
