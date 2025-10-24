namespace Adapting.Network.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Core.Web.Providers;
    using Providers;

    [Registrar]
    public class ProviderRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For(typeof (IModuleProvider)).ImplementedBy(typeof (ModuleProvider)));
        }
    }
}
