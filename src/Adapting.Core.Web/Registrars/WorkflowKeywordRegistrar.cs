namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Interfaces;    

    /// <summary>
    /// Proveedor de MEF que importa todas las palabras clave
    /// </summary>
    [Registrar]
    public class WorkflowKeywordRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IWorkflowKeyword>> WorkflowKeywords { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }
       

        public void Register()
        {
            foreach (var keyword in WorkflowKeywords)
            {
                Container.Register(Component.For(typeof(IWorkflowKeyword)).Named(keyword.Value.GetType().Name).ImplementedBy(keyword.Value.GetType()));
            }
        }
    }
}
