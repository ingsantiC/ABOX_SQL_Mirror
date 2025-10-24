namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Metadata;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Interfaces;
    using Network.Web.Controllers.CustomFields;
    using Network.Web.Models.Contents;
    using NUnit.Framework;

    [TestFixture]
    public class FieldsControllerFixture : NetworkBaseControllerFixture
    {
        private FieldsController controller;

        private CompositionContainer container;
        private CompositionBatch batch;
        private FieldProvider fieldProvider;

        [ImportMany]
        internal IEnumerable<Lazy<Field, IFieldImplMetadata>> Fields { get; set; }

        [SetUp]
        public void SetupFixture()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(DateField).Assembly));

            container = new CompositionContainer(catalog);

            batch = new CompositionBatch();

            batch.AddPart(this);

            batch.AddPart(container);

            fieldProvider = new FieldProvider();

            container.Compose(batch);

            fieldProvider.Fields = Fields;
            
            Container.Register(Component.For(typeof(FieldProvider)).Named("FieldProvider").Instance(fieldProvider));

            Container.Register(Component.For<FieldsController>());

            controller = Container.Resolve<FieldsController>();

            Builder.InitializeController(controller);

            var valueProvider = new TestValueProvider();

            valueProvider.Add("schemaId", new ValueProviderResult("1", "1", CultureInfo.InvariantCulture));

            controller.ValueProvider = valueProvider;

        }

        [Test]
        public void CreateFieldActionTest()
        {
            var field1 = (StringField)this.GetField(this.Form);

            using (Mocks.Record())
            {
            }

            this.Form["code"] = field1.Code + "_dup"; // Para que no coicida;
            this.Form["es-ES-name"] = field1.Name.ToString("es-ES");
            this.Form["en-GB-name"] = field1.Name.ToString("en-GB");
            this.Form["es-ES-description"] = field1.Description.ToString("es-ES");
            this.Form["en-GB-description"] = field1.Description.ToString("en-GB");
            this.Form["fieldType"] = field1.Type;
            this.Form["schemaId"] = "1";
            this.Form["compulsory"] = "true";
            this.Form["searchable"] = "true";
            this.Form["position"] = "1";
            this.Form["schemas"] = "1,";
            this.Form["hViewRoles"] = "1ACB8EDA-49CE-4A9F-A4CF-88E1762F8C48,";
            this.Form["hEditRoles"] = "1ACB8EDA-49CE-4A9F-A4CF-88E1762F8C48,";
            this.Form[field1.Type + "DefaultValue"] = field1.DefaultValue;
            this.Form[field1.Type + "MaxValue"] = field1.MaxLength.ToString();
            this.Form[field1.Type + "MinValue"] = field1.MinLength.ToString();

            using (Mocks.Playback())
            {
                var result = controller.Create(this.Form);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.Resource("Messages, NewOK"), controller.TempData["success"], "Mensaje esperado");
            }
        }

        [Test]
        public void NewFieldActionTest()
        {


            // se utiliza TestUserService
            //var role1 = new Role(){ Name = "All", Code = "ALL"};
            //role1.GetType().GetProperty("Id").SetValue(role1, 1, null);
            using (Mocks.Record())
            {
                //Expect.Call(roleRepository.Get(role1)).IgnoreArguments().Return(role1);     
            }

            using (Mocks.Playback())
            {
                fieldProvider.Fields = this.Fields;

                controller.Request.QueryString.Add("schemaId", "1");
                controller.Request.QueryString.Add("fieldType","string");

                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FieldViewModel)));
            }
        }

        [Test]
        public void EditFieldActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(1) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FieldViewModel)));
            }
        }

        [Test]
        public void UpdateFieldActionTest()
        {
            var field = this.GetField(this.Form);

            this.Form["es-ES-name"] = "nuevo nombre";
            this.Form["en-GB-name"] = "new name";
            this.Form["es-ES-description"] = "nueva descripcion";
            this.Form["en-GB-description"] = "new description";

            using (Mocks.Record())
            {
                //Expect.Call(FieldProvider.GetField("String")).IgnoreArguments().Return(new StringField() {Code = "String"});
            }

            using (Mocks.Playback())
            {
                var result = controller.Update(1, this.Form) as ViewResult;

                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteFieldTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(1) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowFieldActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(1) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FieldViewModel)));
            }
        }

        [Test]
        public void ListFieldActionTest()
        {
            IList<Field> expected = CustomFieldService.FindFieldsBySection(1);

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var binder = new MvcContrib.TestHelper.TestControllerBuilder();

                var controller = Container.Resolve<FieldsController>();

                binder.InitializeController(controller);

                controller.Request.QueryString.Add("schemaId", "1");

                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FieldViewModel)));
                Assert.That(((FieldViewModel)result.ViewData.Model).Items.ToList(), Is.EqualTo(expected));
            }
        }

        private Field GetField(NameValueCollection values)
        {
            var field = (StringField)CustomFieldService.GetField(1);

            values["name"] = field.Name.ToString();
            values["description"] = field.Description.ToString();
            values["fieldType"] = field.Type;
            values["schemaId"] = "1";
            values["compulsory"] = "true";
            values["searchable"] = "true";
            values["schemas"] = "1,";
            values["hViewRoles"] = "1ACB8EDA-49CE-4A9F-A4CF-88E1762F8C48,";
            values["hEditRoles"] = "1ACB8EDA-49CE-4A9F-A4CF-88E1762F8C48,";
            values[field.Type + "DefaultValue"] = field.DefaultValue;
            values[field.Type + "MaxValue"] = field.MaxLength.ToString();
            values[field.Type + "MinValue"] = field.MaxLength.ToString();

            return field;
        }
    }
}
