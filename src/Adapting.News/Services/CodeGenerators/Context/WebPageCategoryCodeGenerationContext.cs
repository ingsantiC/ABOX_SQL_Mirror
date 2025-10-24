namespace Adapting.News.Services.CodeGenerators.Context
{
    using Common.Interfaces;

    public class WebPageCategoryCodeGenerationContext : ICodeGenerationContext
    {
        public IWebManagerService WebManagerService { get; set; }

        public WebPageCategoryCodeGenerationContext(IWebManagerService webManagerService)
        {
            this.WebManagerService = webManagerService;
        }
    }
}
