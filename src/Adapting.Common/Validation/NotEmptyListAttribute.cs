namespace Adapting.Common.Validation
{
    using System;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Especifica que se debe validar que la lista no esté vacía.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [ValidatorClass(typeof(NotEmptyListValidator))]
    public sealed class NotEmptyListAttribute : Attribute, IRuleArgs
    {
        private string message = "{validator.notEmptyList}";

        /// <summary>
        /// Gets or sets the message to show when the rule is not satisfied.
        /// </summary>
        /// <value>The message to show.</value>
        public string Message
        {
            get { return this.message; }
            set { this.message = value; }
        }
    }
}