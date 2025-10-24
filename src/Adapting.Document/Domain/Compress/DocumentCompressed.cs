using Adapting.Common.Attributes;

namespace Adapting.Document.Domain.Compress
{
    using Common;
    using Common.Interfaces;
    using System;
    using NHibernate.Validator.Constraints;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Adapting.Core.Contents;
    using NHibernate.Search.Attributes;

//    [Indexed(Index = "DocumentCompressed")]
    [RegistryEntityAttribute( IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "DocumentCompressed", Namespace = "Adapting.Document.Domain.Compress")]
    public class DocumentCompressed : PersistentObjectWithTypedId<Guid>, IEntity<Guid> 
    {
        public virtual bool IsRemove { get; set; }
        public virtual Guid AboxId { get; set; }
        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Code { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Name { get; set; }
        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Author { get; set; }
        public virtual string Mode { get; set; }
        public virtual string ModeClass { get; set; }
        public virtual string LevelRisk { get; set; }

        [NotNullNotEmpty]
        [EntityDateListenerIgnore]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual DateTime DateCreated { get; set; }
        [NotNullNotEmpty]
        [EntityDateListenerIgnore]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual DateTime DateModified { get; set; }

        [EntityDateListenerIgnore]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual DateTime? OfficialDate { get; set; }

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual DateTime DateCompressed { get; set; }
        public virtual DocumentTypeCompressed DocumentTypeCompressed { get; set; }
        public virtual Guid DocumentTypeCompressedId { get; set; }
        public virtual FolderCompressed FolderCompressed { get; set; }
        public virtual string Description { get; set; }
        public virtual string VersionLabel { get; set; }
        public virtual string WorkflowState { get; set; }
        [NotNullNotEmpty]
        public virtual DateTime? WorkflowStateDate { get; set; }
        public virtual DateTime? RecordDateCreated { get; set; }
        public virtual DateTime? RecordLastDateVerified { get; set; }
        public virtual string HolderCode { get; set; }
        public virtual string HolderName { get; set; }
        public virtual DataSourceCompress DataSourceCompress { get; set; }
        public virtual string DocumentFilePath { get; set; }
        public virtual string MetadataFilePath { get; set; }
        public virtual string AnnexesZipFilePath { get; set; }
        public virtual string AnnexesFilePath { get; set; }
        public virtual string DocumentRelations { get; set; }
        public virtual string VersionsZipFilePath { get; set; }
        public virtual string MimeType { get; set; }
        public virtual int FieldIndex1 { get; set; }
        public virtual int FieldIndex2 { get; set; }
        public virtual int FieldIndex3 { get; set; }
        public virtual string FieldIndex4 { get; set; }
        public virtual string FieldIndex5 { get; set; }
        public virtual DateTime? FieldIndex6 { get; set; }
        public virtual Guid TrdId { get; set; }
        public virtual Trd Trd { get; set; }
        public virtual Guid TrdVersionId { get; set; }
        public virtual IList<DocumentFieldValueCompressed> DocumentFieldValuesCompressed { get; set; }
        public virtual bool? F { get; set; }
        public virtual bool? EL { get; set; }
        public virtual bool? O { get; set; }
        public virtual string FieldFormat { get; set; }

    }
}