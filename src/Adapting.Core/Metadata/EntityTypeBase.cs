namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Runtime.Serialization;
    using Common;
    using Common.Interfaces;
    using Common.Culture;
    using Common.Validation;
    using NHibernate.Validator.Constraints;
    using Workflow;
    using Template;

    /// <summary>
    /// Representa un tipo de entidad base
    /// </summary>
    [DataContract(Name = "EntityTypeBase", Namespace = "Adapting.Core.Metadata")]
    public abstract class EntityTypeBase : PersistentObjectWithTypedId<Guid>, ICultureStringEntity<Guid>, IAuditable, IProtected, IEntityTypeBase, IComposite<EntityTypeBase>
    {        
        /// <summary>
        /// Gets a representative name of the entity.
        /// </summary>
        /// <value>The name of the entity</value>
        [DataMember]
        [NotEmptyCultureString]
        public virtual CultureString Name { get; set; }

        /// <summary>
        /// Gets or sets the unique code.
        /// </summary>
        /// <value>The unique code.</value>
        [ValidCode]
        [DataMember]
        [NotNullNotEmpty]
        [DomainSignature]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>The description.</value>
        [DataMember]
        public virtual string Description { get; set; }

        /// <summary>
        /// Gets or sets the entity.
        /// </summary>
        /// <value>The entity.</value>
        [DataMember]
        public virtual string Entity { get; protected set; }

        /// <summary>
        /// Obtiene o establece los esquema de metadatos para este tipo (no incluye los heredados)
        /// </summary>
        /// <value>The schemas.</value>
        public virtual IList<Schema> Schemas { get; protected set; }

        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        public virtual DateTime DateCreated { get; set; }
        /// <summary>
        /// Obtiene o establece la clase      
        /// </summary>
        public virtual Class  Class { get; set; }
        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Gets or sets a image that represents the entity type. Default image: doctype.gif (Content/Images)
        /// Common path images: Data/Network/ImageTypes
        /// </summary>
        public virtual Guid? Image { get; set; }

        /// <summary>
        /// Obtiene o establece el workflow asociado al tipo, es el workflow propio de la entidad, no el heredado
        /// </summary>
        public virtual Workflow Workflow { get; set; }

        /// <summary>
        /// Indica si el tipo actual puede obtener el workflow por herencia. Si es true, solo podrá tener un workflow propio o no tener
        /// </summary>
        public virtual bool NoInheritWorkflow { get; set; }

        /// <summary>
        /// Obtiene o establece la plantilla asociada al tipo, es la plantilla propia de la entidad (ver), no la heredada
        /// </summary>
        public virtual Template Template { get; set; }

        /// <summary>
        /// Obtiene o establece la plantilla asociada al tipo, es la plantilla propia de la entidad (resumen del mailing), no la heredada
        /// </summary>
        public virtual Template MailingSummaryTemplate { get; set; }

        /// <summary>
        /// Obtiene o establece la plantilla asociada al tipo, es la plantilla propia de la entidad (resumen del listado), no la heredada
        /// </summary>
        public virtual Template ListSummaryTemplate { get; set; }

        /// <summary>
        /// Indica si el tipo actual puede obtener la plantilla (resumen en el mailing) por herencia. Si es true, solo podrá tener una plantilla propia o no tener
        /// </summary>
        public virtual bool NoInheritMailingSummaryTemplate { get; set; }

        /// <summary>
        /// Indica si el tipo actual puede obtener la plantilla (resumen en el listado) por herencia. Si es true, solo podrá tener una plantilla propia o no tener
        /// </summary>
        public virtual bool NoInheritListSummaryTemplate { get; set; }

        /// <summary>
        /// Indica si el tipo actual puede obtener la plantilla por herencia. Si es true, solo podrá tener una plantilla propia o no tener
        /// </summary>
        public virtual bool NoInheritTemplate { get; set; }

        /// <summary>
        /// Indica si el tipo esta bloqueado y por tanto no puede ser asignado
        /// Útil cuando se necesita el tipo para definir la jerarquía, pero que no se quiere utilizar para tipificar. P.ej. "Tipos contabilidad", de donde salen "Facturas", "Albaranes", etc.
        /// </summary>
        public virtual bool IsLocked { get; set; }

        /// <summary>
        /// Indica si el tipo esta activo
        /// Útil cuando se necesita eliminar un tipo
        /// </summary>
        public virtual bool Inactive { get; set; }

        /// <summary>
        /// Indica la version a la cual pertenece el tipo
        /// Se utliza cuando se crean versiones de trd
        /// </summary>
        public virtual Guid VersionId { get; set; }

        /// <summary>
        /// Indica si la entidad esta protegida (no puede ser editada ni eliminada)
        /// </summary>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Si es true, los hijos (Carpetas y Expedientes) de este tipo se ordenarán por fecha, sino por código
        /// </summary>
        public virtual bool OrderChildrenByDate { get; set; }

        public virtual EntityTypeBase Parent { get; set; }

        public virtual IList<EntityTypeBase> Children { get; set; }

        /// <summary>
        /// Id de la trdVersion a la que pertenece el contenido
        /// </summary>
        public virtual Guid TrdVersionId { get; set; }

        /// <summary>
        /// Por defecto esta en vacio y sera el encargado de propagar la version de Trd a los hijos
        /// </summary>
        public virtual string AllowEditTrd { get; set; }


        /// <summary>
        /// bool usado para el recalculo de TRD
        /// </summary>
        public virtual bool RecalculeTrd { get; set; }

        /// <summary>
        /// Obtiene el workflow asociado a este tipo (puede venir heredado)
        /// </summary>
        public virtual Workflow AssociatedWorkflow
        {
            get
            {
                if (this.Workflow != null)
                {
                    return this.Workflow;
                }

                if (this.Workflow == null && !this.NoInheritWorkflow)
                {
                    var parent = this.Parent;

                    while (parent != null)
                    {
                        if (parent.Workflow != null)
                        {
                            return parent.Workflow;
                        }

                        if (this.NoInheritWorkflow)
                        {
                            return null;
                        }

                        parent = parent.Parent;
                    }
                }

                return null;
            }
        }

        /// <summary>
        /// Obtiene el id del workflow asociado a este tipo (heredado o propio)
        /// </summary>
        public virtual Guid AssociatedWorkflowId
        {
            get
            {
                var workflow = this.AssociatedWorkflow;

                return workflow != null ? workflow.Id : Guid.Empty;
            }
        }

        /// <summary>
        /// Obtiene la plantilla asociada a este tipo (puede venir heredada)
        /// </summary>
        public virtual Template AssociatedTemplate
        {
            get
            {
                if (this.Template != null)
                {
                    return this.Template;
                }

                if (this.Template == null && !this.NoInheritTemplate)
                {
                    var parent = this.Parent;

                    while (parent != null)
                    {
                        if (parent.Template != null)
                        {
                            return parent.Template;
                        }

                        if (this.NoInheritTemplate)
                        {
                            return null;
                        }

                        parent = parent.Parent;
                    }
                }

                return null;
            }
        }

        /// <summary>
        /// Obtiene la plantilla asociada a este tipo (puede venir heredada)
        /// </summary>
        public virtual Template AssociatedMailingSummaryTemplate
        {
            get
            {
                if (this.MailingSummaryTemplate != null)
                {
                    return this.MailingSummaryTemplate;
                }

                if (this.MailingSummaryTemplate == null && !this.NoInheritMailingSummaryTemplate)
                {
                    var parent = this.Parent;

                    while (parent != null)
                    {
                        if (parent.MailingSummaryTemplate != null)
                        {
                            return parent.MailingSummaryTemplate;
                        }

                        if (this.NoInheritMailingSummaryTemplate)
                        {
                            return null;
                        }

                        parent = parent.Parent;
                    }
                }

                return null;
            }
        }

        /// <summary>
        /// Obtiene la plantilla asociada a este tipo (puede venir heredada)
        /// </summary>
        public virtual Template AssociatedListSummaryTemplate
        {
            get
            {
                if (this.ListSummaryTemplate != null)
                {
                    return this.ListSummaryTemplate;
                }

                if (this.ListSummaryTemplate == null && !this.NoInheritListSummaryTemplate)
                {
                    var parent = this.Parent;

                    while (parent != null)
                    {
                        if (parent.ListSummaryTemplate != null)
                        {
                            return parent.ListSummaryTemplate;
                        }

                        if (this.NoInheritListSummaryTemplate)
                        {
                            return null;
                        }

                        parent = parent.Parent;
                    }
                }

                return null;
            }
        }

        
        public virtual void AddChildren(EntityTypeBase entityType)
        {
            if (entityType != null)
            {
                this.Children.Add(entityType);
                entityType.Parent = this;
            }
        }

        public virtual void RemoveChildren(EntityTypeBase entityType)
        {
            if (entityType != null)
            {
                this.Children.Remove(entityType);
                entityType.Parent = null;
            }
        }

        /// <summary>
        /// Indica si el tipo pasado como argumento es hijo del tipo actual
        /// </summary>
        /// <param name="entityType"></param>
        /// <returns></returns>
        public virtual bool IsEqualsOrIsChildType(EntityTypeBase entityType)
        {
            if (this.Equals(entityType))
            {
                return true;
            }

            var parentType = this.Parent;
            while (parentType != null && !parentType.Equals(entityType))
            {
                parentType = parentType.Parent;
            }

            return parentType != null && parentType.Equals(entityType);
        }

        /// <summary>
        /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "[{0}]", this.Name.SingleString);
        }

        /// <summary>
        /// Añade un schema al tipo de forma segura. No usar Schemas.Add ya que no establece
        /// correctamente las relaciones entre las entidades.
        /// </summary>
        /// <param name="schema">The schema.</param>
        public virtual void AddSchema(Schema schema)
        {
            this.Schemas.Add(schema);
            schema.Types.Add(this);
        }

        public virtual void RemoveSchema(Schema schema)
        {
            this.Schemas.Remove(schema);
            schema.Types.Remove(this);
        }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason { get; set; }

        string IEntity<Guid>.Name
        {
            get { return this.Name.SingleString; }
        }

        

    }

    public class EntityTypeEntityComparer : IEqualityComparer<EntityTypeBase>
    {
        public bool Equals(EntityTypeBase x, EntityTypeBase y)
        {
            return x.Entity == y.Entity;
        }

        public int GetHashCode(EntityTypeBase obj)
        {
            return obj.Entity.GetHashCode();
        }
    }

    /// <summary>
    /// Enumeración con los tipos de imagenes disponibles.
    /// </summary>
    public enum ImagesType
    {
        /// <summary>
        /// Imagen grande
        /// </summary>
        Large,

        /// <summary>
        /// Imagen pequeña
        /// </summary>
        Small
    }
}