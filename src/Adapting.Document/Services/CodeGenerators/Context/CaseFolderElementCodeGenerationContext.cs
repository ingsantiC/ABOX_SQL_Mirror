namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Domain;

    public class CaseFolderElementCodeGenerationContext : ICodeGenerationContext
    {
        public CaseFolderType CaseFolderType { get; set; }

        public CaseFolderElementCodeGenerationContext(CaseFolderType caseFolderType) 
        {
            this.CaseFolderType = caseFolderType;
        }
        
    }
}
