namespace Adapting.Core.Tests.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Lucene;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.TestHelpers;
    using Core.Web.Contents;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Models.Search;
    using Core.Web.Search;
    using NUnit.Framework;
    using NHibernate.Search.Attributes;
    using Rhino.Mocks;

    [TestFixture]
    public class SearchHelperFixture : ComplexTestBase
    {
        private ICustomFieldService customFieldService;
        private IUserService userService;
        private ICriteriaProvider criteriaProvider;
        private MockRepository mocks;

        [SetUp]
        public void Setup()
        {
            this.SetupBase();
            mocks = new MockRepository();

            userService = mocks.DynamicMock<IUserService>();
            customFieldService = mocks.DynamicMock<ICustomFieldService>();
            criteriaProvider = mocks.DynamicMock<ICriteriaProvider>();

            Container.Kernel.Register(Component.For(typeof (ICustomFieldService)).Named("CustomFieldService").Instance(customFieldService));
            Container.Kernel.Register(Component.For(typeof(IUserService)).Named("UserService").Instance(userService));

            CriteriaModelFactory.SetCriteriaProvider(criteriaProvider);

        }

        [Test]
        public void GetCriteriasWithMetadataFixture()
        {
            var entity = new EntityWithMetadata();


            using (mocks.Record())
            {
                Expect.Call(this.criteriaProvider.GetCriteria(typeof(MetadataCriteriaModel), "Metadata")).Return(new MetadataCriteriaModel());
                Expect.Call(this.criteriaProvider.GetCriteria(typeof(SpecificMetadataCriteriaModel), "SpecificMetadata")).Return(new SpecificMetadataCriteriaModel());
 
            }

            using (mocks.Playback())
            {
                var result = SearchHelper.GetCriterionsByEntity(entity.GetType());

                Assert.Greater(result.Where(x => x.GetType() == typeof(MetadataCriteriaModel)).Count(), 0);
                Assert.Greater(result.Where(x => x.GetType() == typeof(SpecificMetadataCriteriaModel)).Count(), 0);

            }   
         }

        [Test]
        public void GetCriteriasWithoutMetadataFixture()
        {
            var entity = new EntityWithoutMetadata();

            using (mocks.Record())
            {
                Expect.Call(this.criteriaProvider.GetCriteria(typeof (string), "Code")).Return(new StringCriteriaModel());
                Expect.Call(this.criteriaProvider.GetCriteria(typeof (DateTime), "Date")).Return(new DateTimeCriteriaModel());
                Expect.Call(this.criteriaProvider.GetCriteria(typeof (CultureString), "CultureString")).Return(new CultureStringCriteriaModel());
                Expect.Call(this.criteriaProvider.GetCriteria(typeof (Organization), "Organizations")).Return(new OrganizationsCriteriaModel());
            }
                

            using (mocks.Playback())
            {
                var result = SearchHelper.GetCriterionsByEntity(entity.GetType());

                Assert.Greater(result.Where(x => x.GetType() == typeof(StringCriteriaModel)).Count(), 0);
                Assert.Greater(result.Where(x => x.GetType() == typeof(DateTimeCriteriaModel)).Count(), 0);
                Assert.Greater(result.Where(x => x.GetType() == typeof(CultureStringCriteriaModel)).Count(), 0);
                Assert.Greater(result.Where(x => x.GetType() == typeof(OrganizationsCriteriaModel)).Count(), 0);
            }


        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void GetCriterasWithNullArgumentsFixture()
        {
            var result = SearchHelper.GetCriterionsByEntity(null);

        }

        [Test]
        public void GetCriteriaWithoutSearchFieldsEntityFixture()
        {
            var entity = new EntityWithoutSearhFields();
            var result = SearchHelper.GetCriterionsByEntity(entity.GetType());

            Assert.AreEqual(result.Count, 0);
        }

        [Test]
        public void GetCriterionsByEntity_EntityWithFileProp_ReturnsTwo()
        {
            var entity = new EntityWithFile();
            var fileCriteriaExpected = new FileCriteriaModel("MainFile");
            var fileNameCriteriaExpected = new StringCriteriaModel("FileName");
            using (mocks.Record())
            {
                Expect.Call(criteriaProvider.GetCriteria(typeof (File), "MainFile")).Return(fileCriteriaExpected);

                Expect.Call(criteriaProvider.GetCriteria(typeof (string), "FileName")).Return(fileNameCriteriaExpected);

            }

            using (mocks.Playback())
            {
                var result = SearchHelper.GetCriterionsByEntity(entity.GetType());
   
                Assert.AreEqual(2,result.Count);

                Assert.Contains(fileCriteriaExpected,result.ToList());
                Assert.Contains(fileNameCriteriaExpected,result.ToList());
            }
        }

        [Test]
        public void FormatQueryFixture()
        {
            const string query = "\"Factura ventas\" Albaran";

            const string expectedQuery = "(\"Factura ventas\") (*Albaran*)";

            var formatQuery = SearchUtils.FormatQuery(query);

            Assert.AreEqual(expectedQuery,formatQuery);

            const string query2 = "Palabra \"Factura ventas\" Albaran";

            const string expectedQuery2 = "(*Palabra*) (\"Factura ventas\") (*Albaran*)";

            var formatQuery2 = SearchUtils.FormatQuery(query2);

            Assert.AreEqual(expectedQuery2, formatQuery2);
        }

    }

    internal class EntityWithoutSearhFields
    {
        public string Name { get; set; }
    }

    internal class EntityWithoutMetadata
    {
        [Field(Index.UnTokenized, Store = Store.No)]
        [FieldBridge(typeof(EntityListBridge))]
        public IList<Organization> Organizations { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        public string Code { get; set; }

        [Field(Index.UnTokenized, Store = Store.No)]
        public DateTime Date { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public CultureString CultureString { get; set; }

    }

    internal class EntityWithMetadata : EntityWithoutMetadata, IHasMetadata
    {
        public IList<Schema> Schemas
        {
            get { throw new System.NotImplementedException(); }
        }   

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(MetadataBridge))]
        public IDictionary<IProperty, IPropertyValue> Metadata
        {
            get { throw new System.NotImplementedException(); }
        }

        public EntityTypeBase EntityType { get; set; }
    }

    internal class EntityWithFile
    {
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(FileBridge))]
        public virtual File MainFile { get; set; }
    }
}
