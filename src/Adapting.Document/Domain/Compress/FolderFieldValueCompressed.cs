using NHibernate.Validator.Constraints;
using System.Collections.Generic;

namespace Adapting.Document.Domain.Compress
{
    public class FolderFieldValueCompressed
    {
        [NotNullNotEmpty]
        public virtual FolderCompressed FolderCompressed { get; set; }
        [NotNullNotEmpty]
        public virtual FolderFieldCompressed FieldCompressed { get; set; }

        public virtual string Value { get; set; }

        public virtual string RawValue { get; set; }

        public override bool Equals(object obj)
        {
            var compressed = obj as FolderFieldValueCompressed;
            return compressed != null &&
                   EqualityComparer<FolderCompressed>.Default.Equals(FolderCompressed, compressed.FolderCompressed) &&
                   EqualityComparer<FolderFieldCompressed>.Default.Equals(FieldCompressed, compressed.FieldCompressed) &&
                   Value == compressed.Value;
        }

        public override int GetHashCode()
        {
            var hashCode = -1382872544;
            hashCode = hashCode * -1521134295 + EqualityComparer<FolderCompressed>.Default.GetHashCode(FolderCompressed);
            hashCode = hashCode * -1521134295 + EqualityComparer<FolderFieldCompressed>.Default.GetHashCode(FieldCompressed);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Value);
            return hashCode;
        }
    }
}
