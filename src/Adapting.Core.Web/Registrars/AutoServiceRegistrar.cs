namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Interfaces;

    [Registrar]
    public class AutoServiceRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IModule, IModuleMetadata>> Modules { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            foreach (var module in Modules)
            {
                var services = from t in module.Value.GetType().Assembly.GetTypes()
                               where t.IsClass && (from i in t.GetInterfaces() where i == typeof(IService) select i).Any()
                               select t;

                foreach (var service in services)
                {
                    var firstInterface = service.GetInterfaces().First();

                    System.Diagnostics.Debug.WriteLine(string.Format("Registrando servicio {0} como {1}.", service, firstInterface));

                    Container.Register(Component.For(firstInterface).ImplementedBy(service));
                }
            }
        }
    }
}
