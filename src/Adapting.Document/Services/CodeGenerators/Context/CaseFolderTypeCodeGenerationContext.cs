namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Domain;

    public class CaseFolderTypeCodeGenerationContext : ICodeGenerationContext
    {
        public CaseFolderType ParentCaseFolderType { get; set; }

        public CaseFolderTypeCodeGenerationContext(CaseFolderType caseFolderType)
        {
            this.ParentCaseFolderType = caseFolderType;
        }
    }
}
