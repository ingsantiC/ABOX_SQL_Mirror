namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Validation;
    using Core.Contents;
    using Metadata;
    using NHibernate.Validator.Constraints;

    public class Workflow : PersistentObjectWithTypedId<Guid>, ICultureStringEntity<Guid>, IProtected, IAuditable
    {
        /// <summary>
        /// Nombre del estado anterior a un estado inicial. Se requiere para poder ejecutar transiciones en el alta de un elemento con workflow.
        /// El usuario final nunca verá este estado.
        /// 
        /// </summary>
        public static string BeforeCreateState = "BeforeCreate";

        /// <summary>
        /// Sufijo para transiciones que avanzan al siguiente estado.
        /// </summary>
        public static string GoForwardState = ".F";

        /// <summary>
        /// Sufijo para transiciones que regresan al estado anterior.
        /// </summary>
        public static string BackToState = ".B";

        /// <summary>
        /// Gets a representative name of the workflow.
        /// </summary>
        /// <value>The name of the workflow</value>
        [DomainSignature]
        [NotEmptyCultureString]
        public virtual CultureString Name { get; set; }

        [NotEmpty]
        public virtual string Code { get; set; }

        string IEntity<Guid>.Name
        {
            get { return this.Name.SingleString; }
        }

        public virtual DateTime DateCreated { get; set; }

        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Obtiene o establece el xml de configuración del workflow
        /// </summary>
        public virtual File WorkflowFile { get; set; }

        /// <summary>
        /// Obtiene o establece los tipos que implementan el workflow
        /// </summary>
        public virtual IList<EntityTypeBase> EntityTypes { get; set; }

        /// <summary>
        /// Identificador de la imagen del workflow
        /// </summary>
        public static string ImageSuffix = "wfImage";

        /// <summary>
        /// Indica si el workflow esta disponible o no para enlazarlo a un tipo
        /// </summary>
        public virtual bool IsAvailable { get; set; }

        /// <summary>
        /// Indica si un workflow esta congelado (los elementos de un workflow congelado no se pueden cambiar de estado)
        /// </summary>
        public virtual bool IsFrozen { get; set; }

        /// <summary>
        /// Indica si un workflow es de sistema, y por tanto no se puede editar o eliminar
        /// </summary>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Indica la entidad a la que se le define el workflow. Así no se mezclan workflows de la entidad document, con workflows de la entidad article
        /// </summary>
        public virtual string EntityName { get; set; }
        public virtual string Reason { get; set; }
        public virtual string ExternalReport { get; set; }
    

        public override string ToString()
        {
            return this.Name.SingleString;
        }
    }
}
