// <copyright file="ListElement.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2009-02-03</date>
// <summary>Represents a master list element</summary>

namespace Adapting.Core.Metadata
{
    using Common;
    using Common.Attributes;
    using Common.Culture;
    using Common.Validation;
    using NHibernate.Validator.Constraints;

    /// <summary>
    /// Elemento de una <see cref="MasterList" />.
    /// </summary>
    [RegistryEntity(IsImportable = true, IsExportable = true, IsAjaxImportable = true)]
    public class MasterListElement : PersistentObject
    {
        /// <summary>
        /// Gets or sets a single reference
        /// </summary>
        [DomainSignature]
        [NotNullNotEmpty]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the value of the element
        /// </summary>
        [NotEmptyCultureString]
        public virtual CultureString Value { get; set; }

        /// <summary>
        /// Get or sets inactive value
        public virtual bool IsInactive { get; set; }

        /// <summary>
        /// Obtiene o establece la posición del elemnto dentro de la lista
        /// </summary>
        public virtual int Position { get; set; }

        /// <summary>
        /// Gets or sets the hierarchy of lists
        /// </summary>
        public virtual MasterList ChildList { get; set; }

        /// <summary>
        /// Gets or sets description value
        /// </summary>
        public virtual CultureString Description { get; set; }

        /// <summary>
        /// MasterList a la que pertenence el elemento
        /// </summary>
        public virtual MasterList MasterList { get; set; }  
    }
}