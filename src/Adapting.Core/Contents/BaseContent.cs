// <copyright file="BaseContent.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-06-09</date>
// <summary>Base content for static contents.</summary>

namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Adapting.Common;
    using Metadata;
    using Web.Contents;
    using NHibernate.Search.Attributes;
    using Adapting.Common.Interfaces;

    /// <summary>
    /// Represents a persistent content. All persistent contents should implement this class.
    /// </summary>

    [DataContract(Name = "BaseContent", Namespace = "Adapting.Core.Contents")]
    public abstract class BaseContent : PersistentObjectWithTypedId<Guid>, IContent, IEntityBaseProperties
    {
        /// <summary>
        /// Gets a representative name of the content
        /// </summary>
        public virtual string Name { get { return this.Reference; } }

        /// <summary>
        /// Gets the reference to the content.
        /// </summary>
        /// <value>The reference.</value>
        public abstract string Reference { get; }

        public abstract bool HasCachedAcl { get; set; }
        
        public abstract string Code{ get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime DateModified { get; set; }


        /// <summary>
        /// Gets or sets the date when the entity was officially
        /// created.        
        /// </summary>
        /// <value>The official date.</value>   
        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime? OfficialDate { get; set; }

        /// <summary>
        /// Obtiene el valor de una propiedad en un campo de tipo <see cref="Field" />.
        /// </summary>
        /// <param name="name">El nombre de la propiedad o metadato.</param>
        /// <returns>El valor de la propiedad en el tipo de campo concreto.</returns>
        public abstract IPropertyValue GetProperty(string name);

        /// <summary>
        /// Establece el valor de una propiedad.
        /// </summary>
        /// <param name="name">El nombre de la propiedad o metadato.</param>
        /// <param name="value">The valor de la propiedad. Si se pone a null, se elimina la propiedad.</param>
        public abstract void SetProperty(string name, IPropertyValue value);

        /// <summary>
        /// Gets the content types of this content.
        /// </summary>
        /// <value>The content types.</value>
        protected IList<BaseContentType> ContentTypes { get; private set; }

        /// <summary>
        /// Id de la trdVersion a la que pertenece el contenido
        /// </summary>
        [DataMember]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual Guid TrdVersionId { get; set; }
    }
}