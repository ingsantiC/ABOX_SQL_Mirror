using System;
using NHibernate.Validator.Engine;

namespace Adapting.Common.Validation
{
    /// <summary>
    /// 
    /// </summary>
    [ValidatorClass(typeof(ValidCodeValidator))]
    public sealed class ValidCodeAttribute : Attribute, IRuleArgs
    {
        private string message = "{validator.validCode}";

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
