namespace Adapting.News.Registrars
{
    using Common.Attributes;
    using Common.Configuration;
    using Common.Providers;

    [Registrar]
    public class FileRepositoryRegistrar : IRegistrar
    {
        public void Register()
        {
            FileRepositoryRegistry.AddRepository(NewsModule.NewsRepository, NewsModule.NewsRepository);
            FileRepositoryRegistry.AddRepository(NewsModule.ArticleImagesRepository, NewsModule.NewsRepository + "\\" + NewsModule.ArticleImagesRepository);
            FileRepositoryRegistry.AddRepository(NewsModule.WebPageRepository, NewsModule.NewsRepository + "\\" + NewsModule.WebPageRepository);
            FileRepositoryRegistry.AddRepository(NewsModule.WebPageBannersRepository, NewsModule.NewsRepository + "\\" + NewsModule.WebPageRepository + "\\" + NewsModule.WebPageBannersRepository);
        }
    }
}
