namespace Adapting.Network.Tests.Services.CodeGenerators.FieldGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Metadata;
    using Common.Data;
    using Network.Services;
    using Network.Services.CodeGenerators.FieldCodeGenerators;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Network.Services.CodeGenerators.Context;

    [TestFixture]
    public class FieldBasicCodeGeneratorFixture
    {
        private MockRepository mock;
        private IRepository<Field> fieldRepository;
        private ICustomFieldService customFieldService;
        private FieldBasicCodeGenerator generator;

        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();

            fieldRepository = mock.DynamicMock<IRepository<Field>>();

            customFieldService = new CustomFieldService(fieldRepository, null, null, null, null, null, null, null);

            generator = new FieldBasicCodeGenerator();
        }

        [Test]
        public void GetCodeForTheFirstField()
        {
            var schema1 = new Schema {Code = "04"};

            using (mock.Record())
            {
                Expect.Call(fieldRepository.FindAll()).IgnoreArguments().Return((new List<Field>()).AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new FieldCodeGenerationContext(customFieldService, schema1);

                var code = generator.Generate(context);

                Assert.AreEqual("04.01", code);
            }
        }

        [Test]
        public void GetFieldCodeForASchemaWithOtherFields()
        {
            var schema1 = new Schema { Code = "04" };            

            var field1 = new StringField { Code = "04.81", DateCreated = DateTime.Now };
            var field2 = new StringField { Code = "04.56", DateCreated = DateTime.Now.AddDays(-1) };
            var field3 = new StringField { Code = "04.12", DateCreated = DateTime.Now.AddDays(-2) };

            schema1.AddField(field1);
            schema1.AddField(field2);
            schema1.AddField(field3);
            

            using (mock.Record())
            {
                Expect.Call(fieldRepository.FindAll()).IgnoreArguments().Return((schema1.Fields).AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new FieldCodeGenerationContext(customFieldService, schema1);

                var code = generator.Generate(context);

                Assert.AreEqual("04.82", code);
            }
        }

        [Test]
        public void GetFieldCodeForASchemaWithOtherFields_Case2()
        {
            var schema1 = new Schema { Code = "RHG" };

            var field1 = new StringField { Code = "67", DateCreated = DateTime.Now };
            var field2 = new StringField { Code = "56", DateCreated = DateTime.Now.AddDays(-1) };
            var field3 = new StringField { Code = "12", DateCreated = DateTime.Now.AddDays(-2) };

            schema1.AddField(field1);
            schema1.AddField(field2);
            schema1.AddField(field3);


            using (mock.Record())
            {
                Expect.Call(fieldRepository.FindAll()).IgnoreArguments().Return((schema1.Fields).AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new FieldCodeGenerationContext(customFieldService, schema1);

                var code = generator.Generate(context);

                Assert.AreEqual("RHG.68", code);
            }
        }

        [Test]
        public void GetFieldCodeForASchemaWithOtherFields_Case3()
        {
            var schema1 = new Schema { Code = "RHG" };

            var field1 = new StringField { Code = "H1", DateCreated = DateTime.Now };
            var field2 = new StringField { Code = "H2", DateCreated = DateTime.Now.AddDays(-1) };
            var field3 = new StringField { Code = "LM", DateCreated = DateTime.Now.AddDays(-2) };

            schema1.AddField(field1);
            schema1.AddField(field2);
            schema1.AddField(field3);


            using (mock.Record())
            {
                Expect.Call(fieldRepository.FindAll()).IgnoreArguments().Return((schema1.Fields).AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new FieldCodeGenerationContext(customFieldService, schema1);

                var code = generator.Generate(context);

                Assert.IsTrue(code.StartsWith("RHG."));
            }
        }

        [Test]
        public void GetCodeForTheFirstFieldWithoutSchema()
        {            
            using (mock.Record())
            {
                Expect.Call(fieldRepository.FindAll()).IgnoreArguments().Return((new List<Field>()).AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new FieldCodeGenerationContext(customFieldService, null);

                var code = generator.Generate(context);

                Assert.AreEqual("01", code);
            }
        }



        [Test]
        public void GetCodeFieldWithoutSchema()
        {
            var field1 = new StringField {Code = "81", DateCreated = DateTime.Now};
            var field2 = new StringField {Code = "56", DateCreated = DateTime.Now.AddDays(-1)};
            var field3 = new StringField {Code = "12", DateCreated = DateTime.Now.AddDays(-2)};

            var fields = new List<Field> {field1, field2, field3};

            using (mock.Record())
            {
                Expect.Call(fieldRepository.FindAll()).IgnoreArguments().Return(fields.AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new FieldCodeGenerationContext(customFieldService, null);

                var code = generator.Generate(context);

                Assert.AreEqual("82", code);
            }
        }

        [Test]
        public void GetCodeFieldWitoutSchemaAndWithNonNumericFieldCodes()
        {
            var field1 = new StringField { Code = "CR", DateCreated = DateTime.Now };
            var field2 = new StringField { Code = "56", DateCreated = DateTime.Now.AddDays(-1) };
            var field3 = new StringField { Code = "12", DateCreated = DateTime.Now.AddDays(-2) };

            var fields = new List<Field> { field1, field2, field3 };

            using (mock.Record())
            {
                Expect.Call(fieldRepository.FindAll()).IgnoreArguments().Return(fields.AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new FieldCodeGenerationContext(customFieldService, null);

                var code = generator.Generate(context);

                Assert.IsNotNull(code);

                int codeInt;
                Assert.IsTrue(int.TryParse(code, out codeInt));
            }
        }
    }
}
