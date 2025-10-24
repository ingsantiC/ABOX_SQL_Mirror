namespace Adapting.Common.Registrars
{
    using System.ComponentModel.Composition;
    using Attributes;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Configuration;
    using Data;
    using Data.NH;
    using Interfaces;

    /// <summary>
    /// Registrador de repositorios de NHibernate. Registra el repositorio genérico.
    /// </summary>
    [Registrar]
    public class GenericRepositoryRegistrar : IRegistrar
    {
        /// <summary>
        /// Repositorio de módulos (no usa NHibernate)
        /// </summary>
        [Import]
        public IRepository<IModule> ModuleRepository { get; set; }

        /// <summary>
        /// Contenedor de Windsor de la aplicación
        /// </summary>
        [Import]
        public IWindsorContainer Container { get; set; }


        /// <summary>
        /// Registra los módulos
        /// </summary>
        public void Register()
        {
            Container.Register(
                Component.For(typeof (IRepository<>)).ImplementedBy(typeof (NHibernateBaseRepository<>)).Named(
                    "repository"));
            
            Container.Kernel.Register(Component.For<IRepository<IModule>>().Instance(ModuleRepository));
            
        }
    }
}
