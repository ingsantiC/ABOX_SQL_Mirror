namespace Adapting.News.Tests.Repositories.NHibernate
{
    using System;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Template;
    using Core.TestHelpers;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [TestFixture]
    public class WebPageRepositoryFixture : RepositoryFixtureBase
    {
        private IRepository<WebPage> webPageRepository;
        private IRepository<WebPageType> webPageTypeRepository;
        private IRepository<WebPageContentRelation> webPageContentRelationRepository;
        private IRepository<Template> templateRepository;
       
        private WebPage webPage1;
        private WebPageType webPageType1;
        private Template template;


        protected override void Setup()
        {
            webPageRepository = ServiceLocator.Current.GetInstance<IRepository<WebPage>>();
            webPageTypeRepository = ServiceLocator.Current.GetInstance<IRepository<WebPageType>>();
            webPageContentRelationRepository = ServiceLocator.Current.GetInstance<IRepository<WebPageContentRelation>>();
            templateRepository = ServiceLocator.Current.GetInstance<IRepository<Template>>();
        }

       
        [Test]
        public void CanGetUpdateAndDeleteWebPage()
        {
            var allWebPages = webPageRepository.FindAll().Count();

            var webPage = webPageRepository.Get(webPage1.Id);
            Assert.AreNotEqual(webPage, null);

            webPage.Body = new CultureString("es-Es", "Body Modified");
            webPageRepository.SaveOrUpdate(webPage);

            var webPageModified = webPageRepository.Get(webPage1.Id);
            Assert.AreEqual(webPageModified.Body.SingleString, "Body Modified");

            webPageRepository.Delete(webPageModified);
            Assert.AreEqual(webPageRepository.FindAll().Count(), allWebPages - 1);

        }

        
        [Test]
        public void CanAddAndRemoveRelatedContentFixture()
        {
            var webPage = webPageRepository.Get(webPage1.Id);

            var webPage2 = new WebPage { Code = "cod-02", Name = "WebPage2", Body = new CultureString("es-Es", "Body 2"), EntityType = webPageType1, Title = new CultureString("es-ES", "Página 1"), BodyBackup = new CultureString("es_ES", string.Empty), WorkflowStateDate = DateTime.Now};

            webPageRepository.SaveOrUpdate(webPage2);
            FlushAndEvict(webPage2);

            var webPage3 = new WebPage { Code = "cod-01", Name = "WebPage3", Body = new CultureString("es-Es", "Body 3"), EntityType = webPageType1, Title = new CultureString("es-ES", "Página 2"), BodyBackup = new CultureString("es_ES", string.Empty), WorkflowStateDate = DateTime.Now };

            webPageRepository.SaveOrUpdate(webPage3);
            FlushAndEvict(webPage3);

            var webPageRelation = new WebPageContentRelation { Area = WebPageArea.Highlights, Target = webPage2, Position= 1 };

            var webPageRelation1 = new WebPageContentRelation { Area = WebPageArea.Contents1, Target = webPage3, Position = 2 };

            webPage.AddRelatedContent(webPageRelation);

            webPageContentRelationRepository.SaveOrUpdate(webPageRelation);

            webPage.AddRelatedContent(webPageRelation1);
            webPageContentRelationRepository.SaveOrUpdate(webPageRelation1);

            webPageRepository.SaveOrUpdate(webPage);

            var resultMailing = webPageRepository.Get(webPage1.Id);

            Assert.AreEqual(2, resultMailing.RelatedContents.Count);

            Assert.Contains(webPage2, resultMailing.RelatedContents.ToList());
            Assert.Contains(webPage3, resultMailing.RelatedContents.ToList());
        }


        protected override void CreateTestData()
        {

            template = new Template
            {
                Entity = TemplateEntity.WebPage,
                Name = "Plantilla",
                Code = "tmp-02"
            };

            templateRepository.SaveOrUpdate(template);
            FlushAndEvict(template);

            webPageType1 = new WebPageType { Code = "WebPageType1", Name = new CultureString("es-ES", "FolderTypeParent"), Template = template};
            webPageTypeRepository.SaveOrUpdate(webPageType1);
            FlushAndEvict(webPageType1);


            webPage1 = new WebPage { Code = "WebPage-cod-03", Name = "Page1", Body = new CultureString("es-ES", "Body"), EntityType = webPageType1, Title = new CultureString("es-ES", "Página 3"), BodyBackup = new CultureString("es_ES", string.Empty), WorkflowStateDate = DateTime.Now };

            webPageRepository.SaveOrUpdate(webPage1);
            FlushAndEvict(webPage1);
        }
    }
}
