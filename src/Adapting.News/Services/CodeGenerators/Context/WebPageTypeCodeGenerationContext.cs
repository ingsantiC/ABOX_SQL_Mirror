namespace Adapting.News.Services.CodeGenerators.Context
{
    using Adapting.Common.Interfaces;

    public class WebPageTypeCodeGenerationContext : ICodeGenerationContext
    {
         public IWebManagerService WebManagerService { get; set; }

         public WebPageTypeCodeGenerationContext(IWebManagerService webManagerService)
        {
            this.WebManagerService = webManagerService;
        }
    }
}
