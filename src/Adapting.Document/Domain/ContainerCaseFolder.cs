using System;
using System.Collections.Generic;

namespace Adapting.Document.Domain
{
    public class ContainerCaseFolder
    {
        public virtual Guid ContainerId { get; set; }
        public virtual Guid CaseFolderId { get; set; }

        public override bool Equals(object obj)
        {
            var containerCasefolder = obj as ContainerCaseFolder;
            return containerCasefolder != null &&
                   EqualityComparer<Guid>.Default.Equals(ContainerId, containerCasefolder.ContainerId) &&
                   EqualityComparer<Guid>.Default.Equals(CaseFolderId, containerCasefolder.CaseFolderId);
        }

        public override int GetHashCode()
        {
            var hashCode = -1382872544;
            hashCode = hashCode * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(ContainerId);
            hashCode = hashCode * -1521134295 + EqualityComparer<Guid>.Default.GetHashCode(CaseFolderId);
            return hashCode;
        }
    }
}
