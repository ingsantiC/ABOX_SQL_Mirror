namespace Adapting.Core.Web.Registrars
{
    using System.ComponentModel.Composition;
    using Application;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;

    [Registrar]
    public class ServicesRegistrar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            Container.Register(Component.For<IDataService>().ImplementedBy(typeof(DataService)).LifeStyle.PerWebRequest);
        }
    }
}
