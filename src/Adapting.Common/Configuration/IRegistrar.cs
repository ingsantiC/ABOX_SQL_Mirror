namespace Adapting.Common.Configuration
{
    /// <summary>
    /// Las implementaciones de esta interfaz se cargarán al inicializar la aplicación.
    /// </summary>
    public interface IRegistrar
    {
        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        void Register();
    }
}
