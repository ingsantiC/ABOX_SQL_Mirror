namespace Adapting.Archivo.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Core.Data;
    using Data;
    using Domain;

    [Registrar]
    public class RepositoryRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For(typeof(IContentRepository<Service>)).ImplementedBy(typeof(NHServiceRepository)));
        }
    }
}
