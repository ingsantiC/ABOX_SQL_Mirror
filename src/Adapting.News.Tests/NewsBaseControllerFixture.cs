namespace Adapting.News.Tests
{
    using System;
    using System.Collections.Generic;
    using Core.Template;
    using Castle.MicroKernel.Registration;
    using Services;
    using TestServices;
    using Common.Culture;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.TestHelpers.Services;
    using Core.TestHelpers.Web;
    using Core.Web.Metadata;
    using Core.Workflow;
    using Domain;
    using NUnit.Framework;

    [TestFixture]
    public abstract class NewsBaseControllerFixture : BaseControllerFixture
    {
        protected INewsService NewsService { get; set; }
        protected ICategoryService CategoryService { get; set; }
        protected IWebManagerService WebManagerService { get; set; }

        protected IUserService UserService { get; set; }

        protected IWorkflowService WorkflowService { get; set; }

        protected IList<Article> articles;
        protected Article article1;
        protected Article article2;
        protected IList<StaticContentCategory> categories;
        protected Category category1;
        protected Category category2;
        protected IList<Event> events;
        protected Event event1;
        protected Event event2;
        protected ArticleType articleType;
        protected WebPageType webPageType;

        protected WebPage webPage;
        protected Template template;

        protected Dictionary<string, string> dictionaryCustomFields;
        protected Field field;
        protected FieldValue fieldValue;
        protected File file1;
        
        [SetUp]
        public virtual void NewsBaseControllerFixtureSetup()
        {
            NewsService = new TestNewsService();
            UserService = new TestUserService();
            WorkflowService = new TestWorkflowService();
            WebManagerService = Mocks.DynamicMock<IWebManagerService>();
            CategoryService = Mocks.DynamicMock<ICategoryService>();


            Container.Kernel.Register(Component.For<INewsService>().Instance(this.NewsService));
            Container.Kernel.Register(Component.For<IUserService>().Instance(this.UserService));
            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));
            Container.Kernel.Register(Component.For<IWebManagerService>().Instance(this.WebManagerService));
            Container.Kernel.Register(Component.For<ICategoryService>().Instance(this.CategoryService));

            CreateTestData();
        }

    
        private void CreateTestData()
        {
            categories = new List<StaticContentCategory>();
            events = new List<Event>();
            articles = new List<Article>();

            dictionaryCustomFields = new Dictionary<string, string>();
            field = new StringField();
            fieldValue = new FieldValue();
            file1 = new File();
            articleType = new ArticleType { Name = new CultureString("es","DefaultType") };

            template= new Template
                {
                        Entity = TemplateEntity.WebPage,
                        Name = "Plantilla"
                };

            webPageType = new WebPageType { Name = new CultureString("es", "DefaultType"),Template = template };

            webPage=new WebPage
                        {
                            Body = new CultureString("es-ES","Cuerpo de la página"),
                            Code= "pagWeb-01",
                            EntityType = webPageType,
                            Category = new Category{Title = new CultureString("es-ES","Cat1")},
                            Title= new CultureString("es-ES","Título de la página")
                        };

            category1 = new Category { Name = "Category 1", Title = new CultureString("es","Categoría 1"), Code = "cat1"};
            category2 = new Category { Name = "Category 2", Title = new CultureString("es", "Categoría 2"), Code = "cat2" };

            categories.Add(category1);
            categories.Add(category2);

            article1 = new Article
            {
                Title = new CultureString("es","Titulo de la noticia1"),
                Summary = new CultureString("es","Resumen de la noticia1"),
                Code = "art01",
                Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 1</value></string>"),
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                ExpirationDate = DateTime.Parse("01/01/2010"),
                PublishDate = DateTime.Parse("01/01/2008"),
                EntityType = articleType
            };

            article2 = new Article
            {
                Title = new CultureString("es","Titulo de la noticia2"),
                Summary = new CultureString("es","Resumen de la noticia2"),
                Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 2</value></string>"),
                Code = "art02",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                ExpirationDate = DateTime.Parse("01/01/2010"),
                PublishDate = DateTime.Parse("01/01/2008"),
                EntityType = articleType
            };

            article1.Category=category1;

            article2.Category=category1;

            articles.Add(article1);
            articles.Add(article2);

            event1 = new Event
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Code = "event01",
                StartDate = DateTime.Parse("01/01/2009"),
                EndDate = DateTime.Parse("01/01/2010"),
                Location = "Hotel Astoria"
            };

            event2 = new Event
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Code = "event02",
                StartDate = DateTime.Parse("02/02/2009"),
                EndDate = DateTime.Parse("02/02/2010"),
                Location = "Hotel Astoria2"
            };


            events.Add(event1);
            events.Add(event2);

            // Añadimos campos variables   
            field.Compulsory = false;
            field.DefaultValue = "Anónimo";
            field.Name = new CultureString("<string default=\"es\"><value lang=\"es\">Autor</value></string>");

            var schema = new Schema { Name = new CultureString("es","Más datos de noticias") };
            schema.AddField(field);

            fieldValue.Field = field;
            fieldValue.Value = "Lucas Fernández";
            article1.FieldValues.Add(fieldValue);

            dictionaryCustomFields.Add("field1", fieldValue.Value);

            file1.MimeType = "texto";
            file1.Name = "archivo1";
            article1.AddChildren(file1);
        }

        [TearDown]
        public void Teardown()
        {
            // Do nothing because of X and Y.
        }
    }
}
