using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Models;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    using Adapting.Document.Domain;
    public class PendingDocumentListViewModel : ListViewModel<Document>
    {
        /// <summary>
        /// Propiedad para determinar la cantidad de documentos que queremos ver por 
        /// pantalla - 10-20-50-100
        /// </summary>
        public ListInfo DocumentPageInfo { get; set; }
        public bool ShowAll { get; set; }
        public Container RootContainer { get; set; }
        public string WorkFlowId { get; set; }
        public string State { get; set; }


        public bool IsArchived(Document document)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var archive = false;
            if (archivoService.GetContainer(document) != null)
            {
                archive = true;
            }
            return archive;
        }
        public Container GetContainer(Document document)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var container = archivoService.GetContainer(document);
            if ( container!= null)
            {
                return container;
            }
            return null; 
        }

        /// <summary>
        /// Metodo para obtener el nombre de la entidad del documento cada documento que mostraremos en el listado, esto se realizara debido a que esta información es un metadato y no se puede acceder directamente.
        /// </summary>
        /// <param name="document"> docuemto a consultar la entidad</param>
        public string OrganizationName(Document document)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return archivoService.GetOrganizationName(document);
        }
    }
}
