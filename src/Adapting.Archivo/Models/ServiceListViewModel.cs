
using System;
using System.Collections.Generic;
using Adapting.Archivo.Domain;
using Adapting.Core.Web.Models;

namespace Adapting.Archivo.Models
{
    public class ServiceListViewModel : NhListViewModel<Service>
    //public class ServiceListViewModel : ListViewModel<Service>
    {

        public string WorkflowState { get; set; }
        public string State { get; set; }
        public virtual IEnumerable<Document.Domain.Document> Documents { get; set; }
        /// <summary>
        /// Listado de ids de los contenedores que se quiren visualizar en el listado.
        /// </summary>
        public IEnumerable<Guid> ExternalGuids { get; set; }
    }

  
}
