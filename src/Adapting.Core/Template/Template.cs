namespace Adapting.Core.Template
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Common.Interfaces;
    using Contents;
    using NHibernate.Validator.Constraints;

    public class Template : PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {
        public virtual DateTime DateCreated { get; set; }

        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Gets a representative name of the template
        /// </summary>
        /// <value>The name of the template</value>
        [DomainSignature]
        [NotNullNotEmpty]
        public virtual string Name { get; set; }

        /// <summary>
        /// Gets a representative code of the template
        /// </summary>
        /// <value>The code of the template</value>
        [DomainSignature]
        [NotNullNotEmpty]
        public virtual string Code { get; set; }

        /// <summary>
        /// Obtiene o establece la plantilla
        /// </summary>
        public virtual IList<File> TemplateFiles { get; set; }

        
        /// <summary>
        /// Indica si la plantilla es la plantilla por defecto
        /// </summary>
        public virtual bool IsDefault { get; set; }


        /// <summary>
        /// Indica la entidad sobre la que va a actual la plantilla
        /// </summary>
        public virtual TemplateEntity Entity { get; set; }

        /// <summary>
        /// Indica el tipo de plantilla que es
        /// </summary>
        public virtual TemplateType TemplateType { get; set; }

        public override string ToString()
        {
            return this.Name;
        }
    }
}
