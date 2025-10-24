namespace Adapting.Network.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Core.Web.Settings;
    using Settings;

    [Registrar]
    public class SettingsRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For<IGlobalSettings>().ImplementedBy(typeof(GlobalSettings)).LifeStyle.HybridPerWebRequestTransient());
            Container.Register(Component.For<INetworkSettings>().ImplementedBy(typeof(NetworkSettings)).LifeStyle.HybridPerWebRequestTransient());
        }
    }
}
