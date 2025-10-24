namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Linq;
    using Common.Data;
    using Core.Contents;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class AclCacheHierarchiesRepositoriesFixture : CoreRepositoryFixtureBase
    {
        public IRepository<AclCacheHierarchy> AclCacheHierarchyRepository { get; set; }
        public IRepository<Contact> ContactRepository { get; set; }

        private Guid staticContentId { get; set; }

        protected override void Setup()
        {
            this.AclCacheHierarchyRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheHierarchy>>();
            this.ContactRepository = ServiceLocator.Current.GetInstance<IRepository<Contact>>();
        }

        [Test]
        public void CanGetAndDeleteAclCacheHierarchies()
        {
            var aclCacheHierarchies = AclCacheHierarchyRepository.FindAll();
            var numAclCacheHierarchies = aclCacheHierarchies.Count();
            Assert.Greater(numAclCacheHierarchies, 0);

            var aclCacheHierarchy = AclCacheHierarchyRepository.FindOne(x => x.Child.Id == staticContentId);
            
            AclCacheHierarchyRepository.Delete(aclCacheHierarchy);

            var aclCacheHierarchiesDeleted = AclCacheHierarchyRepository.FindAll();
            var numAclCacheHierarchiesDeleted = aclCacheHierarchiesDeleted.Count();

            Assert.Greater(numAclCacheHierarchies, numAclCacheHierarchiesDeleted);
        }

        protected override void CreateTestData()
        {

            var contact1 = new Contact
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Name = "Primer contacto",
                Code = "cont-01",
                Email = "prueba@prueba.com",
                FirstName = "Contacto",
                LastName = "Primero",
                BirthdayDate = DateTime.Now,
            };

            ContactRepository.SaveOrUpdate(contact1);
            FlushAndEvict(contact1);

            var contact2 = new Contact
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Name = "Segundo contacto",
                Code = "cont-02",
                Email = "prueba2@prueba.com",
                FirstName = "Contacto 2",
                LastName = "Segundo",
                BirthdayDate = DateTime.Now,
            };

            ContactRepository.SaveOrUpdate(contact2);
            FlushAndEvict(contact2);
            staticContentId = contact2.Id;

            var aclCacheHierarchy = new AclCacheHierarchy
                                        {
                                            Child = contact2,
                                            Parent = contact1
                                        };
            AclCacheHierarchyRepository.SaveOrUpdate(aclCacheHierarchy);
            FlushAndEvict(aclCacheHierarchy);

        }


    }
}
