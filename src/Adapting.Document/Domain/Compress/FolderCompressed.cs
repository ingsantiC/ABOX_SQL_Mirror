namespace Adapting.Document.Domain.Compress
{
    using Common;
    using System;
    using NHibernate.Validator.Constraints;
    using System.Collections.Generic;
    using Adapting.Common.Attributes;
    using System.Runtime.Serialization;
    using NHibernate.Search.Attributes;

    //[Indexed(Index = "FolderCompressed")]
    [RegistryEntityAttribute(  IsExportable = false, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "FolderCompressed", Namespace = "Adapting.Document.Domain.Compress")]
    public class FolderCompressed : PersistentObjectWithTypedId<Guid>
    {

        public virtual Guid AboxId { get; set; }
        public virtual  string LevelRisk { get; set; }
        [NotNullNotEmpty]
        public virtual string Code { get; set; }
        
        public virtual string Name { get; set; }

        [NotNullNotEmpty]
        public virtual string Author { get; set; }
        [NotNullNotEmpty]
        [EntityDateListenerIgnore]
        public virtual DateTime DateCreated { get; set; }
        [NotNullNotEmpty]
        [EntityDateListenerIgnore]
        public virtual DateTime DateModified { get; set; }
        [NotNullNotEmpty]
        public virtual DateTime DateCompressed { get; set; }

        [EntityDateListenerIgnore]
        public virtual DateTime? OfficialDate { get; set; }
        public virtual DataSourceCompress DataSourceCompress { get; set; }

        public virtual FolderCompressed ParentCompressed { get; set; }

        public virtual FolderTypeCompressed FolderTypeCompressed { get; set; }
        public virtual Guid FolderTypeCompressedId { get; set; }

        public virtual string Description { get; set; }

        public virtual IList<DocumentCompressed> DocumentsCompressed { get; set; }

        public virtual IList<FolderFieldValueCompressed> FolderFieldValuesCompressed { get; set; }
        public virtual Guid TrdId { get; set; }
        public virtual Trd Trd { get; set; }
        public virtual Guid TrdVersionId { get; set; }
        public virtual int? AG { get; set; }
        public virtual int? AC { get; set; }
        public virtual bool? CT { get; set; }
        public virtual bool? E { get; set; }
        public virtual bool? S { get; set; }
        public virtual bool? MD { get; set; }
    }
}
