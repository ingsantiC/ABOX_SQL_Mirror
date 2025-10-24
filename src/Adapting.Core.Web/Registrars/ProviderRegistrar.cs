namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Interfaces;

    [Registrar]
    public class ProviderRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IProvider>> Providers { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            foreach (var provider in this.Providers)
            {
                Container.Kernel.Register(Component.For(provider.Value.GetType()).Named(provider.Value.GetType().Name).Instance(provider.Value));
            }
        }
    }
}
