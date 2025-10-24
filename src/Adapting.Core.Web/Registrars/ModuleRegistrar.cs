namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Interfaces;
    using MvcContrib.Castle;

    [Registrar]
    public class ModuleRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IModule, IModuleMetadata>> Modules { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            var moduleAssemblies = (from m in this.Modules select m.Value.GetType().Assembly).ToArray();

            Container.RegisterControllers(moduleAssemblies);

            foreach (var module in this.Modules)
            {
                module.Value.Init();
            }
        }
    }
}
