namespace Adapting.Common.Registrars
{
    using System.ComponentModel.Composition;
    using Attributes;
    using Configuration;
    using Data.NH;
    using Interfaces;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;

    /// <summary>
    /// Registra la instancia de IPersistentUtil
    /// </summary>
    [Registrar]
    public class NHPersistentRegistrar : IRegistrar
    {
        /// <summary>
        /// Contenedor Windsor de la aplicación.
        /// </summary>
        [Import]
        public IWindsorContainer Container { get; set; }

        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            Container.Register(Component.For<IPersistentUtil>().ImplementedBy<NHPersistentUtil>());
        }
    }
}
