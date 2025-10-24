namespace Adapting.News
{
    using Core.Application;
    using Common.Attributes;

    [Module("News")]
    public class NewsModule : Module
    {
        public static string ModuleName = "News";

        public static string NewsRepository = "News";
        public static string ArticleImagesRepository = "ArticleImages";
        public static string WebPageBannersRepository = "Banners";
        public static string WebPageRepository = "WebPages";

        public override void Init()
        {
        }
    }
}
