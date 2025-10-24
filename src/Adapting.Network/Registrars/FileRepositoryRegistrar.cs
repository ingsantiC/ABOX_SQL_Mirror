namespace Adapting.Network.Registrars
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
            FileRepositoryRegistry.AddRepository(FileRepository.DataRepository, "");
            FileRepositoryRegistry.AddRepository(NetworkModule.NetworkRepository, NetworkModule.NetworkRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.UserPhotoRepository, NetworkModule.NetworkRepository + "\\" + NetworkModule.UserPhotoRepository);
            FileRepositoryRegistry.AddRepository(FileRepository.ImageTypeRepository, NetworkModule.NetworkRepository + "\\" + FileRepository.ImageTypeRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.WorkflowImagesRepository, NetworkModule.NetworkRepository + "\\" + NetworkModule.WorkflowImagesRepository);
            FileRepositoryRegistry.AddRepository(FileRepository.CustomFileRepository, NetworkModule.NetworkRepository + "\\" + FileRepository.CustomFileRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.SiteViewLogoRepository, NetworkModule.NetworkRepository + "\\" + NetworkModule.SiteViewLogoRepository);
            FileRepositoryRegistry.AddRepository(FileRepository.TempRepository, FileRepository.TempRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.WorkflowRepository, NetworkModule.WorkflowRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.FormActionRepository, NetworkModule.FormActionRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.TemplateRepository, NetworkModule.TemplateRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.DownloadsRepository, NetworkModule.NetworkRepository + "\\" + NetworkModule.DownloadsRepository);
            FileRepositoryRegistry.AddRepository(NetworkModule.FormPhotosRepository, NetworkModule.FormPhotosRepository);
            FileRepositoryRegistry.AddRepository(FileRepository.RecordRepository, NetworkModule.NetworkRepository + "\\" + FileRepository.RecordRepository);
            FileRepositoryRegistry.AddRepository(FileRepository.CoverCaseFolderRepository, NetworkModule.NetworkRepository + "\\" + FileRepository.CoverCaseFolderRepository);
            FileRepositoryRegistry.AddRepository(FileRepository.ImportRepository, NetworkModule.NetworkRepository + "\\" + FileRepository.ImportRepository);
        }
    }
}
