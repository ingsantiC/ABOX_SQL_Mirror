namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Adapting.Document.Services;
    using Core.Web.Models;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    public class CaseFolderListViewModel : NhListViewModel<CaseFolder>
    {
        public string Format { get; set; }

        public bool CanNewCaseFolder { get; set; }

        /// <summary>
        /// Listado de ids de los expedientes que se quiren visualizar en el listado.
        /// </summary>
        public IEnumerable<Guid> ExternalGuids { get; set; }

        public bool IsShowColumn(string propierty, string listMetadataHidden)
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

        public string MetaKeyWords(IList<Adapting.Core.Portal.MetaTagListElement> metaKey)
        {
            string nameKeyword = string.Join(",", metaKey.Select(key => key.Code));
            return nameKeyword;
        }

        public string CaseFolderHolder(IList<CaseFolderHolder> holders)
        {
            string nameHolder = string.Join(",", holders.Select(holder => holder.CaseFolderElement.Name));
            return nameHolder;
        }

        public object ConvertIdVersionTrd(Guid Id) 
        {
            if (Id == null || Id == Guid.Empty) return "";

            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            var version = trdVersion.GetTrdVersion(Id);
            return  version.VersionLabel;
        }
        public string ConvertIdTrdEntityType(Guid id)
        {
            if (id == Guid.Empty) return "";

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var casefolderType = documentService.GetCaseFolderType(id);
            if (casefolderType == null) return "";
            return casefolderType.Code;
        }
    }
}
