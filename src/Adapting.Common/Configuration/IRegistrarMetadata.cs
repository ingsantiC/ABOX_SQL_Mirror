namespace Adapting.Common.Configuration
{
    /// <summary>
    /// Metadatos de la interfaz <see cref="IRegistrar"/>.
    /// </summary>
    public interface IRegistrarMetadata
    {
        /// <summary>
        /// Establece la prioridad del registro. Si no se especifica debería ser 0. Cuanto mayor es el valor,
        /// más tarde se inicializará. 
        /// </summary>
        /// <value>La prioridad.</value>
        int Priority { get; }
    }
}
