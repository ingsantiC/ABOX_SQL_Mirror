using NHibernate.Validator.Constraints;
using System.Collections.Generic;

namespace Adapting.Document.Domain.Compress
{
    public class FolderTypesFieldsCompressed
    {
        [NotNullNotEmpty]
        public virtual FolderTypeCompressed FolderTypeCompressed { get; set; }
        [NotNullNotEmpty]
        public virtual FolderFieldCompressed FieldCompressed { get; set; }
        public virtual int OrderToShow { get; set; }

        public override bool Equals(object obj)
        {
            var compressed = obj as FolderTypesFieldsCompressed;
            return compressed != null &&
                   EqualityComparer<FolderTypeCompressed>.Default.Equals(FolderTypeCompressed, compressed.FolderTypeCompressed) &&
                   EqualityComparer<FolderFieldCompressed>.Default.Equals(FieldCompressed, compressed.FieldCompressed) &&
                   OrderToShow == compressed.OrderToShow;
        }

        public override int GetHashCode()
        {
            var hashCode = -2085378614;
            hashCode = hashCode * -1521134295 + EqualityComparer<FolderTypeCompressed>.Default.GetHashCode(FolderTypeCompressed);
            hashCode = hashCode * -1521134295 + EqualityComparer<FolderFieldCompressed>.Default.GetHashCode(FieldCompressed);
            hashCode = hashCode * -1521134295 + OrderToShow.GetHashCode();
            return hashCode;
        }
    }
}
