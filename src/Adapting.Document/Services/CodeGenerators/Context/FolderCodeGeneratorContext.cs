namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Domain;

    public class FolderCodeGenerationContext : ICodeGenerationContext
    {
        public Folder ParentFolder { get; set; }
        /// <summary>
        /// variable para generador de codigos(indica que consecutivo va a usar)
        /// </summary>
        public string Consecutive { get; set; }
        
        public FolderCodeGenerationContext(Folder parentFolder)
        {
            this.ParentFolder = parentFolder;
        }
        public FolderCodeGenerationContext(Folder parentFolder, string consecutive)
        {
            this.ParentFolder = parentFolder;
            Consecutive = consecutive;
        }
    }
}
