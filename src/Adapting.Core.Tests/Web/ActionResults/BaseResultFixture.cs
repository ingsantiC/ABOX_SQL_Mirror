namespace Adapting.Core.Tests.Web.ActionResults
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Reflection;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Providers;
    using Core.Membership;
    using Core.Metadata;
    using Core.TestHelpers;
    using Core.TestHelpers.Web;
    using Core.Web.Metadata;
    using Core.Web.Serializers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class BaseResultFixture : ComplexTestBase
    {
        protected User user1, user2, user3;
        protected IList<User> users;
        protected Controller controller;

        protected SerializerProvider SerializerProvider { get; set;}

        protected MockRepository Mocks { get; private set; }

        private CompositionContainer container;
        private CompositionBatch batch;
        [ImportMany]
        public IEnumerable<Lazy<IExportSerializer, ISerializerMetadata>> Serializers { get; set; }

        [SetUp]
        public void Setup()
        {
             Mocks = new MockRepository();

            SerializerProvider = Mocks.DynamicMock<SerializerProvider>();
            
            Container.Kernel.Register(Component.For<SerializerProvider>().Instance(SerializerProvider));

            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(GenericSerializer).Assembly));

            container = new CompositionContainer(catalog);

            batch = new CompositionBatch();

            batch.AddPart(this);

            batch.AddPart(container);

            container.Compose(batch);

            SerializerProvider.Serializers = this.Serializers;
            
            this.controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();

            this.controller.GetType().GetProperty("Form", BindingFlags.Instance | BindingFlags.Public).SetValue(this.controller, new FormCollection(), null);

            this.user1 = new User
                        {
                            DateCreated = DateTime.Parse("01/01/2010"),
                            UserName = "Carlos",
                            Email = "c.millan@adapting.com",
                            Roles = new List<Role> { new Role { Name = "role1" }, new Role { Name = "role2" } },
                            Organizations = new List<Organization> { new Organization { Name = "organization1" } }

                        };

            this.user2 = new User
                        {
                            DateCreated = DateTime.Parse("01/01/2010"),
                            UserName = "Oscar",
                            Email = "o.millan@adapting.com",
                            Roles = new List<Role> { new Role { Name = "role3" }, new Role { Name = "role4" } },
                            Organizations = new List<Organization> { new Organization { Name = "organization2" } }
                        };

            this.user3 = new User
                        {
                            DateCreated = DateTime.Parse("01/01/2010"),
                            UserName = "Alex",
                            Email = "a.millan@adapting.com",
                            Roles = new List<Role> { new Role { Name = "role3" }, new Role { Name = "role4" } },
                            Organizations = new List<Organization> { new Organization { Name = "organization2" } }
                        };

            this.users = new List<User>();

            var field1 = new DateField { Code = "añoNacimiento", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Año nacimiento</value></string>") };
            var fieldValue1 = new FieldValue { Field = field1, Value = "10/01/1983" };

            var field2 = new StringField { Code = "profesión", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Profesión</value></string>") };
            var fieldValue2 = new FieldValue { Field = field2, Value = "Albañil" };

            var fieldValue3 = new FieldValue { Field = field1, Value = "12/08/1990" };


            var field4 = new StringField { Code = "hobbies", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Hobbies</value></string>") };
            var fieldValue4 = new FieldValue { Field = field4, Value = "Deportes" };


            var fieldValue5 = new FieldValue { Field = field2, Value = "Pintor" };

            this.user1.Metadata.Add(field1, fieldValue1);
            this.user1.Metadata.Add(field2, fieldValue2);

            this.user2.Metadata.Add(field1, fieldValue3);

            this.user3.Metadata.Add(field4, fieldValue4);
            this.user3.Metadata.Add(field2, fieldValue5);
            
            this.users.Add(this.user1);
            this.users.Add(this.user2);
            this.users.Add(this.user3);
        }
    }
}