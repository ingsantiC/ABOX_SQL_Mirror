namespace Adapting.Common.Exceptions
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;

    /// <summary>
    /// Excepción que se lanza cuando no se encuentra un recurso de traducción. Es útil si se filtra
    /// a través de ELMAH para detectar cadenas que faltan.
    /// </summary>
    [Serializable]
    public sealed class LocalizationNotFoundException : CommonException
    {
        private readonly string expression;

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="LocalizationNotFoundException" />.
        /// </summary>
        public LocalizationNotFoundException()
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="LocalizationNotFoundException" />.
        /// </summary>
        /// <param name="expression">Expresión buscada en los recursos.</param>
        public LocalizationNotFoundException(string expression)
            : base(string.Format(CultureInfo.InvariantCulture, "Localization resource '{0}' not found.", expression))
        {
            this.expression = expression;
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="LocalizationNotFoundException" />.
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="inner"></param>
        public LocalizationNotFoundException(string expression, Exception inner)
            : base(string.Format(CultureInfo.InvariantCulture, "Localization resource '{0}' not found.", expression), inner)
        {
        }

        /// <summary>
        /// Expresión de búsqueda en los recursos
        /// </summary>
        public string Expression { get { return expression; } }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue("expression", expression);
        }

        private LocalizationNotFoundException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
