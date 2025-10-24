namespace Adapting.News.Tests
{
    using System;
    using System.Collections.Generic;
    using Adapting.Network.Common.Culture;
    using Adapting.Network.Common.Util;
    using Adapting.Network.Core.Contents;
    using Adapting.Network.Core.CustomFields;
    using Adapting.Network.Services.Common;
    using Adapting.Network.Services.Contents;
    using Domain;
    using NHibernate.Burrow;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Services;

    public abstract class BaseNewsFixture
    {
        protected INewsService newsService;
        protected ICustomFieldService customFieldService;
        protected IContentsService contentsService;
        protected MockRepository mocks;

        protected IList<Article> articles;
        protected Article article1;
        protected Article article2;
        protected IList<Newsletter> newsletters;
        protected Newsletter newsletter1;
        protected Newsletter newsletter2;
        protected IList<Category> categories;
        protected Category category1;
        protected Category category2;
        protected IList<Event> events;
        protected Event event1;
        protected Event event2;
        protected ArticleType articleType;

        protected Dictionary<string, string> dictionaryCustomFields;
        protected Field field;
        protected FieldValue fieldValue;
        protected File file1;

        [SetUp]
        public virtual void Setup()
        {
            mocks = new MockRepository();

            newsService = mocks.StrictMock<INewsService>();
            customFieldService = mocks.StrictMock<ICustomFieldService>();
            contentsService = mocks.StrictMock<IContentsService>();

            categories = new List<Category>();
            events = new List<Event>();
            articles = new List<Article>();
            newsletters = new List<Newsletter>();

            dictionaryCustomFields = new Dictionary<string, string>();
            field = new Field();
            fieldValue = new FieldValue();
            file1 = new File();
            articleType = new ArticleType() {Name = "DefaultType"};


            CreateTestData();
        }

        [Test]
        //[Ignore("Test para crear el esquema de BD: network + news")]
        public void CreateOutputFileSchemaNewsTest()
        {
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit1");

            NHUtils.CreateOutputFileSchema(config, "SchemaNewsTest");
        }

        private void CreateTestData()
        {
            category1 = new Category() { Name = "Category 1", Position = 1 };
            category2 = new Category() { Name = "Category 2", Position = 2 };

            //category1.ChildCategories.Add(category2);
            
            categories.Add(category1);
            categories.Add(category2);

            article1 = new Article()
            {
                Title = "Titulo de la noticia1",
                Summary = "Resumen de la noticia1",
                Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 1</value></string>"),
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                ExpirationDate = DateTime.Parse("01/01/2010"),
                PublishDate = DateTime.Parse("01/01/2008"),
                ArticleType = articleType
            };
            
            article2 = new Article()
            {
                Title = "Titulo de la noticia2",
                Summary = "Resumen de la noticia2",
                Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 2</value></string>"),
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                ExpirationDate = DateTime.Parse("01/01/2010"),
                PublishDate = DateTime.Parse("01/01/2008"),
                ArticleType = articleType
            };

            article1.Categories.Add(category1);
            article1.Categories.Add(category2);
            article2.Categories.Add(category1);

            articles.Add(article1);
            articles.Add(article2);

            event1 = new Event()
            {                
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,               
                StartDate = DateTime.Parse("01/01/2009"),
                EndDate = DateTime.Parse("01/01/2010"),
                Location = "Hotel Astoria"
            };

            event2 = new Event()
            {               
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,                
                StartDate = DateTime.Parse("02/02/2009"),
                EndDate = DateTime.Parse("02/02/2010"),
                Location = "Hotel Astoria2"
            };

            event1.Categories.Add(category1);
            event1.Categories.Add(category2);
            event2.Categories.Add(category1);

            events.Add(event1);
            events.Add(event2);

            newsletter1 = new Newsletter() { Subject = "Asunto boletin1", Body = "Texto boletin1", Date = DateTime.Now };
            newsletter2 = new Newsletter() { Subject = "Asunto boletin2", Body = "Texto boletin2", Date = DateTime.Now };

            newsletter1.Articles.Add(article1);
            newsletter1.Articles.Add(article2);
            newsletter2.Articles.Add(article1);            

            newsletters.Add(newsletter1);
            newsletters.Add(newsletter2);

            // Añadimos campos variables   
            FieldFormat fieldFormat = new FieldFormat() { Name = "texto", FieldType = "text" };
            field.Compulsory = false;
            field.DefaultValue = "Anónimo";
            field.Format = fieldFormat;
            field.Name = new CultureString("<string default=\"es\"><value lang=\"es\">Autor</value></string>");
            Section section = new Section() { Name = "Más datos de noticias" };
            section.Fields.Add(field);
            fieldValue.Field = field;
            fieldValue.Value = "Lucas Fernández";
            article1.FieldValues.Add(fieldValue);

            dictionaryCustomFields.Add("field1", fieldValue.Value);
            
            file1.MimeType = "texto";
            file1.Name = "archivo1";
            article1.AddContent(file1);
        }

        [TearDown]
        public void Teardown()
        {
        }
    }
}
