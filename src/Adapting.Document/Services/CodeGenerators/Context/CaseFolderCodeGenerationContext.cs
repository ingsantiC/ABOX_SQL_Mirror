namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Domain;

    public class CaseFolderCodeGenerationContext : ICodeGenerationContext
    {
        public CaseFolderType CaseFolderType { get; set; }
        public Folder Folder { get; set; }
        /// <summary>
        /// variable para generador de codigos(indica que consecutivo va a usar)
        /// </summary>
        public string Consecutive { get; set; }

        public CaseFolderCodeGenerationContext(CaseFolderType caseFolderType, Folder folder)
        {
            this.CaseFolderType = caseFolderType;
            this.Folder = folder;
        }

        public CaseFolderCodeGenerationContext(CaseFolderType caseFolderType, Folder folder, string consecutive)
        {
            this.CaseFolderType = caseFolderType;
            this.Folder = folder;
            this.Consecutive = consecutive;
        }
    }
}
