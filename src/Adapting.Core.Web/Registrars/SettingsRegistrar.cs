namespace Adapting.Core.Web.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Settings;

    [Registrar]
    public class SettingsRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For<ICookieContainer>().ImplementedBy(typeof(CookieContainer)).LifeStyle.HybridPerWebRequestTransient());
            Container.Register(Component.For<ISessionContainer>().ImplementedBy(typeof(SessionContainer)).LifeStyle.HybridPerWebRequestTransient());
            Container.Register(Component.For<IApplicationContainer>().ImplementedBy(typeof(ApplicationContainer)).LifeStyle.HybridPerWebRequestTransient());
            Container.Register(Component.For<ICoreSettings>().ImplementedBy(typeof(CoreSettings)).LifeStyle.HybridPerWebRequestTransient());
            Container.Register(Component.For<IMailSettings>().ImplementedBy(typeof(MailSettings)).LifeStyle.HybridPerWebRequestTransient());
        }
    }
}
