using System.Security.Principal;
using Adapting.Archivo.Domain;
using Adapting.Core.Workflow;

namespace Adapting.Archivo.Workflow
{
    public class ServiceWorkflowContext: WorkflowContextBase
    {
        public ServiceWorkflowContext(Service service, IPrincipal user)
            : base(null, null, user)
        {
            this.Service = service;
            this.Content = service;
        }

        public ServiceWorkflowContext(string state, string transition, Service service, IPrincipal user)
            : base(state, transition, user)
        {
            this.Service = service;
            this.Content = service;
        }

        /// <summary>
        /// Obsolete: utilizar el content de WorkflowContextBase
        /// </summary> 
        public Service Service { get; set; }
    }
}
