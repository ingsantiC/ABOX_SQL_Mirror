using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Adapting.Document.Domain
{
    using Adapting.Common.Attributes;
    using Adapting.Core.Metadata;

    [RegistryEntityAttribute(IsExportable = false, IsImportable = false, IsAjaxImportable = false)]
    [DataContract(Name = "DocumentModuleStats", Namespace = "Adapting.Document.Domain")]
    public class DocumentModuleStats
    {
        public virtual Folder Folder { get; set; }
        public virtual string FolderId { get; set; }
        public virtual DateTime EventMonth { get; set; }
        public virtual string EntityTypeId { get; set; }

        public virtual string ContentAuthor { get; set; }
        public virtual EntityTypeBase EntityType { get; set; }
        public virtual string ParentEntityTypeId { get; set; }

        public virtual int InsertedDocumentCount { get; set; }

        public virtual int DeletedDocumentCount { get; set; }

        public virtual int InsertedCaseFolderCount { get; set; }

        public virtual int DeletedCaseFolderCount { get; set; }

        public override bool Equals(object obj)
        {
            var documentModuleStats = obj as DocumentModuleStats;

            if (EntityType == null) return false;

            return documentModuleStats != null &&
                   EqualityComparer<Folder>.Default.Equals(Folder, documentModuleStats.Folder) &&
                   FolderId == documentModuleStats.FolderId &&
                   EqualityComparer<EntityTypeBase>.Default.Equals(EntityType, documentModuleStats.EntityType) &&
                   EntityTypeId == documentModuleStats.EntityTypeId &&
                   ParentEntityTypeId == documentModuleStats.ParentEntityTypeId &&
                   EventMonth == documentModuleStats.EventMonth && ContentAuthor == documentModuleStats.ContentAuthor;
        }

        public override int GetHashCode()
        {
            var hashCode = -1382872544;
            hashCode = hashCode * -1521134295 + FolderId.GetHashCode();
            hashCode = hashCode * -1521134295 + EntityTypeId.GetHashCode();
            hashCode = hashCode * -1521134295 + ParentEntityTypeId.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(EventMonth);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ContentAuthor);

            return hashCode;
        }
    }
}
