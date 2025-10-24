namespace Adapting.News.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;

    [Registrar]
    public class SettingsRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For<INewsSettings>().ImplementedBy(typeof(NewsSettings)).LifeStyle.HybridPerWebRequestTransient());
        }
    }
}
