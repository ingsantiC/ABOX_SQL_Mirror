namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Core.Workflow.Actions;

    [Registrar(Priority = 5)]
    public class WorkflowActionRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IWorkflowAction>> WorkflowMethods { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            foreach (var method in WorkflowMethods)
            {
                Container.Register(Component.For(typeof (IWorkflowAction)).Named(method.Value.GetType().Name).ImplementedBy(method.Value.GetType()));
            }
        }
    }
}
