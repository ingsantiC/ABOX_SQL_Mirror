using System.ComponentModel.Composition;
using Adapting.Common.Attributes;
using Adapting.Common.Configuration;
using Adapting.Common.Providers;
using Castle.MicroKernel.Registration;
using Castle.Windsor;

namespace Adapting.Archivo.Registrars
{
    [Registrar]
    public class SettingsRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(
                Component.For<IArchivoSettings>().ImplementedBy(typeof (ArchivoSettings)).LifeStyle.PerWebRequest);
            FileRepositoryRegistry.AddRepository(ArchivoModule.ContainersRepository, ArchivoModule.ContainersRepository);
        }
    }
}
