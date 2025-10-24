using System.Text.RegularExpressions;
using NHibernate.Validator.Engine;

namespace Adapting.Common.Validation
{
    /// <summary>
    /// Valida que el codigo no tenga caracteres no admitidos en la URL
    /// </summary>
    public class ValidCodeValidator : IValidator
    {
        public bool IsValid(object value, IConstraintValidatorContext constraintValidatorContext)
        {
            if (value == null || !(value is string))
            {
                return false;
            }
            //el signo # deberia desaparecer por que es un caracter reservado segun la W3C : https://tools.ietf.org/html/rfc3986#section-2.3
            Regex reg = new Regex(@"^[\w\d\@\.\-_\~\#]*[\w\d\@\-_\~\#]$", RegexOptions.IgnoreCase);
            return reg.IsMatch((string)value);
        }
    }
}
