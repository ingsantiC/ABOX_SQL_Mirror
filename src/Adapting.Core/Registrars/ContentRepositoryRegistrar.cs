namespace Adapting.Core.Registrars
{
    using Contents;
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Data;

    [Registrar]
    public class ContentRepositoryRegistrar : IRegistrar
    {
        /// <summary>
        /// Contenedor de Windsor de la aplicación
        /// </summary>
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For(typeof (IContentRepository<>)).ImplementedBy(typeof (NHContentRepository<>)));
            Container.Register(Component.For(typeof(IContentRepository<DownloadFile>)).ImplementedBy(typeof(NHDownloadFileRepository)));
        }
    }
}
