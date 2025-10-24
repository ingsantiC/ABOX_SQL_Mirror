namespace Adapting.Common.Validation
{
    using Common.Culture;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Valida que un CultureString no este vacío
    /// </summary>
    public class NotEmptyCultureStringValidator : IValidator
    {
        /// <summary>
        /// Comprueba si el valor cumple las restricciones
        /// </summary>
        /// <param name="value"></param>
        /// <param name="constraintValidatorContext"></param>
        /// <returns></returns>
        public bool IsValid(object value, IConstraintValidatorContext constraintValidatorContext)
        {
            var cultureString = value as CultureString;

            if (cultureString != null)
            {
                return !string.IsNullOrEmpty(cultureString.ToString(cultureString.DefaultLanguage));
            }

            return false;
        }
    }
}
