namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Core.Workflow.Guards;

    [Registrar(Priority = 5)]
    public class WorkflowGuardRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IWorkflowGuard>> WorkflowGuards { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        public void Register()
        {
            foreach (var method in WorkflowGuards)
            {
                Container.Register(Component.For(typeof(IWorkflowGuard)).Named(method.Value.GetType().Name).ImplementedBy(method.Value.GetType()));
            }
        }
    }
}
