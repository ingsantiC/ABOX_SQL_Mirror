namespace Adapting.Core.Tests.Integration
{
    using System;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Metadata;
    using Lucene.Net.Analysis;
    using Lucene.Net.Analysis.Standard;
    using Lucene.Net.QueryParsers;
    using Core.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Burrow;
    using NHibernate.Search;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class SearchFixture : CoreRepositoryFixtureBase
    {
        [Test]
        public void CreateSearchIndexes()
        {
            IFullTextSession session = Search.CreateFullTextSession(new BurrowFramework().GetSession());
        }

        [Test]
        public void SearchIndexedUser()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());

            var qp = new QueryParser("UserName", new StopAnalyzer());
            var nhQuery = session.CreateFullTextQuery(qp.Parse("test"), typeof(User));

            var results = nhQuery.List<User>();

            Assert.AreEqual(1, results.Count);
        }

        [Test]
        public void SearchMultiQuery()
        {
            var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());

            var query = new MultiFieldQueryParser(new[] {"UserName", "Email"}, new StandardAnalyzer());
            var nhQuery = session.CreateFullTextQuery(query.Parse("test@test.com"), typeof(User));

            var results = nhQuery.List<User>();

            Assert.AreEqual(1, results.Count);
        }

        //[Test]
        //public void SearchContent()
        //{
        //    var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());

        //    var qp = new QueryParser("Name", new StandardAnalyzer());
        //    var q1 = session.CreateFullTextQuery(qp.Parse("test"), typeof(StaticContent));

        //    var r1 = q1.List<StaticContent>();

        //    Assert.AreEqual(1, r1.Count);

        //    var q2 = session.CreateFullTextQuery(qp.Parse("parent"), typeof(StaticContent));

        //    var r2 = q2.List<StaticContent>();

        //    Assert.AreEqual(1, r2.Count);
        //}

        //[Test]
        //public void SearchMetadata()
        //{
        //    var session = Search.CreateFullTextSession(new BurrowFramework().GetSession());

        //    var qp = new QueryParser("schema1.meta1", new StandardAnalyzer());
        //    var q1 = session.CreateFullTextQuery(qp.Parse("value1"), typeof(StaticContent));
             
        //    var r1 = q1.List<StaticContent>();

        //    Assert.AreEqual(1, r1.Count);
        //}

        protected override void CreateTestData()
        {
            // USER
            var userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();

            var u1 = new User
                          {
                              FirstName = "test",
                              UserName = "test",
                              Password = "test",
                              Salt = "test",
                              Email = "test@test.com",
                              DateCreated = DateTime.Now,
                              DateModified = DateTime.Now,
                              Content = new UserContent {Code = "test"}
                          };

            userRepository.SaveOrUpdate(u1);

            FlushAndEvict(u1);

            // CONTENTS
            var contentRespository = ServiceLocator.Current.GetInstance<IRepository<StaticContent>>();
            var schemaRepository = ServiceLocator.Current.GetInstance<IRepository<Schema>>();

            var parent = new File
                             {
                                 Code = "parent",
                                 Name = "parent",
                                 MimeType = "text/plain",
                                 Description = "Descripción 1",
                                 RepositoryName = "Temp"
                             };

            var file = new File
                           {
                               Code = "test_file",
                               Name = "test",
                               MimeType = "text/plain",
                               Description = "Descripción 2",
                               RepositoryName = "Temp"
                           };

            parent.AddChildren(file);

            var section = new Schema {Code = "schema1", Name = new CultureString("es","schema1"), Entity = "user"};
            var field = new StringField
                            {
                                Code = "meta1",
                                Name =
                                    new CultureString("<string default=\"es\"><value lang=\"es\">meta1</value></string>"),
                                Description = new CultureString("es_ES", "Description")
                            };

            section.AddField(field);

            schemaRepository.SaveOrUpdate(section);

            var value = new FieldValue {Field = field, Value = "value1"};
            file.FieldValues.Add(value);

            contentRespository.SaveOrUpdate(file);
            contentRespository.SaveOrUpdate(parent);

            //FlushAndEvict(file);
            //FlushAndEvict(parent);

            // Esto se hace para terminar la transacción pendiente, si no no se actualiza el índice.
            new BurrowFramework().CloseWorkSpace();
            new BurrowFramework().InitWorkSpace();
        }

        protected override void Cleanup()
        {
            var userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();
            var contentRespository = ServiceLocator.Current.GetInstance<IRepository<StaticContent>>();
            var schemaRepository = ServiceLocator.Current.GetInstance<IRepository<Schema>>();

            foreach (var user in userRepository.FindAll())
            {
                userRepository.Delete(user);
            }

            foreach (var content in contentRespository.FindAll())
            {
                contentRespository.Delete(content);
            }

            foreach (var schema in schemaRepository.FindAll())
            {
                schemaRepository.Delete(schema);
            }
        }
    }
}