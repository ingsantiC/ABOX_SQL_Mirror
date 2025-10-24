
namespace Adapting.Common.Registrars
{
    using System.ComponentModel.Composition;
    using Attributes;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Configuration;

    /// <summary>
    /// Registrar que se encarga de añadir el <see cref="IConfigurator" /> al contenedor.
    /// </summary>
    [Registrar]
    public class ConfiguratorRegistrar : IRegistrar
    {
        /// <summary>
        /// Configurador a registrar.
        /// </summary>
        [Import]
        public IConfigurator Configurator { get; set; }

        /// <summary>
        /// Contenedor de Windsor de la aplicación.
        /// </summary>
        [Import]
        public IWindsorContainer Container { get; set; }

        /// <summary>
        /// Registra el configurador
        /// </summary>
        public void Register()
        {
            Container.Kernel.Register(Component.For<IConfigurator>().Instance(Configurator));
        }
    }
}
