namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    public class StaticContentCategoryRepositoryFixture : CoreRepositoryFixtureBase 
    {
        protected IRepository<StaticContentCategory> staticContentCategoryRepository;

        private Guid categoryId1;

        protected override void Setup()
        {
            staticContentCategoryRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContentCategory>>();
        }

        [Test]
        public void CanListWebCategory()
        {
            IList<StaticContentCategory> webPageCategories = this.staticContentCategoryRepository.FindAll().ToList();

            Assert.AreEqual(3, webPageCategories.Count);
        }

        [Test]
        public void CanUpdateWebCategory()
        {
            var webCategory = staticContentCategoryRepository.Get(categoryId1);

            webCategory.Title = new CultureString("es", "Nuevo nombre");

            var webCategoryModified = staticContentCategoryRepository.SaveOrUpdate(webCategory);

            Assert.AreEqual(webCategoryModified.Title.SingleString, "Nuevo nombre");
        }

        protected override void CreateTestData()
        {
            var rootWebCategory = new StaticContentCategory { Code = "rootCategory", Title = new CultureString("es-ES", "Categoría 1"), Description = new CultureString("es-Es"), Parent = null, Entity = "Category"};

            staticContentCategoryRepository.SaveOrUpdate(rootWebCategory);
            FlushAndEvict(rootWebCategory);

            var webCategory = new StaticContentCategory { Code = "category1", Title = new CultureString("es-ES", "Categoría 1"), Description = new CultureString("es-Es"), Parent = rootWebCategory, Entity = "Category" };

            var webCategory2 = new StaticContentCategory { Code = "category2", Title = new CultureString("es-ES", "Categoría 2"), Description = new CultureString("es-Es"), Parent = rootWebCategory, Entity = "Category" };

            rootWebCategory.Children.Add(webCategory);
            rootWebCategory.Children.Add(webCategory);


            staticContentCategoryRepository.SaveOrUpdate(webCategory);
            FlushAndEvict(webCategory);
            categoryId1 = webCategory.Id;

            staticContentCategoryRepository.SaveOrUpdate(webCategory2);
            FlushAndEvict(webCategory2);

           
        }
    }
}
