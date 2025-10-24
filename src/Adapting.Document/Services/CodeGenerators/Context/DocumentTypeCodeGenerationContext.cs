namespace Adapting.Document.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Domain;

    public class DocumentTypeCodeGenerationContext : ICodeGenerationContext
    {
        public DocumentType ParentDocumentType { get; set; }                

        public DocumentTypeCodeGenerationContext(DocumentType documentType)
        {            
            this.ParentDocumentType = documentType;
        }
    }
}
