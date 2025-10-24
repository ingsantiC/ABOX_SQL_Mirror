namespace Adapting.Network.Tests.Services
{
    using Adapting.Core.Contents;
    using Adapting.Network.Services;
    using Common.Data;
    using NUnit.Framework;

    [TestFixture]
    public class RepositoryServiceFixture : BaseTest
    {
        private IRepositoryService repositoryService;

        private IRepository<File> Repository { get; set; }

        [SetUp]
        public void Setup()
        {
            repositoryService = new RepositoryService(Repository);

            RegisterRepositories();
        }

        private void RegisterRepositories()
        {
            const string dataPath = "~/Data/{0}/";

            var dataRepository = new FileRepository(FileRepository.DataRepository, "~/Data/");
            repositoryService.AddRepository(dataRepository);

            //var documentsRepository = new FileRepository(Adapting.Document.DocumentModule.DocumentRepository, string.Format(dataPath, Adapting.Document.DocumentModule.DocumentRepository));
            //repositoryService.AddRepository(documentsRepository);

            var systemRepository = new FileRepository(NetworkModule.NetworkRepository, string.Format(dataPath, NetworkModule.NetworkRepository));
            repositoryService.AddRepository(systemRepository);

            var customFileRepository = new FileRepository(FileRepository.CustomFileRepository, string.Format(dataPath, NetworkModule.NetworkRepository + "/" + FileRepository.CustomFileRepository));
            repositoryService.AddRepository(customFileRepository);

            var tempRepository = new FileRepository(FileRepository.TempRepository, string.Format(dataPath, FileRepository.TempRepository));
            repositoryService.AddRepository(tempRepository);

            //var workflowRepository = new FileRepository(Repository.Workflow, string.Format(dataPath, Adapting.Document.DocumentModule.DocumentRepository + "/" + Repository.Workflow));
            //repositoryService.AddRepository(workflowRepository);
        }

        [Test]
        public void CanAddAndGetRepositories()
        {
            // Añadimos un nuevo repositorio a la colección de repositorios del service
            var fileRepository = new FileRepository("System", "Data/System/");            

            repositoryService.AddRepository(fileRepository);            

            // Obtenemos un repositorio a partir del nombre
            var fileRepositorySystem = repositoryService.GetRepository("System");

            Assert.IsNotNull(fileRepositorySystem);
        }

        [Test]
        public void CheckRepositoryPermissions()
        {
            //Assert.IsTrue(repositoryService.GetRepository(Adapting.Document.DocumentModule.DocumentRepository).CheckRepositoryPermissions());

            Assert.IsTrue(repositoryService.GetRepository(FileRepository.DataRepository).CheckRepositoryPermissions().Key);

            Assert.IsTrue(repositoryService.GetRepository(NetworkModule.NetworkRepository).CheckRepositoryPermissions().Key);

            Assert.IsTrue(repositoryService.GetRepository(FileRepository.CustomFileRepository).CheckRepositoryPermissions().Key);

            Assert.IsTrue(repositoryService.GetRepository(FileRepository.TempRepository).CheckRepositoryPermissions().Key);

            //Assert.IsTrue(repositoryService.GetRepository(Repository.Workflow).CheckRepositoryPermissions());                        
        }
    }
}