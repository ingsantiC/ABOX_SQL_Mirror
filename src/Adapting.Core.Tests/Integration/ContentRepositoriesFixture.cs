namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Data;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class ContentRepositoriesFixture : CoreRepositoryFixtureBase
    {
        private Guid id1, id2, id3, fileId1;

        private IRepository<StaticContent> staticContentRepository;
        private IRepository<ContentPermission> staticPermissionRepository;
        private IRepository<Role> roleRepository;
        private IRepository<ContentRelation> contentRelationRepository;        

        private IRepository<File> fileRepository;

        [Test]
        public void TestStaticContentHierachy()
        {
            IList<StaticContent> staticContents = this.staticContentRepository.FindAll().ToList();

            StaticContent staticContent1 = this.staticContentRepository.Get(this.id1);
            StaticContent staticContent2 = this.staticContentRepository.Get(this.id2);
            StaticContent staticContent3 = this.staticContentRepository.Get(this.id3);

            Assert.AreEqual(staticContent1, staticContent2.Parent);

            Assert.That(staticContents.Count, Is.GreaterThan(0));

            Assert.AreEqual("ayuda", staticContent3.Reference.ToLower());
            Assert.AreEqual("ayuda", staticContent3.Name.ToLower());
        }

        [Test]
        public void TestCanSaveGetUpdateAndDeleteFiles()
        {
            // Get
            var file = this.staticContentRepository.Get(this.fileId1) as File;

            Assert.That(file, Is.Not.Null);
            Assert.AreEqual(file.Name, "Nombre original");

            // Update
            string oldName = file.Name;
            file.Name = "Nombre modificado";
            this.staticContentRepository.SaveOrUpdate(file);
            Assert.AreNotEqual(file.Name, oldName);

            // Delete (borramos dependencias con StaticPermissions)
            Assert.AreEqual(4, this.staticContentRepository.FindAll().ToList().Count);

            foreach (var staticPermission in this.staticPermissionRepository.FindAll().Where(x => x.StaticContent == file))
            {
                this.staticPermissionRepository.Delete(staticPermission);
            }

            this.staticContentRepository.Delete(file);
            FlushAndEvict(file);

            Assert.AreEqual(3, this.staticContentRepository.FindAll().ToList().Count);
        }

        [Test]
        public void TestCanSaveAndGetStaticPermissionRepository()
        {
            IList<ContentPermission> staticPermissions = this.staticPermissionRepository.FindAll().ToList();

            Assert.Greater(staticPermissions.Count, 0);

            var sp = this.staticPermissionRepository.Get(staticPermissions[0].Id);

            Assert.IsNotNull(sp.StaticContent);
            
            Assert.AreEqual("Nombre original", sp.StaticContent.Name);

            Assert.IsNotNull(sp.Role);
        }

        [Test]
        public void CanSaveAndGetContentRelations()
        {
            var content1 = new File {Code = "1", Name = "File1", MimeType = FieldType.String, RepositoryName = "Temp"};
            var content2 = new File {Code = "2", Name = "File2", MimeType = FieldType.String, RepositoryName = "Temp"};
            var content3 = new File {Code = "3", Name = "File3", MimeType = FieldType.String, RepositoryName = "Temp"};

            fileRepository.SaveOrUpdate(content1);
            fileRepository.SaveOrUpdate(content2);
            fileRepository.SaveOrUpdate(content3);

            FlushAndEvict(content1);
            FlushAndEvict(content2);
            FlushAndEvict(content3);

            var relation1 = new ContentRelation {Source = content1, Target = content2};
            var relation2 = new ContentRelation { Source = content2, Target = content1 };
            var relation3 = new ContentRelation { Source = content1, Target = content3 };

            contentRelationRepository.SaveOrUpdate(relation1);
            contentRelationRepository.SaveOrUpdate(relation2);
            contentRelationRepository.SaveOrUpdate(relation3);

            FlushAndEvict(relation1);
            FlushAndEvict(relation2);
            FlushAndEvict(relation3);

            var contentRelations = this.contentRelationRepository.FindAll().ToList();

            Assert.AreEqual(3, contentRelations.Count());
        }

        protected override void CreateTestData()
        {
            this.SetupRepositories();

            var staticContent1 = new File
                                     {
                                         Code = "sc1",
                                         Name = "File1",
                                         MimeType = "",
                                         DateCreated = DateTime.Now,
                                         DateModified = DateTime.Now,
                                         Description = "Descripción 1",
                                         RepositoryName = "Temp"
                                     };

            var staticContent2 = new File
                                     {
                                         Code = "sc2",
                                         Name = "File2",
                                         MimeType = "",
                                         DateCreated = DateTime.Now,
                                         DateModified = DateTime.Now,
                                         Description = "Descripción 2",
                                         RepositoryName = "Temp"
                                     };
            
            staticContent1.AddChildren(staticContent2);

            this.fileRepository.SaveOrUpdate(staticContent1);

            var staticContent3 = new File
                                     {
                                         Code = "sc3",
                                         Name = "Ayuda",
                                         MimeType = "",
                                         DateCreated = DateTime.Now,
                                         DateModified = DateTime.Now,
                                         Description = "Descripción 1",
                                         RepositoryName = "Temp"
                                     };

            this.fileRepository.SaveOrUpdate(staticContent2);
            this.fileRepository.SaveOrUpdate(staticContent3);

            FlushAndEvict(staticContent1);
            FlushAndEvict(staticContent2);
            FlushAndEvict(staticContent3);

            var file1 = new File
                            {
                                Code = "file1",
                                Name = "Nombre original",
                                Size = 1234567,
                                MimeType = System.Net.Mime.MediaTypeNames.Text.Plain,
                                Description = "Descripción 1",
                                RepositoryName = "Temp"
                            };
            this.fileRepository.SaveOrUpdate(file1);
            
            FlushAndEvict(file1);

            var role1 = new Role { Code = "role1", Name = "role1", Hidden = true, };

            this.roleRepository.SaveOrUpdate(role1);

            FlushAndEvict(role1);

            var sp = new ContentPermission
                                      {
                                         ViewPermission= true,
                                          StaticContent = file1,
                                          Role = role1
                                      };

            this.staticPermissionRepository.SaveOrUpdate(sp);

            FlushAndEvict(sp);

            this.id1 = staticContent1.Id;
            this.id2 = staticContent2.Id;
            this.id3 = staticContent3.Id;
            this.fileId1 = file1.Id;
        }

        private void SetupRepositories()
        {
            this.staticContentRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContent>>();
            this.staticPermissionRepository = ServiceLocator.Current.GetInstance<IRepository<ContentPermission>>();
            this.roleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
            this.contentRelationRepository = ServiceLocator.Current.GetInstance<IRepository<ContentRelation>>();

            this.fileRepository = ServiceLocator.Current.GetInstance<IRepository<File>>();
        }
    }
}