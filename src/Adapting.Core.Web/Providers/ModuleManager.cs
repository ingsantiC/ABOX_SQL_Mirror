namespace Adapting.Core.Web.Providers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Castle.MicroKernel;
    using Castle.MicroKernel.Registration;
    using Common.Interfaces;
    using Core.Web.Binding;

    public class ModuleManager : IModuleManager
    {
        private readonly IKernel kernel;

        public ModuleManager(IKernel kernel)
        {
            this.kernel = kernel;
        }

        public void LocateModules(string fileSpec)
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AppDomain.CurrentDomain.RelativeSearchPath);
            var assemblies = from a in Directory.GetFiles(path, fileSpec) select Path.GetFileNameWithoutExtension(a);

            foreach (var assemblyName in assemblies)
            {
                kernel.Register(
                    AllTypes.Of<IModule>()
                        .FromAssemblyNamed(assemblyName)
                        .WithService.FromInterface(typeof(IModule)));
            }
        }

        public IEnumerable<Type> RegisterModules()
        {
            var handlers = kernel.GetHandlers(typeof(IModule));
            var allValid = true;
            var moduleList = new List<Type>();

            foreach (var handler in handlers)
            {
                if (handler.CurrentState == HandlerState.WaitingDependency)
                {
                    allValid = false;
                    break;
                }

                var module = kernel.Resolve<IModule>(handler.ComponentModel.Name);

                this.RegisterModule(module);

                moduleList.Add(module.GetType());
            }

            if (!allValid)
            {
                throw new ApplicationException("Hay módulos con dependencias por resolver.");
            }

            return moduleList;
        }

        private void RegisterModule(IModule module)
        {
        }
    }
}
