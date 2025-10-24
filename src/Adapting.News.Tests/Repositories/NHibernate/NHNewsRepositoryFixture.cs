namespace Adapting.News.Tests.Repositories.NHibernate
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Metadata;
    using Core.TestHelpers;
    using Core.Web.Metadata;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class NHNewsRepositoryFixture : RepositoryFixtureBase
    {
        private IRepository<Article> articleRepository;
        private IRepository<Event> eventRepository;
        private IRepository<StaticContentCategory> staticContentCategoryRepository;
        private IRepository<ArticleType> articleTypeRepository;
        private IRepository<Comment> commentRepository;

        private IRepository<Field> fieldRepository;
        private IRepository<FieldValue> fieldValueRepository;
        private IRepository<Schema> sectionRepository;
        private IRepository<ListElement> listElementRepository;

        private IRepository<File> fileRepository;        

        private Guid idArticle1;
        private Guid idEvent1;
        private ArticleType articleType;
        private StaticContentCategory category1;

        protected override void Setup()
        {
            articleRepository = ServiceLocator.Current.GetInstance<IRepository<Article>>();
            eventRepository = ServiceLocator.Current.GetInstance<IRepository<Event>>();
            staticContentCategoryRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContentCategory>>();
            articleTypeRepository = ServiceLocator.Current.GetInstance<IRepository<ArticleType>>();
            commentRepository = ServiceLocator.Current.GetInstance<IRepository<Comment>>();

            fieldRepository = ServiceLocator.Current.GetInstance<IRepository<Field>>();
            fieldValueRepository = ServiceLocator.Current.GetInstance<IRepository<FieldValue>>();
            listElementRepository = ServiceLocator.Current.GetInstance<IRepository<ListElement>>();
            sectionRepository = ServiceLocator.Current.GetInstance<IRepository<Schema>>();

            fileRepository = ServiceLocator.Current.GetInstance<IRepository<File>>();            
        }

        [Test]
        public void TestArticleHasCategories()
        {
            IList<Article> articles = articleRepository.FindAll().ToList();

            var article = articleRepository.Get(idArticle1);

            Assert.AreEqual(2, articles.Count); // 2 artículos
            Assert.AreEqual("Titulo de la noticia1", article.Title.SingleString);
            Assert.AreEqual("Resumen de la noticia1", article.Summary.SingleString);
            Assert.AreEqual("Cuerpo de la noticia 1", article.Body.SingleString);

            Assert.IsNotNull(article.Category);
        }

        [Test]
        public void TestCategoriesHasArticles()
        {
            var categories = staticContentCategoryRepository.FindAll().ToList();
            
            Assert.IsNotNull(categories[0].Contents.Count);
        }

        [Test]
        public void TestArticleHasAnEventAndEventHasArticle()
        {
            var article = articleRepository.Get(idArticle1);
            var event1 = eventRepository.Get(idEvent1);

            Assert.IsNotNull(article.Events);
            Assert.AreEqual("Nombre del evento1", article.Events[0].Name);

            Assert.IsNotNull(event1.Article);
            Assert.AreEqual(event1.Article, article);
            Assert.AreEqual(article.Events[0].Name, event1.Name);
        }

        [Test]
        public void TestArticleHasCustomFields()
        {
            var article = articleRepository.Get(idArticle1);

            Assert.AreEqual(2, article.EntityType.Schemas.Count);
            Assert.AreEqual(2, article.EntityType.Schemas[0].Fields.Count);
            Assert.AreEqual(2, article.FieldValues.Count);
        }

        [Test]
        public void CanUpdateArticle()
        {
            var articles = articleRepository.FindAll().ToList();

            Assert.That(articles.Count, Is.EqualTo(2));

            var article = articleRepository.Get(idArticle1);

            article.Body.AddValue("en", "This is the text in english");
            article.Body.DefaultLanguage = "en";

            article.Body.RemoveValue("es");

            var savedArticle = articleRepository.SaveOrUpdate(article);

            Assert.That(savedArticle.Body.ToString(), Is.EqualTo("This is the text in english"));
            Assert.That(savedArticle.Body.Languages.Count(), Is.EqualTo(1));
        }

        [Test]
        public void TestArticleHasAnnexesAttached()
        {
            var article = articleRepository.Get(idArticle1);

            Assert.AreEqual(2, article.Annexes.Count);
            Assert.IsInstanceOf(typeof(Annex), article.Annexes[0]);
        }

        [Test]
        public void TestEventRepository()
        {
            var events = eventRepository.FindAll().ToList();

            Assert.AreEqual(2, events.Count);

            foreach (var ev in events)
            {
                Assert.That(ev.Location.StartsWith("Hotel Astoria"));
            }

        }


        [Test]
        public void TestArticleHasComments()
        {            
            // Creamos los comentarios
            var comment1 = new Comment { Date = DateTime.Now, Text = "texto del comentario", UserName = "test" };
            var comment2 = new Comment { Date = DateTime.Now, Text = "texto del comentario 2", UserName = "test" };
            commentRepository.SaveOrUpdate(comment1);
            commentRepository.SaveOrUpdate(comment2);

            var article = articleRepository.Get(idArticle1);
            article.Comments.Add(comment1);
            article.Comments.Add(comment2);
            articleRepository.SaveOrUpdate(article);

            article = articleRepository.Get(idArticle1);
            Assert.AreEqual(2, article.Comments.Count);
        }

        [Test]
        public void CanDeleteAnArticle()
        {
            var articles = articleRepository.FindAll().ToList();

            var count = articles.Count;

            articleRepository.Delete(articles[0]);

            articles = articleRepository.FindAll().ToList();

            Assert.AreEqual(count, articles.Count + 1);
        }

        [Test]
        public void CanSaveLongBodyWithMultipleLanguages()
        {
            var description = new CultureString("es-ES", "Choro vitae assentior per cu. Dolore bonorum alienum per no, brute volumus duo ei, tempor nostrum ea sit. Sint putant tritani sit ne, ad eripuit ornatus omittantur vis, ne tibique mentitum qui. Pri id decore timeam theophrastus, sit audiam legendos ex. Qui ne laudem epicurei.Te lobortis philosophia vix. Cu quo reque legere percipit, amet denique no nam. Ut sonet vocent nusquam mea, pri voluptua expetenda at, quo in dolor tempor eruditi. Integre volutpat dignissim ei quo, nec altera eleifend at, omnes tincidunt est eu. Sint exerci posidonium pri ex, simul ponderum ei mei, quo homero vidisse instructior cu.Pri illum habemus ea. Id fabulas definitionem vel. Commune ullamcorper ut sed, eu principes splendide interesset sea, noster malorum vim in. Id cum lorem detraxit inimicus, cu atqui ridens qui. Eum no virtute detracto, ei his nominavi petentium democritum.Id cum augue persius posidonium, cu mea scaevola sensibus. Vel an nonumy aeterno labores. Ignota verterem phaedrum sit et. Esse erroribus qui ad, mei mazim timeam voluptua ea, no has nostro accumsan atomorum.Brute maiestatis ius ei, eam placerat deseruisse at. Eam ea sonet blandit, his ad fugit nonummy. Sint accommodare ad eum. Dicunt interesset appellantur vis in, et vim soluta pericula, nam te iisque maiestatis elaboraret.Quo fabulas reprimique accommodare ea. No alterum propriae vel, et pro argumentum honestatis, per salutandi consequuntur id. Ubique referrentur per cu, velit verear integre est ad. At audire latine cum, usu no mazim possim scriptorem. Munere scripta id mea, et usu liber patrioque elaboraret, aperiam dissentiunt concludaturque vel et.Vix probo illud congue no. Sit dolorum molestiae euripidis ex, mazim abhorreant sit ea. Mea cu aliquid delectus vivendum. Detraxit ullamcorper te quo, per no sanctus sensibus patrioque, ex virtute accumsan est. Mel no tamquam maluisset, possim menandri mel an, assum paulo delicatissimi no sit. Ipsum fabulas volutpat te usu, oblique tractatos constituto ne mea, eius aeterno te per.At amet errem tation has, at duo labore liberavisse. Nam convenire salutandi ad, elit putent fabulas no pri. At qui minimum lucilius intellegat. Eu facer commune scriptorem vim.Mea ea quaeque ancillae intellegat. No has error decore, vix cetero iuvaret an, id vide postea nec. Eos nonumy oporteat dissentias ad, pro alia velit aliquam in, alienum mentitum mel cu. Eos ut enim tation prodesset, ea assum iriure vim. Errem dictas tamquam ad eum, ius utinam legendos accusamus ei. Per ex viderer dissentias.Timeam ceteros phaedrum nam in. In dolorem corpora accommodare eos, his an puto nonumy. An has eirmod apeirian inimicus, his mazim labore no, ad hinc vulputate has. Nec ex possit singulis, his magna forensibus necessitatibus et. An lorem mollis concludaturque mea. Vero movet utamur pro ea, at usu exerci nonumy suscipiantur, ne audiam alterum eruditi vis.");
            description.AddValue("en-GB", "Choro vitae assentior per cu. Dolore bonorum alienum per no, brute volumus duo ei, tempor nostrum ea sit. Sint putant tritani sit ne, ad eripuit ornatus omittantur vis, ne tibique mentitum qui. Pri id decore timeam theophrastus, sit audiam legendos ex. Qui ne laudem epicurei.Te lobortis philosophia vix. Cu quo reque legere percipit, amet denique no nam. Ut sonet vocent nusquam mea, pri voluptua expetenda at, quo in dolor tempor eruditi. Integre volutpat dignissim ei quo, nec altera eleifend at, omnes tincidunt est eu. Sint exerci posidonium pri ex, simul ponderum ei mei, quo homero vidisse instructior cu.Pri illum habemus ea. Id fabulas definitionem vel. Commune ullamcorper ut sed, eu principes splendide interesset sea, noster malorum vim in. Id cum lorem detraxit inimicus, cu atqui ridens qui. Eum no virtute detracto, ei his nominavi petentium democritum.Id cum augue persius posidonium, cu mea scaevola sensibus. Vel an nonumy aeterno labores. Ignota verterem phaedrum sit et. Esse erroribus qui ad, mei mazim timeam voluptua ea, no has nostro accumsan atomorum.Brute maiestatis ius ei, eam placerat deseruisse at. Eam ea sonet blandit, his ad fugit nonummy. Sint accommodare ad eum. Dicunt interesset appellantur vis in, et vim soluta pericula, nam te iisque maiestatis elaboraret.Quo fabulas reprimique accommodare ea. No alterum propriae vel, et pro argumentum honestatis, per salutandi consequuntur id. Ubique referrentur per cu, velit verear integre est ad. At audire latine cum, usu no mazim possim scriptorem. Munere scripta id mea, et usu liber patrioque elaboraret, aperiam dissentiunt concludaturque vel et.Vix probo illud congue no. Sit dolorum molestiae euripidis ex, mazim abhorreant sit ea. Mea cu aliquid delectus vivendum. Detraxit ullamcorper te quo, per no sanctus sensibus patrioque, ex virtute accumsan est. Mel no tamquam maluisset, possim menandri mel an, assum paulo delicatissimi no sit. Ipsum fabulas volutpat te usu, oblique tractatos constituto ne mea, eius aeterno te per.At amet errem tation has, at duo labore liberavisse. Nam convenire salutandi ad, elit putent fabulas no pri. At qui minimum lucilius intellegat. Eu facer commune scriptorem vim.Mea ea quaeque ancillae intellegat. No has error decore, vix cetero iuvaret an, id vide postea nec. Eos nonumy oporteat dissentias ad, pro alia velit aliquam in, alienum mentitum mel cu. Eos ut enim tation prodesset, ea assum iriure vim. Errem dictas tamquam ad eum, ius utinam legendos accusamus ei. Per ex viderer dissentias.Timeam ceteros phaedrum nam in. In dolorem corpora accommodare eos, his an puto nonumy. An has eirmod apeirian inimicus, his mazim labore no, ad hinc vulputate has. Nec ex possit singulis, his magna forensibus necessitatibus et. An lorem mollis concludaturque mea. Vero movet utamur pro ea, at usu exerci nonumy suscipiantur, ne audiam alterum eruditi vis.");
            description.AddValue("fr-FR", "Choro vitae assentior per cu. Dolore bonorum alienum per no, brute volumus duo ei, tempor nostrum ea sit. Sint putant tritani sit ne, ad eripuit ornatus omittantur vis, ne tibique mentitum qui. Pri id decore timeam theophrastus, sit audiam legendos ex. Qui ne laudem epicurei.Te lobortis philosophia vix. Cu quo reque legere percipit, amet denique no nam. Ut sonet vocent nusquam mea, pri voluptua expetenda at, quo in dolor tempor eruditi. Integre volutpat dignissim ei quo, nec altera eleifend at, omnes tincidunt est eu. Sint exerci posidonium pri ex, simul ponderum ei mei, quo homero vidisse instructior cu.Pri illum habemus ea. Id fabulas definitionem vel. Commune ullamcorper ut sed, eu principes splendide interesset sea, noster malorum vim in. Id cum lorem detraxit inimicus, cu atqui ridens qui. Eum no virtute detracto, ei his nominavi petentium democritum.Id cum augue persius posidonium, cu mea scaevola sensibus. Vel an nonumy aeterno labores. Ignota verterem phaedrum sit et. Esse erroribus qui ad, mei mazim timeam voluptua ea, no has nostro accumsan atomorum.Brute maiestatis ius ei, eam placerat deseruisse at. Eam ea sonet blandit, his ad fugit nonummy. Sint accommodare ad eum. Dicunt interesset appellantur vis in, et vim soluta pericula, nam te iisque maiestatis elaboraret.Quo fabulas reprimique accommodare ea. No alterum propriae vel, et pro argumentum honestatis, per salutandi consequuntur id. Ubique referrentur per cu, velit verear integre est ad. At audire latine cum, usu no mazim possim scriptorem. Munere scripta id mea, et usu liber patrioque elaboraret, aperiam dissentiunt concludaturque vel et.Vix probo illud congue no. Sit dolorum molestiae euripidis ex, mazim abhorreant sit ea. Mea cu aliquid delectus vivendum. Detraxit ullamcorper te quo, per no sanctus sensibus patrioque, ex virtute accumsan est. Mel no tamquam maluisset, possim menandri mel an, assum paulo delicatissimi no sit. Ipsum fabulas volutpat te usu, oblique tractatos constituto ne mea, eius aeterno te per.At amet errem tation has, at duo labore liberavisse. Nam convenire salutandi ad, elit putent fabulas no pri. At qui minimum lucilius intellegat. Eu facer commune scriptorem vim.Mea ea quaeque ancillae intellegat. No has error decore, vix cetero iuvaret an, id vide postea nec. Eos nonumy oporteat dissentias ad, pro alia velit aliquam in, alienum mentitum mel cu. Eos ut enim tation prodesset, ea assum iriure vim. Errem dictas tamquam ad eum, ius utinam legendos accusamus ei. Per ex viderer dissentias.Timeam ceteros phaedrum nam in. In dolorem corpora accommodare eos, his an puto nonumy. An has eirmod apeirian inimicus, his mazim labore no, ad hinc vulputate has. Nec ex possit singulis, his magna forensibus necessitatibus et. An lorem mollis concludaturque mea. Vero movet utamur pro ea, at usu exerci nonumy suscipiantur, ne audiam alterum eruditi vis.");

            var article1 = new Article
                               {
                                   Code = "article1123",
                                   Title = new CultureString("es", "Titulo de la noticia1"),
                                   Summary = new CultureString("es", "Resumen de la noticia1"),
                                   Body = description,
                                   ExpirationDate = DateTime.Now,
                                   PublishDate = DateTime.Now,
                                   DateCreated = DateTime.Now,
                                   DateModified = DateTime.Now,
                                   EntityType = articleType,
                                   WorkflowState = "Published",
                                   WorkflowStateDate = DateTime.Now,
                                   Category = category1
                               };


            this.articleRepository.SaveOrUpdate(article1);

            var id = article1.Id;

            this.FlushAndEvict(article1);

            var article = articleRepository.Get(id);

            Assert.AreEqual(article.Body, description);
        }


        protected override void CreateTestData()
        {
            Setup();

            articleType = new ArticleType { Name = new CultureString("es", "DefaultType") };

            category1 = new StaticContentCategory { Entity="Category", Code = "cat1", Title = new CultureString("es", "Categoría 1"), Description = new CultureString("es", "Descripción 1") };
            var category2 = new StaticContentCategory { Entity = "Category", Code = "cat2", Title = new CultureString("es", "Categoría 2"), Description = new CultureString("es", "Descripción 2") };

            staticContentCategoryRepository.SaveOrUpdate(category1);
            staticContentCategoryRepository.SaveOrUpdate(category2);

            FlushAndEvict(category1);
            FlushAndEvict(category2);


            var campo1 = new StringField { Code = "Autor", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Autor</value></string>"), Description = new CultureString("es-ES","Descripcion")};
            var campo2 = new IntField { Code = "Referencias", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Num. referencias</value></string>"), Description = new CultureString("es-ES", "Descripcion") };
            var campo3 = new ListField { Code = "Lista", Name = new CultureString("<string default=\"es\"><value lang=\"es\">miLista</value></string>"), Description = new CultureString("es-ES", "Descripcion") };
            var campo4 = new MemoField { Code = "Descripción", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Descripción</value></string>"), Description = new CultureString("es-ES", "Descripcion") };
            fieldRepository.SaveOrUpdate(campo2);
            fieldRepository.SaveOrUpdate(campo3);
            fieldRepository.SaveOrUpdate(campo4);

            var articleSection1 = new Schema { Code = "Seccion1", Name = new CultureString("es", "Sección 1 de noticias"), Entity = "article" };
            var articleSection2 = new Schema { Code = "Seccion2", Name = new CultureString("es", "Sección 2 de noticias"), Entity = "article" };
            articleSection1.AddField(campo1);
            articleSection1.AddField(campo2);
            articleSection2.AddField(campo3);
            articleSection2.AddField(campo4);
            sectionRepository.SaveOrUpdate(articleSection1);
            sectionRepository.SaveOrUpdate(articleSection2);

            var elemento1 = new ListElement { Position = 1, Value = new CultureString("<string default=\"es\"><value lang=\"es\">valor1</value></string>") };
            var elemento2 = new ListElement { Position = 2, Value = new CultureString("<string default=\"es\"><value lang=\"es\">valor2</value></string>") };
            var elemento3 = new ListElement { Position = 3, Value = new CultureString("<string default=\"es\"><value lang=\"es\">valor3</value></string>") };
            listElementRepository.SaveOrUpdate(elemento1);
            listElementRepository.SaveOrUpdate(elemento2);
            listElementRepository.SaveOrUpdate(elemento3);

            campo3.ListElements.Add(elemento1);
            campo3.ListElements.Add(elemento2);
            campo3.ListElements.Add(elemento3);
            fieldRepository.SaveOrUpdate(campo3);


            var fieldValue1 = new FieldValue { Field = campo1, Value = "valorCampo1" };
            fieldValueRepository.SaveOrUpdate(fieldValue1);

            var fieldValue2 = new FieldValue { Field = campo2, Value = "1999" };
            fieldValueRepository.SaveOrUpdate(fieldValue2);

            articleType.Schemas.Add(articleSection1);
            articleType.Schemas.Add(articleSection2);
            articleTypeRepository.SaveOrUpdate(articleType);

            var article1 = new Article
                               {
                                   Code = "article1",
                                   Title = new CultureString("es", "Titulo de la noticia1"),
                                   Summary = new CultureString("es", "Resumen de la noticia1"),
                                   Body = new CultureString("es", "Cuerpo de la noticia 1"),
                                   ExpirationDate = DateTime.Parse("01/01/2010"),
                                   PublishDate = DateTime.Parse("01/01/2008"),
                                   DateCreated = DateTime.Now,
                                   DateModified = DateTime.Now,
                                   EntityType = articleType,
                                   WorkflowState = "Published",
                                   WorkflowStateDate = DateTime.Now
                               };

            article1.FieldValues.Add(fieldValue1);
            article1.FieldValues.Add(fieldValue2);

            var article2 = new Article
                                   {
                                       Code = "article2",
                                       Title = new CultureString("es", "Titulo de la noticia2"),
                                       Summary = new CultureString("es", "Resumen de la noticia2"),
                                       Body =
                                           new CultureString(
                                           "<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 2</value></string>"),
                                       ExpirationDate = DateTime.Parse("01/01/2110"),
                                       PublishDate = DateTime.Parse("01/01/2008"),
                                       DateCreated = DateTime.Now,
                                       DateModified = DateTime.Now,
                                       EntityType = articleType,
                                       WorkflowState = "Published",
                                       WorkflowStateDate = DateTime.Now
                                   };

            article1.Category = category1;
            article2.Category = category1;

            var event1 = new Event
                             {
                                 Code = "event1",
                                 DateCreated = DateTime.Now,
                                 DateModified = DateTime.Now,
                                 Title = new CultureString("es", "Nombre del evento1"),
                                 Description = new CultureString("es", "Descripción del evento1"),
                                 StartDate = DateTime.Parse("01/01/2009"),
                                 EndDate = DateTime.Parse("01/01/2010"),
                                 Location = "Hotel Astoria",
                                 Article = article1,
                               };

            var event2 = new Event
                               {
                                   Code = "event2",
                                   DateCreated = DateTime.Now,
                                   DateModified = DateTime.Now,
                                   Title = new CultureString("es", "Nombre del evento2"),
                                   Description = new CultureString("es", "Descripción del evento2"),
                                   StartDate = DateTime.Parse("02/02/2009"),
                                   EndDate = DateTime.Parse("02/02/2010"),
                                   Location = "Hotel Astoria2",
                                   Article = article2,
                               };


            var file1 = new Annex { Code = "file1", MimeType = System.Net.Mime.MediaTypeNames.Text.Plain, Name = "archivo1", Description = "Descripción 1", RepositoryName = "Temp" };
            var file2 = new Annex { Code = "file2", MimeType = System.Net.Mime.MediaTypeNames.Text.Plain, Name = "archivo2", Description = "Descripción 2", RepositoryName = "Temp" };

            fileRepository.SaveOrUpdate(file1);
            fileRepository.SaveOrUpdate(file2);

            FlushAndEvict(file1);
            FlushAndEvict(file2);

            article1.AddChildren(file1);
            article1.AddChildren(file2);

            articleRepository.SaveOrUpdate(article1);
            articleRepository.SaveOrUpdate(article2);

            eventRepository.SaveOrUpdate(event1);
            eventRepository.SaveOrUpdate(event2);

            FlushAndEvict(article1);
            FlushAndEvict(article2);

            idArticle1 = article1.Id;

            idEvent1 = event1.Id;

        }
    }
}
