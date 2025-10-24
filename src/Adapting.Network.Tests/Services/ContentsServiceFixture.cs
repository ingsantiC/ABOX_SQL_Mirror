namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Data;
    using Common.Data;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Adapting.Core.Membership;

    [TestFixture]
    public class ContentsServiceFixture : BaseTest
    {
        private MockRepository mocks;

        private IContentRepository<StaticContent> staticContentRepository;
        private IRepository<ContentPermission> staticPermissionRepository;
        private IContentRepository<File> fileRepository;
        private IRepository<ContentRelation> contentRelationRepository;
        private IRepository<RelationType> contentRelationTypeRepository;
        private IRepository<RelationTypeGroup> contentRelationTypeGroupRepository;
        private IRepository<StaticContentLog> staticContentLogRepository;
        private IRepository<Role> roleRepository;
        private IRepository<Comment> commentRepository; 

        private IRepositoryService repositoryService;
        private IContentService service;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            staticContentRepository = mocks.StrictMock<IContentRepository<StaticContent>>();
            staticPermissionRepository = mocks.StrictMock<IRepository<ContentPermission>>();
            fileRepository = mocks.StrictMock<IContentRepository<File>>();
            contentRelationRepository = mocks.StrictMock<IRepository<ContentRelation>>();
            contentRelationTypeRepository = mocks.StrictMock<IRepository<RelationType>>();
            contentRelationTypeGroupRepository = mocks.StrictMock<IRepository<RelationTypeGroup>>();
            staticContentLogRepository = mocks.StrictMock<IRepository<StaticContentLog>>();
            repositoryService = mocks.StrictMock<IRepositoryService>();
            roleRepository = mocks.DynamicMock<IRepository<Role>>();
            commentRepository = mocks.DynamicMock<IRepository<Comment>>();

            service = new ContentService(staticContentRepository, staticPermissionRepository, fileRepository, contentRelationRepository, contentRelationTypeRepository, contentRelationTypeGroupRepository, staticContentLogRepository, repositoryService, roleRepository,commentRepository);
        }


        [Test]
        public void CanFindContentsTest()
        {
            IList<StaticContent> expectedStaticContents = new List<StaticContent>();

            expectedStaticContents.Add(new TestContent());
            expectedStaticContents.Add(new TestContent());

            using (mocks.Record())
            {
                SetupResult.For(staticContentRepository.FindAll()).Return(expectedStaticContents.AsQueryable());
                Expect.Call(staticContentRepository.Get(new Guid())).IgnoreArguments().Return(expectedStaticContents[0]);
            }

            using (mocks.Playback())
            {
                var contents2 = service.FindAllContents();
                IContent content2 = service.GetContent(new Guid());

                Assert.That(contents2, Has.Member(content2));
                Assert.That(content2, Is.Not.Null);
                Assert.That(content2 as StaticContent, Is.Not.Null);
            }
        }

        [Test]
        public void CanSaveAndGetStaticContentsTest()
        {
            StaticContent expectedContent = new TestContent();

            using (mocks.Record())
            {
                Expect.Call(staticContentRepository.Get(Guid.Empty)).Return(expectedContent);
                Expect.Call(staticContentRepository.SaveOrUpdate(expectedContent)).Return(expectedContent);
            }

            using (mocks.Playback())
            {
                var staticContent = service.SaveContent(expectedContent);
                var staticContent1 = service.GetContent(staticContent.Id);

                Assert.AreEqual(expectedContent, staticContent1);
                Assert.That(staticContent1, Is.Not.Null);
                Assert.That(staticContent1, Is.InstanceOf(typeof(StaticContent)));
            }
        }

        [Test]
        public void CanDeleteStaticContentWithRelations()
        {
            // Data
            var content1 = new File { Name = "content1", MimeType = "text/plain" };
            var content2 = new File { Name = "content2", MimeType = "text/plain" };
            var content3 = new File { Name = "content3", MimeType = "text/plain" };

            var relation1 = new ContentRelation { Source = content1, Target = content2 };
            var relation2 = new ContentRelation { Source = content1, Target = content3 };
            var relation3 = new ContentRelation { Source = content2, Target = content1 };
            var contentRelations = new List<ContentRelation> { relation1, relation2, relation3 };

            using (mocks.Record())
            {
                Expect.Call(contentRelationRepository.FindAll()).Return(contentRelations.AsQueryable());
                Expect.Call(() => contentRelationRepository.Delete(relation1));
                Expect.Call(() => contentRelationRepository.Delete(relation2));
                Expect.Call(() => contentRelationRepository.Delete(relation3));
            }

            using (mocks.Playback())
            {
                service.DeleteAllContentRelations(content1);
            }
        }

        [TearDown]
        public void Teardown()
        {
            mocks.VerifyAll();
        }

        private class TestContent : StaticContent
        {
            public override string Reference
            {
                get { return "staticcontent"; }
            }
        }
    }
}
