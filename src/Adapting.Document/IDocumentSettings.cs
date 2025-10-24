namespace Adapting.Document
{
    using System;
    using Core.Web.Settings;

    public interface IDocumentSettings : ISettings
    {
        // TODO :: Extraer a los settings del FileRepository
        string[] SupportedDocumentExtensions { get; set; }

        bool OrderDocumentTypesByName { get; set; }

        bool HasDocumentWorkflow { get; set; }
        bool HasTasks { get; set; }
        bool HasCaseFolderWorkflow { get; set; }
        bool HasRelations { get; set; }
        bool HasVersions { get; set; }
        bool HasCaseFolders { get; set; }
        bool HasCaseFolderRelations { get; set; }

        bool OldVersionsAreAvailable { get; set; }

        string DocumentsCodeGenerator { get; set; }
        string CaseFoldersCodeGenerator { get; set; }
        string DocumentTypesCodeGenerator { get; set; }
        string FoldersCodeGenerator { get; set; }
        string CaseFolderTypesCodeGenerator { get; set; }

        bool HasRecords { get; set; }

        bool WriteFolderNameInCreateZipFolder { get; set; }

        string FiscalClosureDocumentTransitionName { get; set; }
        string FiscalClosureDocumentStateName { get; set; }
        string FiscalClosureWorkflowId { get; set; }

        bool IsDocumentRegistryEnabled { get; set; }

        // Obtiene o establece el último código de documento generado en abox
        string LastDocumentCode { get; set; }
        DateTime LastDocumentCodeDate { get; set; }
        /// <summary>
        /// Obtiene o establece el código del metadato donde se guarda la relación de una carpeta con la organización.
        /// </summary>
        string OrganizationFieldCode { get; set; }

        /// <summary>
        /// Muestra u oculta los enlaces de ver más carpetas cuando el número de carpetas es mayor al establecido en NumSubfolderOnBrowser
        /// </summary>
        bool IsEnabledSeeMoreOnBrowser { get; set; }

        /// <summary>
        /// Contiene los códigos de roles separados por comas para los que se no se mostrará el explorador de carpetas
        /// </summary>
        string HideFolderBrowserToRoles { get; set; }

        ///<summary>
        /// Muestra u oculta las opciones que aparecen en la ficha del documento que se utilizan para la visualización del documento con el template 
        ///</summary>
        bool ShowDocumentRenderViewFormOptions { get; set; }

        ///<summary>
        /// Ordena los huecos de un expediente en el orden en que se insertan los documentos
        ///</summary>
        bool OrderHoldersListToCreateDocumentDate { get; set; }

        ///<summary>
        /// Cambia el tipo documental automaticamente al entrar a un hueco de un expediente
        ///</summary>
        bool ChangeDocTypeOnHolder { get; set; }

        ///<summary>
        /// Código del metadato del folder que indica la transición que se ejecutará en los documentos
        ///</summary>
        string MetadataCodeForDocumentTransitions { get; set; }

        /// <summary>
        /// Expresión regular que indica la estructura de los tipos documentales de Entrada
        /// </summary>
        string ModeInRegularExpression { get; set; }

        /// <summary>
        /// Expresión regular que indica la estructura de los tipos documentales de Salida
        /// </summary>
        string ModeOutRegularExpression { get; set; }

        /// <summary>
        /// Expresión regular que indica la estructura de los tipos documentales Normales
        /// </summary>
        string ModeNormalRegularExpression { get; set; }

        /// <summary>
        /// Indica si el seleccionar Tipo en Alta rápida de documentos será por medio del árbol
        /// </summary>
        bool ChooseDocumentTypeByTree { get; set; }

        /// <summary>
        /// Lista de códigos de tipos documentales que se exportarán en el informe con el parámetro DownloadZip
        /// </summary>
        string DocumentTypesListInDownloadZip { get; set; }

        /// <summary>
        /// Tipo de carpeta utilizado en la creación de las carpetas personales de los ususrios.
        /// </summary>
        string FolderCodeToUserFolders { get; set; }

        /// <summary>
        /// Sugerencia de titulo segun tipo
        /// </summary>
        bool SuggestTittle { get; set; }

        /// <summary>
        /// Check para mostrar formato de los documentos
        /// </summary>
        bool ShowDocumentFormatInCasefolderContentsView { get; set; }


        /// <summary>
        /// Campo para contener el codigo del holder para referencias multiples
        /// </summary>
        string CodeHolderForReferenceMultiple { get; set; }

        /// <summary>
        /// Listado de propiedades a ocultar en el reporte de listado de mis Documentos
        /// </summary>
        string ListPropertiesHiddenForDocument { get; set; }

        /// <summary>
        /// Listado de propiedades a ocultar en el reporte de listado de mis Expediente
        /// </summary>
        string ListPropertiesHiddenForCaseFolder { get; set; }

        /// <summary>
        /// Check para ordenar documentos por fecha oficial en los expedientes
        /// </summary>
        bool OrderOfficialDate { get; set; }

        /// <summary>
        /// Check para mostrar pestaña visor en expedientes
        /// </summary>
        bool ShowFinderTab { get; set; }
        bool DownloadWithAnnexes { get; set; }

        /// <summary>
        /// Check para usar plugin de recalculo de permisos al momento de mover documentos
        /// </summary>
        bool RecalculatePermissionsMultipleMoveTo { get; set; }
        string CodeTransitionDocument { get; set; }
        /// <summary>
        /// Check para usar la confirmacion para eliminar documentos
        /// </summary>
        bool ConfirmDeleteDocument { get; set; }
    }
}
