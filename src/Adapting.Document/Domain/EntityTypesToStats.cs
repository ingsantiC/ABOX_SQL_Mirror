using System;
using System.Runtime.Serialization;

namespace Adapting.Document.Domain
{
    [DataContract(Name = "EntityTypesToStats", Namespace = "Adapting.Document.Domain")]
    public class EntityTypesToStats
    {
        public virtual Guid EntityTypeId { get; set; }
        public override bool Equals(object obj)
        {
            var entityTypeToStats = obj as EntityTypesToStats;

            if (EntityTypeId == Guid.Empty) return false;

            return entityTypeToStats != null &&
                   EntityTypeId == entityTypeToStats.EntityTypeId;
        }

        public override int GetHashCode()
        {
            var hashCode = -1382872544;
            hashCode = hashCode * -1521134295 + EntityTypeId.GetHashCode();

            return hashCode;
        }
    }
}
