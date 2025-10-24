namespace Adapting.Document.Domain.Compress
{
    using Common;
    using System;
    using NHibernate.Validator.Constraints;
    using System.Collections.Generic;

    public class FolderTypeCompressed : PersistentObjectWithTypedId<Guid>
    {
        public virtual Guid AboxId { get; set; }
        public virtual string Code { get; set; }

        public virtual string Name { get; set; }

        [NotNullNotEmpty]
        public virtual string Entity { get; set; }

        public virtual string Description { get; set; }
        
        /// <summary>
        /// Indica la version a la cual pertenece el tipo
        /// Se utliza cuando se crean versiones de trd
        /// </summary>
        public virtual Guid VersionId { get; set; }

        public virtual IList<FolderCompressed> FoldersCompressed { get; set; }

    }
}
