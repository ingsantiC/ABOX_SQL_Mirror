namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    public class StaticContentCategoryRepositoriesFixture : CoreRepositoryFixtureBase
    {
        private IRepository<StaticContentCategory> staticContentCategoryRepository;

        private Guid id1;

        protected override void Setup()
        {
            staticContentCategoryRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContentCategory>>();
        }


        [Test]
        public void CanGetUpdateAndDeleteStaticContentCategories()
        {
            const string expectedTitle = "titulo de la categoria 1 modificado";

            var contacts = staticContentCategoryRepository.FindAll();
            var numContacts = contacts.Count();
            Assert.Greater(numContacts, 0);

            var category = staticContentCategoryRepository.FindOne(x => x.Code == "filecategory1");

            category.Title = new CultureString("es", expectedTitle);

            staticContentCategoryRepository.SaveOrUpdate(category);

            var modifiedCategory = staticContentCategoryRepository.Get(id1);

            Assert.AreEqual(expectedTitle, modifiedCategory.Title.SingleString);

            staticContentCategoryRepository.Delete(modifiedCategory);
            Assert.Greater(numContacts, staticContentCategoryRepository.FindAll().Count());
        }
        
        protected override void CreateTestData()
        {
            var category = new StaticContentCategory
                                   {
                                       DateCreated = DateTime.Now,
                                       DateModified = DateTime.Now,        
                                       Code = "filecategory1",
                                       Title = new CultureString("es", "Categoria de descargables"),
                                       Description = new CultureString("es", "Categoria de descargables de tests"),
                                       Entity = "Category"
                                   };

            this.staticContentCategoryRepository.SaveOrUpdate(category);
            this.FlushAndEvict(category);
            id1 = category.Id;
        }
    }
}
