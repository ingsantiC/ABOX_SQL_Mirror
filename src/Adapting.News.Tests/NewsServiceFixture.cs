namespace Adapting.News.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Data;
    using Core.Metadata;
    using Core.Template;
    using Domain;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Services;

    [TestFixture]
    public class NewsServiceFixture
    {
        private MockRepository mocks;

        private IContentRepository<Article> articleRepository;
        private IContentRepository<Event> eventRepository;
        private IContentRepository<StaticContentCategory> staticContentCategoryRepository;
        private IRepository<ArticleType> articleTypeRepository;
        private IRepository<Schema> articleSectionRepository;
        private IRepository<Field> fieldRepository;
        private IRepository<FieldValue> fieldValueRepository;
        private IRepository<ContentRelation> contentRelationRepository;

        private ITemplateService templateService;
        
             
        private INewsService newsService;


        [SetUp]
        public void Init()
        {
            mocks = new MockRepository();

            articleRepository = mocks.StrictMock<IContentRepository<Article>>();
            eventRepository = mocks.StrictMock<IContentRepository<Event>>();
            staticContentCategoryRepository = mocks.StrictMock<IContentRepository<StaticContentCategory>>();
            articleSectionRepository = mocks.StrictMock<IRepository<Schema>>();
            articleTypeRepository = mocks.StrictMock<IRepository<ArticleType>>();
            fieldRepository = mocks.StrictMock<IRepository<Field>>();
            fieldValueRepository = mocks.StrictMock<IRepository<FieldValue>>();
            contentRelationRepository = mocks.StrictMock<IRepository<ContentRelation>>();
            templateService = mocks.StrictMock<ITemplateService>();
            
            
            newsService = new NewsService(articleRepository, eventRepository, articleTypeRepository, fieldRepository, articleSectionRepository, fieldValueRepository, contentRelationRepository, null, staticContentCategoryRepository,templateService);

        }

        [Test]
        public void CanSaveGetAndDeleteArticles()
        {
            var article1 = new Article { Title = new CultureString("es","Titulo de la noticia1"), Summary = new CultureString("es","Resumen de la noticia1"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 1</value></string>")};
            var article2 = new Article { Title = new CultureString("es","Titulo de la noticia2"), Summary = new CultureString("es","Resumen de la noticia2"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 2</value></string>") };
            
            using (mocks.Record())
            {
                Expect.Call(articleRepository.SaveOrUpdateContent(article1,false)).IgnoreArguments().Return(article1);
                Expect.Call(articleRepository.Get(1)).IgnoreArguments().Return(article1).Repeat.Times(2);
                Expect.Call(() => articleRepository.Delete(article1)).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                var art1 = newsService.SaveArticle(article1,false);
                var art2 = newsService.GetArticle(article2.Id);
                newsService.DeleteArticle(art1.Id);
                newsService.DeleteArticle(art2);

                Assert.AreEqual(art1, article1);
                Assert.AreEqual(art1, art2);
            }
        }

        [Test]
        public void CanSaveGetAndDeleteEvents()
        {
            var event1 = new Event
                               {
                                   Name = "Evento 1",
                                   StartDate = DateTime.Parse("01/01/2009"),
                                   EndDate = DateTime.Parse("01/01/2010"),
                                   Location = "Hotel Astoria"
                               };

            var event2 = new Event
                               {
                                   Name = "Evento 2",
                                   StartDate = DateTime.Parse("01/01/2009"),
                                   EndDate = DateTime.Parse("01/01/2010"),
                                   Location = "Hotel Astoria2"
                               };

            using (mocks.Record())
            {
                Expect.Call(eventRepository.SaveOrUpdateContent(event1,false)).IgnoreArguments().Return(event1);
                Expect.Call(eventRepository.Get(1)).IgnoreArguments().Return(event1).Repeat.Times(2);
                Expect.Call(() => eventRepository.Delete(event1)).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                var e1 = newsService.SaveEvent(event1);
                var e2 = newsService.GetEvent(event2.Id);
                newsService.DeleteEvent(e1.Id);
                newsService.DeleteEvent(e2);

                Assert.AreEqual(e1, event1);
                Assert.AreEqual(e1, e2);
            }
        }

        [Test]
        public void CanSaveGetAndDeleteCategories()
        {
            var category1 = new Category {Name = "Category 1", Code="cat1"};
            var category2 = new Category {Name = "Category 2", Code="cat2"};

            using (mocks.Record())
            {
                Expect.Call(staticContentCategoryRepository.SaveOrUpdateContent(category1,false)).IgnoreArguments().Return(category1).Repeat.Twice();
                Expect.Call(() => staticContentCategoryRepository.Delete(category1)).IgnoreArguments().Repeat.Twice();
            }

            using (mocks.Playback())
            {
                var cat1 = newsService.SaveCategory(category1);
                var cat2 = newsService.SaveCategory(category2);
                newsService.DeleteCategory(cat1);
                newsService.DeleteCategory(cat2);

                Assert.AreEqual(cat1, category1);
                Assert.AreEqual(cat1, cat2);
            }
        }
        
        [Test]
        public void CanSaveAndGetArticleTypes()
        {
            var articleTypeParent = new ArticleType { Code = "ArticleTypeParent", Name = new CultureString("es-ES", "ArticleTypeParent") };
            var articleType1 = new ArticleType { Code = "Type1", Name = new CultureString("es-ES", "Empresa"), Parent = articleTypeParent };
            
            using (mocks.Record())
            {
                Expect.Call(articleTypeRepository.SaveOrUpdate(articleType1)).IgnoreArguments().Return(articleType1);
                Expect.Call(articleTypeRepository.Get(articleType1.Id)).IgnoreArguments().Return(articleType1);
            }

            using (mocks.Playback())
            {
                var aT1 = newsService.SaveArticleType(articleType1);
                var aT2 = newsService.GetArticleType(articleType1.Id);
                Assert.AreEqual(aT1, aT2);
            }
        }

        [Test]
        public void CanSearchArticlesWithFilters()
        {
            var category1 = new Category { Name = "category1" };
            var category2 = new Category { Name = "category2" };

            IList<Article> expected = new List<Article>();
            var article1 = new Article { PublishDate = DateTime.Parse("01/01/2109"), Title = new CultureString("es","Titulo 1 desofuscar"), Summary = new CultureString("es","Subitulo 1"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 1</value></string>") };
            var article2 = new Article { PublishDate = DateTime.Parse("01/01/2110"), Title = new CultureString("es","Titulo 2"), Summary = new CultureString("es","Subitulo 2"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 2</value></string>") };
            var article3 = new Article { PublishDate = DateTime.Parse("01/01/2111"), Title = new CultureString("es","Titulo 3"), Summary = new CultureString("es","Subitulo desofuscar 3"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 3</value></string>") };
            var article4 = new Article { PublishDate = DateTime.Parse("01/06/2111"), Title = new CultureString("es","Titulo 4"), Summary = new CultureString("es","Subitulo 4"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">desofuscar Cuerpo de la noticia 4</value></string>") };
            var article5 = new Article { PublishDate = DateTime.Parse("01/06/2000"), Title = new CultureString("es","Titulo 5"), Summary = new CultureString("es","Subitulo 5"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 5</value></string>") };
            expected.Add(article1);
            expected.Add(article2);
            expected.Add(article3);
            expected.Add(article4);
            expected.Add(article5);

            article1.Category=category1;
            article2.Category=category2;
            article3.Category=category1;
            article4.Category=category1;

            using (mocks.Record())
            {
                SetupResult.For(articleRepository.FindAll()).Return(expected.AsQueryable());
            }

            using (mocks.Playback())
            {
                IEnumerable<Article> articles = newsService.GetArticles();

                Assert.AreEqual(1, articles.Count());

                articles = newsService.GetArticles(true);

                Assert.AreEqual(5, articles.Count());

                articles = newsService.GetArticles(false);

                Assert.AreEqual(1, articles.Count());
                
                articles = newsService.GetArticles(null);

                Assert.AreEqual(5, articles.Count());

                articles = newsService.GetArticles(true, "desofuscar");

                Assert.AreEqual(3, articles.Count());

                articles = newsService.GetArticles(true, "", null, DateTime.Parse("01/01/2108"), DateTime.Parse("02/01/2110"));

                Assert.AreEqual(2, articles.Count());

                articles = newsService.GetArticles(true, "desofuscar", null, DateTime.Parse("01/01/2108"), DateTime.Parse("02/01/2110"));

                Assert.AreEqual(1, articles.Count());

                articles = newsService.GetArticles(true, "", null, DateTime.Parse("01/12/2109"), null);

                Assert.AreEqual(3, articles.Count());

                articles = newsService.GetArticles(true, "", null, null, DateTime.Parse("01/12/2110"));

                Assert.AreEqual(3, articles.Count());

                articles = newsService.GetArticles(true, "desofuscar", null, null, DateTime.Parse("01/12/2110"));

                Assert.AreEqual(1, articles.Count());

                articles = newsService.GetArticles(true, "desofuscar", category1, DateTime.Parse("01/01/2108"), DateTime.Parse("02/01/2110"));

                Assert.AreEqual(1, articles.Count());

                articles = newsService.GetArticles(true, "", category1);

                Assert.AreEqual(3, articles.Count());

                articles = newsService.GetArticles(true, "desofuscar", category2);

                Assert.AreEqual(0, articles.Count());
            }
        }

        [Test]
        public void CanFilterArticlesByCategory()
        {
            var category1 = new Category {Name = "category1"};
            var category2 = new Category {Name = "category2"};

            IList<Article> expected = new List<Article>();
            var article1 = new Article { PublishDate = DateTime.Parse("01/01/2009"), Title = new CultureString("es","Titulo 1 desofuscar"), Summary = new CultureString("es","Subitulo 1"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 1</value></string>") };
            var article2 = new Article { PublishDate = DateTime.Parse("01/01/2010"), Title = new CultureString("es","Titulo 2"), Summary = new CultureString("es","Subitulo 1"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 2</value></string>") };
            var article3 = new Article { PublishDate = DateTime.Parse("01/01/2011"), Title = new CultureString("es","Titulo 3"), Summary = new CultureString("es","Subitulo desofuscar 1"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 3</value></string>") };
            var article4 = new Article { PublishDate = DateTime.Parse("01/06/2011"), Title = new CultureString("es","Titulo 4"), Summary = new CultureString("es","Subitulo 1"), Body = new CultureString("<string default=\"es\"><value lang=\"es\">desofuscar Cuerpo de la noticia 4</value></string>") };
            article1.Category=category1;
            article2.Category=category1;
            article3.Category=category1;
            article4.Category=category2;
            expected.Add(article1);
            expected.Add(article2);
            expected.Add(article3);
            expected.Add(article4);

            using (mocks.Record())
            {
                SetupResult.For(articleRepository.FindAll()).Return(expected.AsQueryable());
            }

            using (mocks.Playback())
            {
                IList<Article> articles = newsService.FindArticlesByCategory(category1);

                Assert.AreEqual(3, articles.Count);

                articles = newsService.FindArticlesByCategory(category2);

                Assert.AreEqual(1, articles.Count);                
            }
        }

        [TearDown]
        public void End()
        {
            mocks.VerifyAll();
        }


    }
}
