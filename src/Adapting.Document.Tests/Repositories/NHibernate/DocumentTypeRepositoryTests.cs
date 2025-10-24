namespace Adapting.Document.Tests.Repositories.NHibernate
{
    using System;
    using Common.Culture;
    using Common.Data;
    using Core.TestHelpers;
    using Document.Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class DocumentTypeRepositoryTests : RepositoryFixtureBase
    {
        private IRepository<DocumentType> documentTypeRepository;

        protected override void Setup()
        {
            documentTypeRepository = ServiceLocator.Current.GetInstance<IRepository<DocumentType>>();
        }

        /// <summary>
        /// Este test está para comprobar que el mapping es correcto. Si se pone un .Fetch.Join en los children
        /// este método dará un error que no debería.
        /// </summary>
        [Test]
        public void FindOne_WithExisting_FindsOnlyOne()
        {
            var parent = documentTypeRepository.FindOne(x => x.Code == "T01");

            Assert.That(parent.Code == "T01");
            Assert.That(parent.Id != Guid.Empty);
        }

        protected override void CreateTestData()
        {
            var parentType = new DocumentType
                                 {
                                     Code = "T01",
                                     Name = new CultureString("es-ES", "Tipo padre")
                                 };

            var childType1 = new DocumentType
                                {
                                    Code = "T01.01",
                                    Name = new CultureString("es-ES", "Tipo hijo 1")
                                };

            var childType2 = new DocumentType
                                   {
                                       Code = "T01.02",
                                       Name = new CultureString("es-ES", "Tipo hijo 2")
                                   };

            parentType.AddChildren(childType2);
            parentType.AddChildren(childType1);

            documentTypeRepository.SaveOrUpdate(parentType);
            documentTypeRepository.SaveOrUpdate(childType1);
            documentTypeRepository.SaveOrUpdate(childType2);
        }

        protected override void Cleanup()
        {
            var types = documentTypeRepository.FindAll();

            foreach (var documentType in types)
            {
                documentTypeRepository.Delete(documentType);
            }
        }
    }
}
