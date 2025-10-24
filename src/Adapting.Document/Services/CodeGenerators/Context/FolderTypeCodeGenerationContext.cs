namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Adapting.Common.Interfaces;
    using Adapting.Document.Domain;

    public class FolderTypeCodeGenerationContext : ICodeGenerationContext
    {
        public FolderType ParentFolderType { get; set; }

        public FolderTypeCodeGenerationContext(FolderType folderType)
        {
            this.ParentFolderType = folderType;
        }
    }
}
