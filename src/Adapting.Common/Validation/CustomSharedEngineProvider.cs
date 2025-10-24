namespace Adapting.Common.Validation
{
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// Está sacado de algún sitio. Devuelve el motor de validación registrado actualmente
    /// en el contenedor IoC.
    /// </summary>
    public class CustomSharedEngineProvider : ISharedEngineProvider
    {
        /// <summary>
        /// Provide the shared engine instance.
        /// </summary>
        /// <returns>The validator engine.</returns>
        public ValidatorEngine GetEngine()
        {
            return ServiceLocator.Current.GetInstance<ValidatorEngine>();
        }
    }
}