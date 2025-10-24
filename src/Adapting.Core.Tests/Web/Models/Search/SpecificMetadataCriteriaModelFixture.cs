namespace Adapting.Core.Tests.Web.Models.Search
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Lucene;
    using Core.Membership;
    using Core.Metadata;
    using Core.Search;
    using Core.TestHelpers;
    using Core.TestHelpers.Web;
    using Core.Web.Metadata;
    using Core.Web.Models.Search;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;
    using Lucene.Net.Search;

    [TestFixture]
    public class SpecificMetadataCriteriaModelFixture : ComplexTestBase
    {
        private ICustomFieldService customFieldService;
        private MockRepository mocks;
        private SpecificMetadataCriteriaModel model;
        private Controller controller;
        private ModelBindingContext context;
        private TestValueProvider valueProvider;
        private UserType userType1, userType2, userType3;
        private Field field1, field2, field3;
        private Schema schema1, schema2;

        [SetUp]
        public void Setup()
        {
            this.mocks = new MockRepository();
            this.customFieldService = mocks.DynamicMock<ICustomFieldService>();
            this.Container.Kernel.Register(Component.For<ICustomFieldService>().Instance(this.customFieldService));

            this.model = new SpecificMetadataCriteriaModel("SpecificMetadata");

            this.controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
            this.valueProvider = new TestValueProvider();

            this.context = new ModelBindingContext
            {
                ModelName = "search",
                ModelState = controller.ModelState,
                ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(SpecificMetadataCriteriaModel)),
                ValueProvider = valueProvider
            };

            this.CreateTestData();
        }

        [Test]
        public void BindModel_OneCriteria_ReturnsOne()
        {
            this.valueProvider.Add("schema", new ValueProviderResult("schema", "schema", CultureInfo.InvariantCulture));
            this.valueProvider.Add("metadataCount",new ValueProviderResult("1","1",CultureInfo.InvariantCulture));
            this.valueProvider.Add(string.Format("drw_0_{0}", model.Name),new ValueProviderResult(this.schema1.Id,this.schema1.Id.ToString(),CultureInfo.InvariantCulture));
            this.valueProvider.Add(string.Format("dvValue_0_{0}", model.Name),new ValueProviderResult(this.field1.Id,this.field1.Id.ToString(),CultureInfo.InvariantCulture));
            this.valueProvider.Add(string.Format("operator_0_{0}", model.Name), new ValueProviderResult(OperatorSearchType.Equal, OperatorSearchType.Equal.ToString(),CultureInfo.InvariantCulture));
            this.valueProvider.Add(string.Format("value_0_{0}",model.Name),new ValueProviderResult("test","test",CultureInfo.InvariantCulture));

            using (mocks.Record())
            {
                Expect.Call(this.customFieldService.GetSchema(this.schema1.Id)).Return(this.schema1);
                Expect.Call(this.customFieldService.GetField(this.field1.Id)).Return(this.field1);
            }

            using (mocks.Playback())
            {
                model.BindModel(controller.ControllerContext, context);

                Assert.AreEqual(model.MetadataCount,1);
                Assert.AreEqual(model.MetadataCriterias[0].SelectedSchema,this.schema1);
                Assert.AreEqual(model.MetadataCriterias[0].SelectedField, this.field1);
                Assert.AreEqual(model.MetadataCriterias[0].SelectedOperator, OperatorSearchType.Equal);
            }
        }

        [Test]
        public void BindModel_AddCriteria_ReturnsTwo()
        {
            this.valueProvider.Add("schema", new ValueProviderResult("schema", "schema", CultureInfo.InvariantCulture));
            this.valueProvider.Add("metadataCount", new ValueProviderResult("2", "2", CultureInfo.InvariantCulture));

            this.valueProvider.Add(string.Format("drw_0_{0}", model.Name), new ValueProviderResult(this.schema1.Id, this.schema1.Id.ToString(), CultureInfo.InvariantCulture));
            this.valueProvider.Add(string.Format("dvValue_0_{0}", model.Name), new ValueProviderResult(this.field1.Id, this.field1.Id.ToString(), CultureInfo.InvariantCulture));
            this.valueProvider.Add(string.Format("operator_0_{0}", model.Name), new ValueProviderResult(OperatorSearchType.Equal, OperatorSearchType.Equal.ToString(), CultureInfo.InvariantCulture));

            using (mocks.Record())
            {
                Expect.Call(this.customFieldService.GetSchema(this.schema1.Id)).Return(this.schema1);
                Expect.Call(this.customFieldService.GetField(this.field1.Id)).Return(this.field1);
            }

            using (mocks.Playback())
            {
                model.BindModel(controller.ControllerContext,context);
                
                Assert.AreEqual(model.MetadataCount,2);
                Assert.IsNull(model.MetadataCriterias[1].SelectedSchema);
            }
        }
        
        [Ignore("OJO, lo ignoro mientras termino de actualizar Nhibernate y Lucene")]
        [Test]
        public void GetQuery_WithTwoCriterias_ReturnsQuery()
        {
            const string expectedQuery = "1.1:*test* 1.2:[19840204000000 TO 19840204000000]";

            model.MetadataCriterias = new List<MetadataCriteriaPair>();
            model.MetadataCount = 2;

            var stringCriteria = new MetadataCriteriaPair
                                     {
                                         Order = 0,
                                         SelectedField = field1,
                                         SelectedSchema = schema1,
                                         SelectedOperator = OperatorSearchType.Contains,
                                         Value = "test"
                                     };

            var dateCriteria = new MetadataCriteriaPair
                                   {
                                       Order = 1,
                                       SelectedField = field2,
                                       SelectedSchema = schema2,
                                       SelectedOperator = OperatorSearchType.Between,
                                       Value = new DateTime(1984,2,4,0,0,0).ToShortDateString(),
                                       ValueTo = new DateTime(1984, 2, 4, 23, 59, 59).ToShortDateString()
                                   };
            model.MetadataCriterias.Add(stringCriteria);
            model.MetadataCriterias.Add(dateCriteria);

            using (mocks.Record())
            {
                
            }

            using (mocks.Playback())
            {
                var result = model.Query;

                Assert.IsAssignableFrom(typeof(BooleanQuery),result);
                Assert.AreEqual(((BooleanQuery)result).Clauses().Count,2);

               
                Assert.AreEqual(expectedQuery,result.ToString());
            }
        }    

        private void CreateTestData()
        {
            this.userType1 = new UserType{Name = new CultureString("es","type 1"),Code = "1"};
            this.userType2 = new UserType {Name = new CultureString("es", "type 2"), Code = "2"};
            this.userType3 = new UserType{Name = new CultureString("es","type 3"),Code = "3"};

            this.userType1.GetType().GetProperty("Id").SetValue(this.userType1, new Guid("E7D05CF1-57E0-492F-AAC6-10468BFC4668"), null);
            this.userType2.GetType().GetProperty("Id").SetValue(this.userType2, new Guid("A270E5A6-EA75-4BC5-AF0D-2B9DB0608E8D"), null);
            this.userType3.GetType().GetProperty("Id").SetValue(this.userType3, new Guid("92193E4D-0226-425E-8AE1-F1C046C4F9AE"), null);

            this.schema1 = new Schema{Code = "1",Name = new CultureString("es","schema1")};
            this.schema2 = new Schema{Code = "2", Name = new CultureString("es","schema2")};

            this.schema1.GetType().GetProperty("Id").SetValue(this.schema1, 1, null);
            this.schema2.GetType().GetProperty("Id").SetValue(this.schema2, 2, null);

            this.field1 = new StringField {Code = "1", Name = new CultureString("es", "field1")};
            this.field2 = new DateField {Code = "2", Name = new CultureString("es", "field2")};
            this.field3 = new MasterListField {Code = "3", Name = new CultureString("es", "field3")};

            this.field1.GetType().GetProperty("Id").SetValue(this.field1, 1, null);
            this.field2.GetType().GetProperty("Id").SetValue(this.field2, 2, null);
            this.field3.GetType().GetProperty("Id").SetValue(this.field3, 3, null);

            this.schema1.AddField(this.field1);
            this.schema1.AddField(this.field2);

            this.schema2.AddField(this.field3);

            this.userType1.AddSchema(schema1);
            this.userType1.AddSchema(schema2);

            this.userType2.AddSchema(schema1);
            this.userType3.AddSchema(schema2);
        }
    }
}
