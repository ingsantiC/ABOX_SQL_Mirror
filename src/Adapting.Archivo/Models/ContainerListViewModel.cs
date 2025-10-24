using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Core.Contents;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Models.Tasks;

namespace Adapting.Archivo.Models
{
    public class ContainerListViewModel:  ListViewModel<Container>
    {
        public IList<Container> RootContainer { get; set; }
        public StaticContent DestinationContainer { get; set; }
        public StaticContent CurrentContainer { get; set; }
        public TasksListViewModel TaskListView { get; set; }
        public MvcHtmlString Logs { get; set; }
        public int Index { get; set; }
        public int Cantidad { get; set; }
        public int CantidadDocs { get; set; }
        public IList<EstructuraInforme> ItemsInforme { get; set; }
        public InformeFilter InformeFilter { get; set; }
        public string CodeBorrow { get; set; }
        /// <summary>
        /// Listado de ids de los contenedores que se quiren visualizar en el listado.
        /// </summary>
        public IEnumerable<Guid> ExternalGuids { get; set; }

        public class Clasep
        {
            public string pa{ get; set; }

        }

    }
}
