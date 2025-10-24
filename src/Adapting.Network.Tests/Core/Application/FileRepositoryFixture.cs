namespace Adapting.Network.Tests.Core.Application
{
    using System.Xml;
    using Adapting.Core.Contents;
    using Network.Services;
    using Common.Data;
    using NUnit.Framework;
    using File=System.IO.File;

    [TestFixture]
    public class FileRepositoryFixture : BaseTest
    {
        private IRepositoryService repositoryService;

        private IRepository<Adapting.Core.Contents.File> FileRepository { get; set; }

        [SetUp]
        public void Setup()
        {
            repositoryService = new RepositoryService(FileRepository);
        }

        [Test]
        public void CanSaveAndGetContent()
        {
            // Creamos un repositorio
            var fileRepository = new FileRepository(NetworkModule.NetworkRepository, "Data/Core/");

            repositoryService.AddRepository(fileRepository);

            // Guardamos un fichero existente en el repositorio
            var stream = File.OpenRead("Castle.Core.xml");

            fileRepository.SaveContent(stream, "Castle.Core.xml", "level1");

            Assert.IsTrue(File.Exists(fileRepository.RootPath + "level1/Castle.Core.xml"));

            // Obtenemos el fichero del repositorio
            var doc = new XmlDocument();

            doc.Load(fileRepository.GetContent("level1/Castle.Core.xml"));

            XmlNode node = doc.SelectSingleNode("doc/assembly/name");

            Assert.AreEqual(node.InnerText, "Castle.Core");
        }
    }
}