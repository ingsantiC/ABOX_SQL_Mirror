namespace Adapting.Core.Contexts.CodeGenerators
{
    using Common.Interfaces;
    using Contents;

    public class DownloadsCodeGenerationContext : ICodeGenerationContext
    {
        public IFileService FileService { get; set; }
        
        public DownloadsCodeGenerationContext(IFileService fileService)
        {
            this.FileService = fileService;
        }
    }
}
