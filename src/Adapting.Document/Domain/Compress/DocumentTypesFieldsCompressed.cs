namespace Adapting.Document.Domain.Compress
{
    using NHibernate.Validator.Constraints;
    using System.Collections.Generic;

    public class DocumentTypesFieldsCompressed
    {
        [NotNullNotEmpty]
        public virtual DocumentTypeCompressed DocumentTypeCompressed { get; set; }
        [NotNullNotEmpty]
        public virtual DocumentFieldCompressed FieldCompressed { get; set; }
        public virtual int OrderToShow { get; set; }

        public override bool Equals(object obj)
        {
            var compressed = obj as DocumentTypesFieldsCompressed;
            return compressed != null &&
                   EqualityComparer<DocumentTypeCompressed>.Default.Equals(DocumentTypeCompressed, compressed.DocumentTypeCompressed) &&
                   EqualityComparer<DocumentFieldCompressed>.Default.Equals(FieldCompressed, compressed.FieldCompressed) &&
                   OrderToShow == compressed.OrderToShow;
        }

        public override int GetHashCode()
        {
            var hashCode = -2085378614;
            hashCode = hashCode * -1521134295 + EqualityComparer<DocumentTypeCompressed>.Default.GetHashCode(DocumentTypeCompressed);
            hashCode = hashCode * -1521134295 + EqualityComparer<DocumentFieldCompressed>.Default.GetHashCode(FieldCompressed);
            hashCode = hashCode * -1521134295 + OrderToShow.GetHashCode();
            return hashCode;
        }
    }
}