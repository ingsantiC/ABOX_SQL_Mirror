namespace Adapting.Document.Registrars
{
    using Common.Attributes;
    using Common.Configuration;
    using Common.Providers;
    using Core.Contents;

    [Registrar]
    public class FileRepositoryRegistrar : IRegistrar
    {
        public void Register()
        {
            FileRepositoryRegistry.AddRepository(DocumentModule.DocumentRepository, DocumentModule.DocumentRepository, FileRepository.FolderStructByDate);
            FileRepositoryRegistry.AddRepository(DocumentModule.CertRepository, DocumentModule.CertRepository);
        }
    }
}
