namespace Adapting.Core.Forms
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Validation;
    using NHibernate.Validator.Constraints;

    public class FormField : PersistentObjectWithTypedId<Guid>, ICultureStringEntity<Guid>, ISortable
    {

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
        /// Gets or sets the name of the formfield.
        /// </summary>
        /// <value>The name of the formfield.</value>
        [DomainSignature]
        [NotEmptyCultureString]
        public virtual CultureString Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the formfield.
        /// </summary>
        /// <value>The description of the formfield.</value>
        public virtual CultureString Description { get; set; }

        /// <summary>
        /// Gets or sets the code of the formfield
        /// </summary>
        [DomainSignature]
        [Length(100)]
        [NotNullNotEmpty]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the Type of the formfield.
        /// </summary>
        /// <value>The Type of the formfield.</value>
        [NotNullNotEmpty]
        public virtual string Type { get; set; }

        /// <summary>
        /// Gets or sets the Value of the formfield.
        /// </summary>
        /// <value>The Value of the formfield.</value>
        //[NotNullNotEmpty]
        public virtual string Value { get; set; }

        /// <summary>
        /// Gets or sets the FormId of the formfield.
        /// </summary>
        /// <value>The FormId of the formfield.</value>
        public virtual Form Form { get; set; }

        /// <summary>
        /// Gets or sets the position of the field in a form.
        /// </summary>
        /// <value>The position.</value>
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
        /// Gets or sets a value indicating whether this formField is compulsory.
        /// </summary>
        /// <value><c>true</c> if compulsory; otherwise, <c>false</c>.</value>
        public virtual bool Compulsory { get; set; }

        /// <summary>
        /// Gets or sets the max value.
        /// </summary>
        /// <value>The max value</value>
        public virtual string MaxValue { get; set; }

        /// <summary>
        /// Gets or sets the min value.
        /// </summary>
        /// <value>The min value</value>
        public virtual string MinValue { get; set; }


        string IEntity<Guid>.Name
        {
            get { return this.Name.SingleString; }
        }
    }
}
