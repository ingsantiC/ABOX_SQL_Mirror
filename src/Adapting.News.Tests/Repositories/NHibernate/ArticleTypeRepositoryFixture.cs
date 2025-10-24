namespace Adapting.News.Tests.Repositories.NHibernate
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.TestHelpers;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [TestFixture]
    public class ArticleTypeRepositoryFixture : RepositoryFixtureBase
    {
        protected IRepository<ArticleType> articleTypeRepository;

        private Guid articleTypeId1;

        protected override void Setup()
        {
            articleTypeRepository = ServiceLocator.Current.GetInstance<IRepository<ArticleType>>();
        }


        [Test]
        public void CanListArticleType()
        {
            IList<ArticleType> articleTypes = this.articleTypeRepository.FindAll().ToList();

            Assert.AreEqual(3, articleTypes.Count);

            var parentArticleType = this.articleTypeRepository.FindAll().Where(x => x.Parent == null).ToList()[0];
            Assert.AreEqual(2, parentArticleType.Children.Count);
            Assert.AreEqual(parentArticleType.Name, parentArticleType.Children[0].Parent.Name);
        }

        [Test]
        public void CanUpdateArticleType()
        {
            var type1 = articleTypeRepository.Get(articleTypeId1);

            type1.Name= new CultureString("es","Nuevo nombre");

            var typemModified = articleTypeRepository.SaveOrUpdate(type1);

            Assert.AreEqual("Nuevo nombre", typemModified.Name.SingleString);
        }

        protected override void CreateTestData()
        {
            var articleTypeParent = new ArticleType { Code = "ArticleTypeParent", Name = new CultureString("es-ES", "ArticleTypeParent") };
           
            var articleType1 = new ArticleType { Code = "Type1", Name = new CultureString("es-ES", "Empresa"), Parent = articleTypeParent };
           
            var articleType2 = new ArticleType { Code = "Type2", Name = new CultureString("es-ES", "Departamento"), Parent = articleTypeParent };

            articleTypeParent.Children.Add(articleType1);
            articleTypeParent.Children.Add(articleType2);

           
            articleTypeRepository.SaveOrUpdate(articleType1);
            FlushAndEvict(articleType1);
            articleTypeId1 = articleType1.Id;

            articleTypeRepository.SaveOrUpdate(articleType2);
            FlushAndEvict(articleType2);
           
            articleTypeRepository.SaveOrUpdate(articleTypeParent);
            FlushAndEvict(articleTypeParent);
        }
    }
}
