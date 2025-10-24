namespace Adapting.News.Services.CodeGenerators.Context
{
    using Common.Interfaces;

    public class ArticleCodeGenerationContext : ICodeGenerationContext
    {
        public INewsService NewsService { get; set; }

        public ArticleCodeGenerationContext(INewsService newsService)
        {
            this.NewsService = newsService;
        }
    }
}
