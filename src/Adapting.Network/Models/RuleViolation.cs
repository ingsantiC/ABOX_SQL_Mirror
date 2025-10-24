namespace Adapting.Network.Web.Models
{
    using System;
    using System.Collections.Generic;

    internal interface IRuleEntity
    {
        List<RuleViolation> GetRuleViolations();
    }

    public class RuleViolation
    {
        public RuleViolation(string propertyName, object propertyValue, string errorMessage)
        {
            this.PropertyName = propertyName;
            this.PropertyValue = propertyValue;
            this.ErrorMessage = errorMessage;
        }

        public string PropertyName { get; private set; }
        public object PropertyValue { get; private set; }
        public string ErrorMessage { get; private set; }
    }

    public class RuleViolationException : Exception
    {
        public RuleViolationException(string message, List<RuleViolation> rules)
            : base(message)
        {
            this.RuleValidationIssues = rules;
        }

        public List<RuleViolation> RuleValidationIssues { get; private set; }
    }
}