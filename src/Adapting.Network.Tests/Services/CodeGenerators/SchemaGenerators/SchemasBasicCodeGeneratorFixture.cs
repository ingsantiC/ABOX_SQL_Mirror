namespace Adapting.Network.Tests.Services.CodeGenerators.SchemaGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Metadata;
    using Common.Data;
    using Network.Services;
    using Network.Services.CodeGenerators.SchemaCodeGenerators;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Network.Services.CodeGenerators.Context;

    [TestFixture]
    public class SchemasBasicCodeGeneratorFixture
    {
        private MockRepository mock;
        private IRepository<Schema> schemaRepository;
        private ICustomFieldService customFieldService;
        private SchemaBasicCodeGenerator generator;


        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();

            schemaRepository = mock.DynamicMock<IRepository<Schema>>();

            customFieldService = new CustomFieldService(null, null, schemaRepository, null, null, null, null, null);

            generator = new SchemaBasicCodeGenerator();
        }

        [Test]
        public void GetCodeForTheFirstSchema()
        {
            using (mock.Record())
            {
                Expect.Call(schemaRepository.FindAll()).IgnoreArguments().Return((new List<Schema>()).AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new SchemaCodeGenerationContext(customFieldService);

                var code = generator.Generate(context);

                Assert.AreEqual("01", code);
            }
        }

        [Test]
        public void GetCodeWhenOlderSchemaCodeIsNumeric()
        {
            var schema1 = new Schema() {Code = "01", DateCreated = DateTime.Now.AddDays(-3)};
            var schema2 = new Schema() {Code = "35", DateCreated = DateTime.Now.AddDays(-2)};
            var schema3 = new Schema() {Code = "34", DateCreated = DateTime.Now};

            IList<Schema> schemas = new List<Schema>() { schema1, schema2, schema3 };

            using (mock.Record())
            {
                Expect.Call(schemaRepository.FindAll()).IgnoreArguments().Return(schemas.AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new SchemaCodeGenerationContext(customFieldService);

                var code = generator.Generate(context);
                Assert.AreEqual("36", code);
            }
        }

        [Test]
        public void GetCodeWhenOlderSchemaCodeIsNotNumeric()
        {
            var schema1 = new Schema() { Code = "01", DateCreated = DateTime.Now.AddDays(-3) };
            var schema2 = new Schema() { Code = "35", DateCreated = DateTime.Now.AddDays(-2) };
            var schema3 = new Schema() { Code = "yz", DateCreated = DateTime.Now };

            IList<Schema> schemas = new List<Schema>() { schema1, schema2, schema3 };

            using (mock.Record())
            {
                Expect.Call(schemaRepository.FindAll()).IgnoreArguments().Return(schemas.AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new SchemaCodeGenerationContext(customFieldService);

                var code = generator.Generate(context);

                Assert.IsNotNullOrEmpty(code);

                int intCode;
                Assert.IsTrue(int.TryParse(code, out intCode));
            }
        }
    }
}
