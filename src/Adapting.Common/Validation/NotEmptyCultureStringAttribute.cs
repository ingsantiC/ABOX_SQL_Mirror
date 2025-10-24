namespace Adapting.Common.Validation
{
    using System;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Especifica que se debe validar que el campo CultureString no esté vacío.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [ValidatorClass(typeof(NotEmptyCultureStringValidator))]
    public sealed class NotEmptyCultureStringAttribute : Attribute, IRuleArgs
    {
        private string message = "{validator.notEmptyCultureString}";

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
