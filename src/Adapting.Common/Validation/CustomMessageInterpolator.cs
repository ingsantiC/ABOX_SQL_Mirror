namespace Adapting.Common.Validation
{
    using System;
    using System.Globalization;
    using System.Reflection;
    using System.Resources;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Interpolador de mensajes de NHibernate Validator para obtener las traducciones de los recursos
    /// locales y no de los mensajes por defecto de NHibernate.
    /// </summary>
    public class CustomMessageInterpolator : IMessageInterpolator
    {
        private const string ResourceBaseName = "Adapting.Common.Properties.Validation";

        private readonly ResourceManager resMan;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomMessageInterpolator"/> class.
        /// </summary>
        public CustomMessageInterpolator()
        {
            this.resMan = new ResourceManager(ResourceBaseName, Assembly.GetExecutingAssembly());
        }

        /// <summary>
        /// Interpolates the specified info.
        /// </summary>
        /// <param name="info">The info.</param>
        /// <returns></returns>
        public string Interpolate(InterpolationInfo info)
        {
            info.Message = this.GetMessage(info.Message);

            return info.DefaultInterpolator.Interpolate(info);

        }

        private string GetMessage(string message)
        {
            // No es una plantilla
            if (!message.StartsWith("{", StringComparison.Ordinal) &&
                !message.EndsWith("}", StringComparison.Ordinal))
            {
                return message;
            }

            var resource = message.Substring(1, message.Length - 2);

            var m = this.resMan.GetString(resource, CultureInfo.CurrentCulture);

            if (string.IsNullOrEmpty(m))
            {
                // Devuelve el mensaje original
                return message;
            }

            return m;
        }
    }
}