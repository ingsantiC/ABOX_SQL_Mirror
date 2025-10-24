namespace Adapting.News.Services.CodeGenerators.Context
{
    using Common.Interfaces;

    public class CategoryCodeGenerationContext : ICodeGenerationContext
    {
        public INewsService NewsService { get; set; }

        public CategoryCodeGenerationContext(INewsService newsService)
        {
            this.NewsService = newsService;
        }
    }
}
