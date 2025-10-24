namespace Adapting.Common.Validation
{
    using System;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Especifica que se valide que la fecha es correcta independientemente de que sea futura o pasada
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    [ValidatorClass(typeof(ValidDateValidator))]
    public sealed class ValidDateAttribute : Attribute, IRuleArgs
    {
        private string message = "{validator.validDate}";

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