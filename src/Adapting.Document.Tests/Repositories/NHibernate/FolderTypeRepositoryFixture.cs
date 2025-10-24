namespace Adapting.Document.Tests.Repositories.NHibernate
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Common.Data;
    using Core.TestHelpers;
    using Document.Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    public class FolderTypeRepositoryFixture : RepositoryFixtureBase
    {
        protected IRepository<FolderType> folderTypeRepository;

        private Guid articleTypeId1;

        protected override void Setup()
        {
            folderTypeRepository = ServiceLocator.Current.GetInstance<IRepository<FolderType>>();
        }


        [Test]
        public void CanListArticleType()
        {
            IList<FolderType> folderTypes = this.folderTypeRepository.FindAll().ToList();

            Assert.AreEqual(3, folderTypes.Count);

            var parentFolderType = this.folderTypeRepository.FindAll().Where(x => x.Parent == null).ToList()[0];
            Assert.AreEqual(2, parentFolderType.Children.Count);
            Assert.AreEqual(parentFolderType.Name, parentFolderType.Children[0].Parent.Name);
        }

        [Test]
        public void CanUpdateArticleType()
        {
            var type1 = folderTypeRepository.Get(articleTypeId1);

            type1.Name= new CultureString("es","Nuevo nombre");

            var typemModified = folderTypeRepository.SaveOrUpdate(type1);

            Assert.AreEqual(typemModified.Name.SingleString, "Nuevo nombre");
        }

        protected override void CreateTestData()
        {
            var folderTypeParent = new FolderType { Code = "FolderTypeParent", Name = new CultureString("es-ES", "FolderTypeParent") };
           
            var folderType1 = new FolderType { Code = "Type1", Name = new CultureString("es-ES", "Empresa"), Parent = folderTypeParent };
           
            var folderType2 = new FolderType { Code = "Type2", Name = new CultureString("es-ES", "Departamento"), Parent = folderTypeParent };

            folderTypeParent.Children.Add(folderType1);
            folderTypeParent.Children.Add(folderType2);

           
            folderTypeRepository.SaveOrUpdate(folderType1);
            FlushAndEvict(folderType1);
            articleTypeId1 = folderType1.Id;

            folderTypeRepository.SaveOrUpdate(folderType2);
            FlushAndEvict(folderType2);
           
            folderTypeRepository.SaveOrUpdate(folderTypeParent);
            FlushAndEvict(folderTypeParent);
        }
    }
}
