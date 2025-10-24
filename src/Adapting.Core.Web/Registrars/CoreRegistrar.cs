namespace Adapting.Core.Web.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Core.Web.Providers;

    [Registrar]
    public class CoreRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For<IModuleManager>().ImplementedBy(typeof(ModuleManager)));
        }
    }
}
