namespace Adapting.Common.Configuration
{
    using System.ComponentModel.Composition.Hosting;
    using System.Linq;
    using Attributes;
    using Util;

    /// <summary>
    /// Métodos de extensión del <see cref="CompositionContainer"/> de MEF.
    /// </summary>
    public static class CompositionContainerExtensions
    {
        /// <summary>
        /// Registra los elementos de implementan el atributo <see cref="RegistrarAttribute"/> ordenados
        /// por prioridad de menor a mayor.
        /// </summary>
        /// <param name="provider">El contenedor MEF.</param>
        public static void RegisterComponents(this ExportProvider provider)
        {
            var registrars = from lazy in provider.GetExports<IRegistrar, IRegistrarMetadata>()
                             orderby lazy.Metadata.Priority ascending
                             select lazy;
            
            registrars.Each(r => r.Value.Register());
        }
    }
}
