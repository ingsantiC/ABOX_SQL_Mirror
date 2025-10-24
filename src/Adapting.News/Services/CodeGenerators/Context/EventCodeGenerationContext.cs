namespace Adapting.News.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Domain;

    public class EventCodeGenerationContext : ICodeGenerationContext
    {
        public INewsService NewsService { get; set; }
        public Article Article { get; set; }

        public EventCodeGenerationContext(INewsService newsService, Article article)
        {
            this.NewsService = newsService;
            this.Article = article;
        }
    }
}
