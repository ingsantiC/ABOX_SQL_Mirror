namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Adapting.Core.Metadata;
    using Common.Interfaces;
    using Domain;

    public class DocumentCodeGenerationContext : ICodeGenerationContext
    {
        public DocumentType DocumentType { get; set; }
        public Folder Folder { get; set; }
        public DocumentRegistryMode? Mode { get; set; }
        public Class Class { get; set; }
        /// <summary>
        /// variable para generador de codigos(indica que consecutivo va a usar)
        /// </summary>
        public string Consecutive { get; set; }

        public DocumentCodeGenerationContext(DocumentType documentType, Folder folder, DocumentRegistryMode? mode,Class clase)
        {
            DocumentType = documentType;
            Folder = folder;
            Mode = mode;
            Consecutive = string.Empty;
            Class = clase;
        }

        public DocumentCodeGenerationContext(DocumentType documentType, Folder folder, DocumentRegistryMode? mode, string consecutive)
        {
            DocumentType = documentType;
            Folder = folder;
            Mode = mode;
            Consecutive = consecutive;
           
        }
    }
}
