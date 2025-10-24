namespace Adapting.Common.Validation
{
    using System;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Valida que una fecha sea correcta, independientemente de si es pasada o futura.
    /// </summary>
    public class ValidDateValidator : IValidator
    {
        /// <summary>
        /// Does the object/element pass the constraints
        /// </summary>
        /// <param name="value">Object to be validated</param>
        /// <param name="constraintValidatorContext">Context for the validator constraint</param>
        /// <returns>True if the instance is valid</returns>
        public bool IsValid(object value, IConstraintValidatorContext constraintValidatorContext)
        {
            if (value == null || !(value is DateTime))
            {
                return false;
            }
            
            if (((DateTime)value).Year < 1900 || ((DateTime)value).Year > 2099)
            {
                return false;
            }

            return true;
        }
    }
}