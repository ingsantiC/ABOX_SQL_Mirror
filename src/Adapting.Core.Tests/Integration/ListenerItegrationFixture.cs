namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Linq;
    using Common.Data;
    using Core.Contents;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class ListenerIntegrationFixture : CoreRepositoryFixtureBase
    {
        private IRepository<File> fileRepository;

        [Test]
        public void GetFile()
        {
            var files = fileRepository.FindAll().ToList();

            Assert.That(files.Count, Is.EqualTo(1));
            Assert.That(files[0].Id != Guid.Empty);
        }

        [Test]
        public void UpdateFile()
        {
            var file = (from f in fileRepository.FindAll() select f).First();

            file.Name = "File1_1";

            this.fileRepository.SaveOrUpdate(file);

            Assert.That(file.Id != Guid.Empty);
        }


        protected override void CreateTestData()
        {
            this.fileRepository = ServiceLocator.Current.GetInstance<IRepository<File>>();

            var file = new File()
                           {
                               Name = "File1",
                               MimeType = "",
                               DateCreated = DateTime.Now,
                               DateModified = DateTime.Now,
                               Code = "file1",
                               Description = "Descripción 1",
                               RepositoryName = "Temp"
                           };

            fileRepository.SaveOrUpdate(file);

            FlushAndEvict(file);
        }
    }

}