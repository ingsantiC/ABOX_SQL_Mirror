using System;
using System.Collections.Generic;

namespace Adapting.Document.Domain.Compress
{
    public class ContainerFolderCompressed
    {
        public virtual Guid ContainerId { get; set; }
        public virtual Guid FolderCompressedId { get; set; }

        public override bool Equals(object obj)
        {
            var containerFolderCompressed = obj as ContainerFolderCompressed;
            return containerFolderCompressed != null &&
                   EqualityComparer<Guid>.Default.Equals(ContainerId, containerFolderCompressed.ContainerId) &&
                   EqualityComparer<Guid>.Default.Equals(FolderCompressedId, containerFolderCompressed.FolderCompressedId);
        }

        public override int GetHashCode()
        {
            var hashCode = -1382872544;
            hashCode = hashCode * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(ContainerId);
            hashCode = hashCode * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(FolderCompressedId);
            return hashCode;
        }
    }
}
