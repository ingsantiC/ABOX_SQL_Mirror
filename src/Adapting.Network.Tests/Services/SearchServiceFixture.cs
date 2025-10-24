namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Data;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Search;
    using Adapting.Core.TestHelpers;
    using Adapting.Core.Web.Contents;
    using Adapting.Core.Web.Metadata;
    using Common.Culture;
    using Common.Lucene;
    using Microsoft.Practices.ServiceLocation;
    using Network.Services;
    using NHibernate.Burrow;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    [Category("NHibernate")]
    public class SearchServiceFixture : RepositoryFixtureBase
    {
        private IRepository<SavedSearch> savedSearchRepository;
        private IRepository<EntityTypeBase> entityTypeRepository;
        private IRepository<SavedSearchCategory> savedSearchCategories;
        private MockRepository mocks;

        protected override void Setup()
        {
            mocks = new MockRepository();
            savedSearchRepository = mocks.DynamicMock<IRepository<SavedSearch>>();
            entityTypeRepository = mocks.DynamicMock<IRepository<EntityTypeBase>>();

            AnalyzerFactory.ResetAnalyzer();
        }
        [Test]
        public void SearchInFields()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);

            var users = service.SearchInFields<User>(new[] { "UserName" }, "xtest");

            Assert.That(users.Count, Is.EqualTo(1));
        }

        [Test]
        public void SearchAllFields()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);


            using (mocks.Record())
            {
                Expect.Call(entityTypeRepository.FindAll()).Return(new List<EntityTypeBase>().AsQueryable());
            }

            using (mocks.Playback())
            {
                var users = service.Search<User>("xtest");

                Assert.That(users.Count, Is.EqualTo(1));

                var orgs = service.Search<Organization>("xorg1");

                Assert.That(orgs.Count, Is.EqualTo(1));
            }

            
        }

        [Test]
        public void SearchSingleIndex()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);

            var hits = service.SingleSearch<User>("xtest");

            Assert.That(hits.Length(), Is.EqualTo(1));
        }

        [Test]
        public void SearchAllIndex()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);

            var hits = service.MultiSearch(new[] { typeof(User), typeof(Organization) }, "xtest");

            Assert.That(hits.Length(), Is.EqualTo(2));
        }


        [Test]
        public void Prueba()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);

            var type = new User().GetType();

            var props = type.GetProperties();

            var fields= new List<string>();

            var field1 = new StringField
                             {
                                 Code = "field1",
                                 Name = new CultureString("es", "Field1"),
                                 Searchable = true,
                                 Description = new CultureString("es_ES","Description")
                             };

            var field2 = new StringField
            {
                Code = "field2",
                Name = new CultureString("es", "Field2"),
                Searchable = false,
                Description = new CultureString("es_ES", "Description")
            };

            var field3 = new DateField
            {
                Code = "field1",
                Name = new CultureString("es", "Field1"),
                Searchable = true,
                Description = new CultureString("es_ES", "Description")
            };

            var field4 = new StringField
            {
                Code = "field4",
                Name = new CultureString("es", "Field4"),
                Searchable = true,
                Description = new CultureString("es_ES", "Description")
            };

            var field5 = new StringField
            {
                Code = "field5",
                Name = new CultureString("es", "Field5"),
                Searchable = false,
                Description = new CultureString("es_ES", "Description")
            };

            var schema1 = new Schema
                              {
                                  Code = "schema1",
                                  Name = new CultureString("es", "Schema 1"),
                              };

            schema1.AddField(field1);
            schema1.AddField(field2);
            schema1.AddField(field3);

            var schema2 = new Schema
            {
                Code = "schema2",
                Name = new CultureString("es", "Schema 2")
            };

            schema2.AddField(field4);
            schema2.AddField(field5);

            var type1 = new UserType
                            {
                                Code = "userType1",
                                Name = new CultureString("es", "UserType1"),
                            };

            type1.AddSchema(schema1);

            var type2 = new OrganizationType
                            {
                                Code = "organizationType1",
                                Name = new CultureString("es", "organizationType1"),
                            };

            var type3 = new UserType
                            {
                                Code = "Usertype2",
                                Name = new CultureString("es", "UserType2")
                            };

            type3.AddSchema(schema2);

            var types = new List<EntityTypeBase> {type1, type2, type3};

            using (mocks.Record())
            {
                Expect.Call(entityTypeRepository.FindAll()).Return(types.AsQueryable());
            }

            using (mocks.Playback())
            {
                fields = service.GetIndexedMetadataFieldsFromEntity(props.Where(x => x.PropertyType == typeof(IDictionary<IProperty, IPropertyValue>)), type);

                Assert.AreEqual(fields.Count, 2);
                Assert.That(fields[0] == string.Format("{0}.{1}", schema1.Code, field1.Code));
                Assert.That(fields[1] == string.Format("{0}.{1}", schema2.Code, field4.Code));
            }

            
        }


        [Test]
        public void CanRebuildAllIndexesAndSearchAgain()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);

            var result = service.RebuildIndexes();

            Assert.That(result.Keys.Count, Is.GreaterThan(0));
            Assert.That(result[typeof(User)], Is.EqualTo(1));
            
            var users = service.SearchInFields<User>(new[] { "UserName" }, "xtest");

            Assert.That(users.Count, Is.EqualTo(1));
        }

        [Test]
        public void CanRebuildIndexesAndSearchAgain()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);

            var userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();

            var result = service.RebuildIndexFor(userRepository);

            Assert.That(result, Is.EqualTo(1));

            var users = service.SearchInFields<User>(new[] { "UserName" }, "xtest");

            Assert.That(users.Count, Is.EqualTo(1));
        }

        [Test]
        public void GetSaveAndDeleteSearchEntryFixture()
        {
            var service = new SearchService(savedSearchRepository, entityTypeRepository, savedSearchCategories);

            var savedSearch = new SavedSearch();
            savedSearch.GetType().GetProperty("Id").SetValue(savedSearch, new Guid("EACAF298-C5E2-48DB-93D4-204E497DD30C"), null);
            
            using (mocks.Record())
            {
                Expect.Call(savedSearchRepository.Get(savedSearch.Id)).Return(savedSearch);
                Expect.Call(savedSearchRepository.SaveOrUpdate(savedSearch)).Return(savedSearch);
                Expect.Call(() => savedSearchRepository.Delete(savedSearch));
            }

            using (mocks.Playback())
            {
                service.GetSavedSearch(savedSearch.Id);
                service.SaveSavedSearch(savedSearch);
                service.DeleteSavedSearch(savedSearch);
            }
        }

        protected override void CreateTestData()
        {
            var userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();
            var contentRepository = ServiceLocator.Current.GetInstance<IRepository<UserContent>>();
            var fieldRepository = ServiceLocator.Current.GetInstance<IRepository<Field>>();

            var u1 = new User
            {
                FirstName = "xtest",
                UserName = "xtest",
                Password = "xtest",
                Salt = "xtest",
                Email = "xtest@xtest.com",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now
            };

            var userContent = new UserContent {Code = "xtest"};
            var field = new StringField {Code = "field1", Name = new CultureString("es-ES", "campo1"), Description = new CultureString("es_ES","Description")};

            userContent.FieldValues.Add(new FieldValue {Field = field, Value = "value1"});

            u1.Content = userContent;

            fieldRepository.SaveOrUpdate(field);
            contentRepository.SaveOrUpdate(userContent);
            userRepository.SaveOrUpdate(u1);

            FlushAndEvict(u1);

            var orgRepository = ServiceLocator.Current.GetInstance<IRepository<Organization>>();

            var o1 = new Organization
                         {
                             Name = "xorg1",
                             Description = "xtest",
                             Content = {Code = "xorg1"}
                         };


            orgRepository.SaveOrUpdate(o1);

            u1.Organizations.Add(o1);

            FlushAndEvict(o1);
            FlushAndEvict(u1);

            // Esto se hace para terminar la transacción pendiente, si no no se actualiza el índice.
            new BurrowFramework().CloseWorkSpace();
            new BurrowFramework().InitWorkSpace();
        }

        protected override void Cleanup()
        {
            var userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();
            var orgRepository = ServiceLocator.Current.GetInstance<IRepository<Organization>>();

            foreach (var user in userRepository.FindAll())
            {
                userRepository.Delete(user);
            }

            foreach (var org in orgRepository.FindAll())
            {
                orgRepository.Delete(org);
            }
        }
    }
}
