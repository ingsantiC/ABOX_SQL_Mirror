using System.Collections.Generic;

namespace Adapting.Document.Domain.Compress
{
    using NHibernate.Validator.Constraints;

    public class DocumentTrdFieldsCompressed
    {
        [NotNullNotEmpty]
        public virtual Trd Trd { get; set; }
        [NotNullNotEmpty]
        public virtual DocumentFieldCompressed FieldCompressed { get; set; }
        public virtual int OrderToShow { get; set; }

        public override bool Equals(object obj)
        {
            var compressed = obj as DocumentTrdFieldsCompressed;
            return compressed != null &&
                   EqualityComparer<Trd>.Default.Equals(Trd, compressed.Trd) &&
                   EqualityComparer<DocumentFieldCompressed>.Default.Equals(FieldCompressed, compressed.FieldCompressed) &&
                   OrderToShow == compressed.OrderToShow;
        }

        public override int GetHashCode()
        {
            var hashCode = -2085378614;
            hashCode = hashCode * -1521134295 + EqualityComparer<Trd>.Default.GetHashCode(Trd);
            hashCode = hashCode * -1521134295 + EqualityComparer<DocumentFieldCompressed>.Default.GetHashCode(FieldCompressed);
            hashCode = hashCode * -1521134295 + OrderToShow.GetHashCode();
            return hashCode;
        }
    }
}
