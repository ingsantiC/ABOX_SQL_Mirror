namespace Adapting.Common.Registrars
{
    using System;
    using System.ComponentModel.Composition;
    using Attributes;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Configuration;
    using Data.NH;
    using Interfaces;

    /// <summary>
    /// Registro del validador por defecto de entidades.
    /// </summary>
    [Registrar]
    public class EntityValidatorRegistrar : IRegistrar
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
            //var nhvEntityValidator 
            Container.Register(Component.For<IEntityValidator>().ImplementedBy<NHVEntityValidator>());
        }
    }
}
