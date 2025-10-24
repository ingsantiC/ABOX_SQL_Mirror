namespace Adapting.Common.Validation
{
    using System.Collections;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Valida que una lista está vacía o nula. Devuelve false en cualquiera de esos casos.
    /// </summary>
    public class NotEmptyListValidator : IValidator
    {
        /// <summary>
        /// Does the object/element pass the constraints
        /// </summary>
        /// <param name="value">Object to be validated</param>
        /// <param name="constraintValidatorContext">Context for the validator constraint</param>
        /// <returns>True if the instance is valid</returns>
        public bool IsValid(object value, IConstraintValidatorContext constraintValidatorContext)
        {
            var collection = value as ICollection;

            if (collection != null && collection.Count > 0)
            {
                return true;
            }

            return false;
        }
    }
}