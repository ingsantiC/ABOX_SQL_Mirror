namespace Adapting.Core.Forms
{
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Validation;
    using Contents;
    using NHibernate.Validator.Constraints;
    using System;
    using System.Collections.Generic;

    public class Form : PersistentObjectWithTypedId<Guid>, ICultureStringEntity<Guid>, IProtected
    {
        public Form()
        {
            FormFields = new List<FormField>();
        }

        /// <summary>
        /// Gets or sets the code of the form
        /// </summary>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(100)]
        public virtual string Code { get; set; }
        

        /// <summary>
        /// Gets or sets the name of the form.
        /// </summary>
        /// <value>The name of the form.</value>
        [DomainSignature]
        [NotEmptyCultureString]
        public virtual CultureString Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the form.
        /// </summary>
        /// <value>The description of the form.</value>
        public virtual CultureString Description { get; set; }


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
        /// Gets the formfield list of the form.
        /// </summary>
        /// <value>The formfields.</value>
        public virtual IList<FormField> FormFields { get; set; }

        /// <summary>
        /// Obtiene o establece el xml de configuración del workflow
        /// </summary>
        public virtual File FormActionFile { get; set; }

        /// <summary>
        /// Indica si un formulario es de sistema, y por tanto no se puede editar o eliminar
        /// </summary>
        public virtual bool IsProtected { get; set; }

        string IEntity<Guid>.Name
        {
            get { return Name.SingleString; }
        }
    }
}
