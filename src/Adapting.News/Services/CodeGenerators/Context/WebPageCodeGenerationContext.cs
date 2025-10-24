namespace Adapting.News.Services.CodeGenerators.Context
{
    using Common.Interfaces;

    public class WebPageCodeGenerationContext: ICodeGenerationContext
    {
         public IWebManagerService WebManagerService { get; set; }

         public WebPageCodeGenerationContext(IWebManagerService webManagerService)
        {
            this.WebManagerService = webManagerService;
        }
    }
}
