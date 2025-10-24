namespace Adapting.Document.Domain.Compress
{
    using NHibernate.Validator.Constraints;
    using System.Collections.Generic;

    public class DocumentFieldValueCompressed
    {
        [NotNullNotEmpty]
        public virtual DocumentCompressed DocumentCompressed { get; set; }
        [NotNullNotEmpty]
        public virtual DocumentFieldCompressed FieldCompressed { get; set; }

        public virtual string Value { get; set; }

        public virtual string RawValue { get; set; }

        public override bool Equals(object obj)
        {
            var compressed = obj as DocumentFieldValueCompressed;
            return compressed != null &&
                   EqualityComparer<DocumentCompressed>.Default.Equals(DocumentCompressed, compressed.DocumentCompressed) &&
                   EqualityComparer<DocumentFieldCompressed>.Default.Equals(FieldCompressed, compressed.FieldCompressed) &&
                   Value == compressed.Value;
        }

        public override int GetHashCode()
        {
            var hashCode = -1382872544;
            hashCode = hashCode * -1521134295 + EqualityComparer<DocumentCompressed>.Default.GetHashCode(DocumentCompressed);
            hashCode = hashCode * -1521134295 + EqualityComparer<DocumentFieldCompressed>.Default.GetHashCode(FieldCompressed);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Value);
            return hashCode;
        }
    }
}
