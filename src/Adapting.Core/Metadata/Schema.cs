// <copyright file="Section.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-10-01</date>
// <summary>Schema entity</summary>

namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using NHibernate.Validator.Constraints;
    using NHibernate.Search.Attributes;

    /// <summary>
    /// Represents a schema that groups custom fields.
    /// </summary>
    [RegistryEntity(IsImportable = true,IsAjaxImportable = true)]
    public class Schema : PersistentObject, ICultureStringEntity<int>, ISortable, IProtected, IHidden, ICloneable, IAuditable
    {
        /// <summary>
        /// Código del esquema para datos de captura
        /// </summary>
        public static string CaptureData = "captureData";

        /// <summary>
        /// Código del esquema para datos de mail
        /// </summary>
        public static string MailData = "mailData";
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Schema"/> class.
        /// </summary>
        public Schema()
        {
            this.Fields = new List<Field>();
            this.Types = new List<EntityTypeBase>();
        }

        /// <summary>
        /// Gets or sets the code of the scheme
        /// </summary>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(100)]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the name of the schema.
        /// </summary>
        /// <value>The name of the schema.</value>
        [DomainSignature]
        [NotNullNotEmpty]
        public virtual CultureString Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the schema.
        /// </summary>
        /// <value>The description of the schema.</value>
        public virtual string Description { get; set; }

        /// <summary>
        /// Gets or sets the visibility of the schema
        /// </summary>
        public virtual bool Hidden { get; set; }

        /// <summary>
        /// Establece si el esquema se va a mostrar en un formulario
        /// </summary>
        public virtual bool ShowInForm { get; set; }

        /// <summary>
        /// Gets or sets the position of the schema in the group of schemas.
        /// </summary>
        /// <value>The position of the schema.</value>
        public virtual int Position { get; set; }

        public virtual bool IsFirst(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Min(x => x.Position);
        }

        public virtual bool IsLast(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Max(x => x.Position);
        }

        /// <summary>
        /// Gets the field list of the schema.
        /// </summary>
        /// <value>The fields.</value>
        public virtual IList<Field> Fields { get;  set; }

        /// <summary>
        /// Obtiene o establece los tipos a los que se asocia el esquema
        /// </summary>
        public virtual IList<EntityTypeBase> Types { get; set; }

        /// <summary>
        /// Un esquem puede pertenecer a diferentes tipos, pero siempre de la misma entidad (Tipos de usuario, de documentos, etc.)
        /// </summary>
        /// <value>The entity.</value>
        public virtual string Entity { get; set; }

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
        /// Indica si un esquema es de sistema, y por tanto no se puede editar o eliminar
        /// </summary>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Indica los estados (expersion regular) en el que el esquema no muestre sus metadatos editables
        /// </summary>
        public virtual string StatesWithoutEdition { get; set; }

        /// <summary>
        /// Indica los estados (expersion regular) en el que el esquema no muestre sus metadatos editables
        /// </summary>
        public virtual string NumbersColumns { get; set; }
        /// <summary>
        /// Añade un campo a la sección de forma segura. No usar Fields.Add ya que no establece
        /// correctamente las relaciones entre las entidades.
        /// </summary>
        /// <param name="field">The field.</param>
        public virtual void AddField(Field field)
        {
            this.Fields.Add(field);
            field.Schema = this;
        }

        string IEntity<int>.Name
        {
            get { return this.Name.SingleString; }
        }

        public virtual string Reason { get; set; }

        public override string ToString()
        {
            return this.Name.SingleString;
        }

        public virtual object Clone()
        {
            var copy = new Schema()
                           {
                               Id = this.Id,
                               Description = this.Description,
                               Entity = this.Entity,
                               Hidden = this.Hidden,
                               IsProtected = this.IsProtected,
                               Code =  this.Code,
                               Name = this.Name,
                               Position = this.Position,
                               NumbersColumns = this.NumbersColumns
            };

            return copy;
        }
    }
}