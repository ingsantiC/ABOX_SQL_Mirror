namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Binding;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Interfaces;

    [Registrar]
    public class AutoModelBinderRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IModule, IModuleMetadata>> Modules { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            foreach (var module in Modules)
            {
                var binders = from t in module.Value.GetType().Assembly.GetTypes()
                               where t.IsClass && (from i in t.GetInterfaces() where i == typeof(IFilteredModelBinder) select i).Any()
                               select t;

                foreach (var binder in binders)
                {
                    Container.Register(Component.For<IFilteredModelBinder>().ImplementedBy(binder));
                }
            }
        }
    }
}

