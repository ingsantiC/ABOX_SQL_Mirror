namespace Adapting.Document.Domain
{
    using System;
    using System.Runtime.Serialization;
    using System.Threading;
    using Common;
    using Common.Culture;
    using Common.Validation;
    using NHibernate.Validator.Constraints;
    using Common.Interfaces;
    using Common.Attributes;

    [RegistryEntity( IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "Keyword", Namespace = "Adapting.Document.Domain")]
    public class Keyword : PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {
        private string name;

        /// <summary>
        /// Para las importaciones/exportaciones, la entidad debe tener la propiedad Code
        /// </summary>
        [Length(Max = 50)]
        [NotNullNotEmpty]
        [DomainSignature]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the name of the form.
        /// </summary>
        /// <value>The name of the form.</value>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(255)]
        public virtual string Name { get { return this.Word.ToString(Thread.CurrentThread.CurrentCulture.Name); } set { this.name = value; } }

        /// <summary>
        /// Gets or sets the name of the dictionary word
        /// </summary>
        /// <value>The name of the dictionary.</value>
        [DataMember]
        [NotEmptyCultureString]
        public virtual CultureString Word { get; set; }

        /// <summary>
        /// Gets or sets the definition of the dictionary word
        /// </summary>
        /// <value>The definition of the dictionary.</value>
        [DataMember]
        [NotEmptyCultureString]
        public virtual CultureString Definition { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        public virtual DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Código de tipo de entidad que se asocia a las Keywords para filtrarlas cuando se listan desde el popup.    
        /// </summary>
        /// <value>Entity types codes.</value>
        public virtual string EntityTypeFilter { get; set; }

    }
}

