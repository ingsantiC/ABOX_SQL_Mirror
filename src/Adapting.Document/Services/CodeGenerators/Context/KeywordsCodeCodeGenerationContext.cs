namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Domain;

    public class KeywordsCodeCodeGenerationContext : ICodeGenerationContext
    {
        public IDocumentService DocumentService { get; set; }
        public KeywordsCodeCodeGenerationContext(IDocumentService documentService)
        {
            this.DocumentService = documentService;
        }
    }
}
