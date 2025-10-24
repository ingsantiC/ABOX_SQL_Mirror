namespace Adapting.News.Services.CodeGenerators.Context
{
    using Common.Interfaces;

    public class ArticleTypeCodeGenerationContext : ICodeGenerationContext
    {
        public INewsService NewsService { get; set; }

        public ArticleTypeCodeGenerationContext(INewsService newsService)
        {
            this.NewsService = newsService;
        }
    }
}
