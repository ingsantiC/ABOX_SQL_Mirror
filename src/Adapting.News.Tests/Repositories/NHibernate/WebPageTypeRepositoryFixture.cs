namespace Adapting.News.Tests.Repositories.NHibernate
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Culture;
    using Adapting.Common.Data;
    using Adapting.Core.TestHelpers;
    using Adapting.News.Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    public class WebPageTypeRepositoryFixture : RepositoryFixtureBase
    {
        protected IRepository<WebPageType> webPageTypeRepository;

        private Guid webPageTypeId1;

        protected override void Setup()
        {
            webPageTypeRepository = ServiceLocator.Current.GetInstance<IRepository<WebPageType>>();
        }


        [Test]
        public void CanListArticleType()
        {
            IList<WebPageType> webPageTypes = this.webPageTypeRepository.FindAll().ToList();

            Assert.AreEqual(3, webPageTypes.Count);

            var parentFolderType = this.webPageTypeRepository.FindAll().Where(x => x.Parent == null).ToList()[0];
            Assert.AreEqual(2, parentFolderType.Children.Count);
            Assert.AreEqual(parentFolderType.Name, parentFolderType.Children[0].Parent.Name);
        }

        [Test]
        public void CanUpdateArticleType()
        {
            var type1 = webPageTypeRepository.Get(webPageTypeId1);

            type1.Name = new CultureString("es", "Nuevo nombre");

            var typemModified = webPageTypeRepository.SaveOrUpdate(type1);

            Assert.AreEqual(typemModified.Name.SingleString, "Nuevo nombre");
        }

        protected override void CreateTestData()
        {
            var webPageParent = new WebPageType { Code = "FolderTypeParent", Name = new CultureString("es-ES", "FolderTypeParent") };

            var webPage1 = new WebPageType { Code = "Type1", Name = new CultureString("es-ES", "Empresa"), Parent = webPageParent };

            var webPage2 = new WebPageType { Code = "Type2", Name = new CultureString("es-ES", "Departamento"), Parent = webPageParent };

            webPageParent.Children.Add(webPage1);
            webPageParent.Children.Add(webPage2);


            webPageTypeRepository.SaveOrUpdate(webPage1);
            FlushAndEvict(webPage1);
            webPageTypeId1 = webPage1.Id;

            webPageTypeRepository.SaveOrUpdate(webPage2);
            FlushAndEvict(webPage2);

            webPageTypeRepository.SaveOrUpdate(webPageParent);
            FlushAndEvict(webPageParent);
        }
    }
}

