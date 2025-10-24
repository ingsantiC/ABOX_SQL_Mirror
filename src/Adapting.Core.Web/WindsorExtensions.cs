namespace Adapting.Core.Web
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using Adapting.Common.Interfaces;
    using Binding;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;

    public static class WindsorExtensions
    {
        [Obsolete("Usar el ModuleManager")]
        public static IWindsorContainer RegisterModules(this IWindsorContainer container, IEnumerable<IModule> modules)
        {
            // TODO :: Falta registrar también los controllers

            return container;
        }
    }
}