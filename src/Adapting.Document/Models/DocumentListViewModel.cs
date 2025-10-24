using Adapting.Core.Metadata;

namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Core.Web.Models;
    using Domain;
    using Core.Contents;
    using System;
    using System.Linq;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Document.Services;

    public class DocumentListViewModel : NhListViewModel<Document>
    {
        public bool CanChangeDocumentTypeOnHolder { get; set; }

        /// <summary>
        /// Indica si el documento puede ser etiquetado
        /// </summary>
        public bool CanLabel { get; set; }


        /// <summary>
        /// Indica si se muestra padre del documento en el listado
        /// </summary>
        public bool ShowParent { get; set; }

        public StaticContent DestinationFolder { get; set; }
        public StaticContent CurrentFolder { get; set; }

        public Document DocumentToLink { get; set; }
        public bool Holder { get; set; }
        public Guid CaseFolderId { get; set; }
        public int CaseFolderElementId { get; set; }

        /// <summary>
        /// Listado de ids de los documentos que se quiren visualizar en el listado.
        /// </summary>
        public IEnumerable<Guid> ExternalGuids { get; set; }

        /// <summary>
        /// Indica si el usuario actual tiene permiso para editar documentos
        /// </summary>
        public bool CanEditDocuments { get; set; }

        /// <summary>
        /// Indica si se va a mover un documento a un expediente 
        /// </summary>
        public bool ReferenceHolders { get; set; }

        /// <summary>
        /// Indica si el tipo de documento se cambiará al agregarlo a un holder
        /// </summary>
        public bool ChangeDocumentTypeFromHolder { get; set; }

        public IList<CaseFolderHolder> Holders { get; set; }

        public bool UsingDocFree { get; set; }

        public DocumentType NewDocTypeToDocFree { get; set; }
        
        
        /// <summary>
        /// atributos para el cambio de tipo masivo
        /// </summary>
        public bool HasRelatedDocumentType { get; set; }

        public int RootEntityTypeLevel { get; set; }

        public int ResetEntityTypeTargetLevel { get; set; }

        public EntityTypeBase EntityTypeTarget { get; set; }
        
        public bool CanEditContent { get; set; }

        public bool Light { get; set; }

        public StaticContent ReportCsvFolder { get; set; }

        public DateTime? ReportCsvFromDate { get; set; }

        public DateTime? ReportCsvToDate { get; set; }

        public bool ReportCsvExportFields{ get; set; }
        public string SearchDateReportCsv { get; set; }

        public int SelectDocumentType { get; set; }



        public string FileAnnexesName(IList<File> FileAnnex)
        {
            string nameFile = string.Join(",", FileAnnex.Select(x => x.Name));
            return nameFile;
        }
        public  bool IsShowColumn(string propierty, string listMetadataHidden)
        {
            string[] listSplitMetadata = listMetadataHidden.Split(',');

            int indice = Array.IndexOf(listSplitMetadata, propierty);

            if (indice != -1)
            {
                return false;
            }
            else
            {
                return true;
            }

        }


        public object ConvertIdVersionTrd(Guid Id)
        {
            if (Id == null || Id == Guid.Empty) return "";

            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            var version = trdVersion.GetTrdVersion(Id);
            return version.VersionLabel;
        }
        public string ConvertIdTrdEntityType(Guid id)
        {
            if (id == Guid.Empty) return "";

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var documentType = documentService.GetDocumentType(id);
            if (documentType == null) return "";
            return documentType.Code;
        }

    }
}