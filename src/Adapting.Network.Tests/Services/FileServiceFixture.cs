namespace Adapting.Network.Tests.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Contents;
    using Adapting.Core.Data;
    using Adapting.Core.TestHelpers;
    using NUnit.Framework;
    using Network.Services;
    using Rhino.Mocks;

    [TestFixture]
    public class FileServiceFixture : ComplexTestBase
    {
        private MockRepository mock;

        private IContentRepository<DownloadFile> downloadFileRepository;

        private IContentRepository<StaticContentCategory> staticContentCategoryRepository; 

        private IFileService fileService;

        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();

            downloadFileRepository = mock.StrictMock<IContentRepository<DownloadFile>>();
            staticContentCategoryRepository = mock.StrictMock<IContentRepository<StaticContentCategory>>();

            fileService = new FileService(staticContentCategoryRepository, downloadFileRepository);
        }

        [Test]
        public void FindAllDownloadsByCategory_Category1_TwoDownloables()
        {
            var category1 = new FileCategory {Code = "category1"};
            var category2 = new FileCategory {Code = "category2"};

            var download1 = new DownloadFile { Code = "download1", Parent = category1};
            var download2 = new DownloadFile { Code = "download2", Parent = category1 };
            var download3 = new DownloadFile { Code = "download2", Parent = category2 };
            
            var allDownloads = new List<DownloadFile> {download1, download2, download3};

            var expectedDownloads = new List<DownloadFile>();

            using (mock.Record())
            {
                Expect.Call(downloadFileRepository.FindAll()).Return(allDownloads.AsQueryable());
            }
            using (mock.Playback())
            {
                 expectedDownloads = fileService.FindAllDownloadsByCategory(category1).ToList();                
            }

            Assert.Contains(download1, expectedDownloads);
            Assert.Contains(download2, expectedDownloads);
            Assert.IsFalse(expectedDownloads.Contains(download3));
        }
    }
}
