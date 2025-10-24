namespace Adapting.Core.Metadata
{
    using System;
    using Common;
    using Common.Culture;
    using NHibernate.Validator.Constraints;

    public abstract class ListElementBase : PersistentObject, ICloneable
    {
        /// <summary>
        /// Gets or sets the value of the element.
        /// </summary>
        /// <value>The value.</value>
        public virtual CultureString Value { get; set; }

        /// <summary>
        /// Gets or sets the position of the element in the list.
        /// </summary>
        /// <value>The position.</value>
        public virtual int Position { get; set; }

        public override string ToString()
        {
            return this.Value.SingleString;
        }

        /// <summary>
        /// Gets or sets a single reference
        /// </summary>
        [DomainSignature]
        [NotNullNotEmpty]
        public virtual string Code { get; set; }

        public virtual object Clone()
        {
            var copy = new ListElement { Value = this.Value, Position = this.Position, Code = this.Code };

            return copy;
        }
    }
}
