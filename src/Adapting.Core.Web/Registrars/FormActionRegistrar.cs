namespace Adapting.Core.Web.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Forms.Actions;
    using System;
    using System.Collections.Generic;

    [Registrar(Priority = 5)]
    public class FormActionRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IFormAction>> FormActions { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            foreach (var action in FormActions)
            {
                Container.Register(Component.For(typeof(IFormAction)).Named(action.Value.GetType().Name).ImplementedBy(action.Value.GetType()));
            }
        }
    }
}
