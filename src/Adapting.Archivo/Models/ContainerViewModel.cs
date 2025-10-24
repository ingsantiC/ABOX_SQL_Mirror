using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Models;
using Adapting.Network.Web.Models;
using Microsoft.Practices.ServiceLocation;
using MvcContrib.Pagination;
using NHibernate;
using NHibernate.Validator.Engine;

namespace Adapting.Archivo.Models 
{
    public class ContainerViewModel : BaseViewModel, IViewModel
    {
        public IEnumerable<Container> Containers { get; set; }
        public IList<Container> RootContainers { get; set; }
        public Guid Id { get; set; }
        public String Code { get; set; }
        public Container Item { get; set; }
        public IEnumerable<Adapting.Document.Domain.Document> Documents { get; set; }
        public IEnumerable<Adapting.Document.Domain.CaseFolder> CaseFolders { get; set; }
        public IEnumerable<Adapting.Document.Domain.Compress.FolderCompressed> FoldersCompressed { get; set; }
        public IPagination<Container> SubContainersPaged { get; set; }
        public IQueryOver<Container, Container> SubContainersQuery { get; set; }
        public ListInfo SubContainersListInfo { get; set; }
        public string Prefix { set; get; }
        /// <summary>
        /// Propiedad que indica que el explorador se cargará en un popup de selección de múltiples documentos
        /// </summary>
        public bool PopupMultiDocumentResult { get; set; }
        /// <summary>
        /// Propiedad que indica que el explorador se cargará en un popup de selección de múltiples contenedores
        /// </summary>
        public bool PopupMultiContainerResult { get; set; }
        public Service Service { get; set; }
        public IArchivoService ArchivoService { get; set; }
        /// <summary>
        /// Propiedad para obtener la lista de hijos que tiene el contedor actual
        /// </summary>
        public IEnumerable<Container> Childrens { get; set; }
        /// <summary>
        /// Propiedad para determinar la cantidad de documentos que queremos ver por 
        /// pantalla - 10-20-50-100
        /// </summary>
        public ListInfo DocumentPageInfo { get; set; }
        /// <summary>
        /// Propiedad para determinar la cantidad de contenedores que queremos ver por 
        /// pantalla - 10-20-50-100
        /// </summary>
        public ListInfo ContainerPageInfo { get; set; }
        public  CatalogFilter Filter { get; set; }
        /// <summary>
        /// Propiedad para Vaciar el Contenedor, desasociar documentos
        /// </summary>
        public List<ListAction> ClearContainerActionButtons { get; set; }
        public IList<Container> SelectedPathContainer { get; set; }
        public Func<Container, bool> ExcludeContainers { get; set; }
        public int InitImport { get; set; }
        public int BatchSizeImport { get; set; }
        public int TotalCaseFolders { get; set; }
        public List<ArchiveViewerEntity> ResultContents { get; set; }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            throw new NotImplementedException();
        }

        public ListInfo ListInfo { get; set; }

        public string FormAction
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Metodo para obtener el nombre de la entidad del documento cada documento que mostraremos en el listado, esto se realizara debido a que esta información es un metadato y no se puede acceder directamente.
        /// </summary>
        /// <param name="document"> docuemto a consultar la entidad</param>
        public string OrganizationName(Adapting.Document.Domain.Document document)
        {
            ArchivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
           return  ArchivoService.GetOrganizationName(document);

        } 

        public MvcHtmlString GetTitleCaseFolder(UrlHelper urlHelper, ArchiveViewerEntity casefolder)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.Append("<div class=\"nombresubcarpeta\" style=\"display: flex;\">");
            var pathImg = casefolder.Entity.Equals("Folder") ? urlHelper.Content("~/Content/Images/folder.gif") : urlHelper.Content("~/Content/Images/file.gif");
            stringBuilder.Append("<div style=\"margin-right: 1em;\">");
            stringBuilder.Append(string.Format("<img src=\"{0}\" width=\"25px\" alt=\"{1}\" title=\"{1}\" id=\"{2}_largeFilledContainerImage\">", pathImg, casefolder.Code, casefolder.Id));
            stringBuilder.Append("</div>");
            stringBuilder.Append(string.Format("<div style=\"word-break: break-all; width: 18em;\" class=\"ajaxExplore\" id=\"line-ContainerMultipleSelection_{1}\">{0}</div>", casefolder.Title, casefolder.Id));

            if (casefolder.IsInactive)
            {
                stringBuilder.Append("<div style=\"margin-left: 1em;\">");
                stringBuilder.Append(string.Format("<img src=\"{0}\" alt=\"{1}\" title=\"{1}\">", urlHelper.Content("~/Content/Images/Compress.png"), "Compactado"));
                stringBuilder.Append("</div>");
            }
            stringBuilder.Append("&nbsp;</div>");
            return MvcHtmlString.Create(stringBuilder.ToString());
        }
    }
}
