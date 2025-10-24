namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using Domain;
    using MvcContrib.Pagination;
    using NHibernate;

    public class BrowserViewModel : BrowserViewModelBase
    {
        public bool CanLabel { get; set; }

        public string Code { get; set; }

        public bool AllowOnlyFolders { get; set; }
        public bool PopupDocumentResult { get; set; }
        public bool PopupMultiDocumentResult { get; set; }
        public bool PopupMultiCaseFolderResult { get; set; }

        public static string RelatedDocumentTypeFieldCode = "relatedDocumentType";
        public static string IsRelatedDocumentTypeFixedFieldCode = "isDocumentTypeFixed";
        public static string RelatedCaseFolderTypeFieldCode = "relatedCaseFolderType";
        public static string IsRelatedCaseFolderTypeFixedFieldCode = "isCaseFolderTypeFixed";

        public bool AllowSelectOnlyCaseFolders { get; set; }

        /// <summary>
        /// Si es true muestra un selector de documentos esperados de expedientes (Huecos)
        /// </summary>
        public bool PopupHolderSelector { get; set; }

        /// <summary>
        /// Si es true muestra el selector de un unico expediente en popup
        /// </summary>
        public bool SimpleCaseFolderResult { get; set; }

        public bool RelationsPopup { get; set; }
        public virtual Folder Item { get; set; }
        public Folder SelectedFolder { get; set; }
        public Document SelectedDocument { get; set; }

        public CaseFolderType caseFolderTypeFilter { get; set; }

        public bool PreventSelectClosedFolders { get; set; }

        /// <summary>
        /// Prefijo que se utilizará para que puedan convivir dos popups de exploradores en una misma página
        /// </summary>
        public string Prefix { get; set; }

        /// <summary>
        /// Obtiene/establece el nombre del popup.
        /// </summary>
        public string PopupName { get; set; }

        /// <summary>
        /// Indica si puede añadir hijos al contenido actual (se requiere Control Total)
        /// </summary>
        public bool CanAddChildren { get; set; }

        /// <summary>
        /// Indica si puede editar el contenido actual
        /// </summary>
        public bool CanEditContent { get; set; }

        public bool CanNewFolder { get; set; }
        public bool CanNewCaseFolder { get; set; }
        public bool CanNewDocument { get; set; }
        public bool CanCopyDocument { get; set; }

        // Indica si tiene permisos de acción sobre edición de documentos
        public bool CanEditDocuments { get; set; }
        public bool CanEditFolders { get; set; }

        public IQueryOver<Folder, Folder> SubFoldersQuery { get; set; }

        public IQueryOver<Document, Document> Documents { get; set; }

        public IQueryOver<Document,Document> DocumentsQuery { get; set; }

        public IPagination<Document> DocumentsPaged { get; set; }

        public Folder ExceptionFolder { get; set; }

        /// <summary>
        /// Indica si hay que ocultar el explorador para el usuario actual
        /// </summary>
        public bool HideBrowser { get; set; }

        public BrowserFilter Filter { get; set; }

        /// <summary>
        /// Obtiene/Establece el tipo documental relacionado al folder actual.
        /// </summary>
        /// <value>
        /// Tipo documental relacionado al folder actual.
        /// </value>
        public DocumentType CurrentRelatedDocumentType { get; set; }


        /// <summary>
        /// Obtiene/Establece si el tipo documental realcionado es fijo(no puede ser modificado).
        /// </summary>
        /// <value>
        /// 	<c>true</c> si el tipo documental relacionado es fijo; de lo contrario, <c>false</c>.
        /// </value>
        public bool IsCurrentRelatedDocumentTypeFixed { get; set; }

        /// <summary>
        /// Obtiene/Establece Tipo de expediente relacionado al folder actual.
        /// </summary>
        /// <value>
        /// Tipo de expediente relacionado al folder actual.
        /// </value>
        public CaseFolderType CurrentRelatedCaseFolderType { get; set; }

        /// <summary>
        /// Obtiene/Establece si la serie documental relacionada es fijo(no puede ser modificado).
        /// </summary>
        /// <value>
        /// 	<c>true</c> si la serie documental relacionado es fijo; de lo contrario, <c>false</c>.
        /// </value>
        public bool IsCurrentRelatedCasefolderTypeFixed { get; set; }

        /// <summary>
        /// Obtiene/Establece el modo relacionado al folder actual.
        /// </summary>
        /// <value>
        /// Modo relacionado al folder actual.
        /// </value>
        public DocumentRegistryMode CurrentRelatedMode { get; set; }

        /// <summary>
        /// obtiene el folder del metadato defaultFolderPopupSelected
        /// metadato usado para seleccionar carpeta inicial de los popup's de seleccion de carpeta
        /// </summary>
        /// <value>
        /// id y nombre del folder
        /// </value>
        public Dictionary<string, string> folderMetaDefault { get; set; }  

        /// <summary>
        /// Indica si se va a mostrar o no la división del listado de documentos
        /// </summary>
        public bool ShowDocumentList { get; set; }

        /// <summary>
        /// Indica si se va a mostrar o no la división de las subcarpetas y expedientes
        /// </summary>
        public bool ShowSubFoldersList { get; set; }

        /// <summary>
        /// Obtiene/Establece Tipo de expediente relacionado al folder actual.
        /// </summary>
        /// <value>
        /// Tipo de expediente relacionado al folder actual.
        /// </value>
        public dynamic RelationTypesGroup { get; set; }
    }
}
