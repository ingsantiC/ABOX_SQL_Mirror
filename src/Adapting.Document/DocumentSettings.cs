namespace Adapting.Document
{
    using System;
    using Core.Application;
    using Microsoft.Practices.ServiceLocation;

    public class DocumentSettings : IDocumentSettings
    {
        private const string Section = "Document";

        private IConfigurationService configurationService;

        public static IDocumentSettings Current
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IDocumentSettings>();
            }
        }

        public string[] SupportedDocumentExtensions { get; set; }

        public bool OrderDocumentTypesByName { get; set; }

        public bool HasDocumentWorkflow { get; set; }
        public bool HasCaseFolderWorkflow { get; set; }
        public bool HasVersions { get; set; }
        public bool HasRelations { get; set; }
        public bool HasCaseFolders { get; set; }
        public bool HasTasks { get; set; }
        public bool HasCaseFolderRelations { get; set; }

        public bool OldVersionsAreAvailable { get; set; }

        public string DocumentsCodeGenerator { get; set; }
        public string CaseFoldersCodeGenerator { get; set; }
        public string DocumentTypesCodeGenerator { get; set; }
        public string CaseFolderTypesCodeGenerator { get; set; }

        public string FoldersCodeGenerator { get; set; }

        public bool HasRecords { get; set; }

        public string FiscalClosureDocumentTransitionName { get; set; }
        public string FiscalClosureDocumentStateName { get; set; }
        public string FiscalClosureWorkflowId { get; set; }

        public string LastDocumentCode { get; set; }

        public DateTime LastDocumentCodeDate { get; set; }

        public string OrganizationFieldCode { get; set; }

        /// <summary>
        /// Muestra u oculta los enlaces de ver más carpetas cuando el número de carpetas es mayor al establecido en NumSubfolderOnBrowser
        /// </summary>
        public bool IsEnabledSeeMoreOnBrowser { get; set; }

        public string HideFolderBrowserToRoles { get; set; }

        ///<summary>
        /// Muestra u oculta las opciones que aparecen en la ficha del documento que se utilizan para la visualización del documento con el template 
        ///</summary>
        public bool ShowDocumentRenderViewFormOptions { get; set; }

        public bool WriteFolderNameInCreateZipFolder { get; set; }

        /// <summary>
        /// Indica si esta habilitado el registro de E/S de documentos
        /// </summary>
        public bool IsDocumentRegistryEnabled { get; set; }

        ///<summary>
        /// Ordena los huecos de un expediente en el orden en que se insertan los documentos
        ///</summary>
        public bool OrderHoldersListToCreateDocumentDate { get; set; }

        ///<summary>
        /// Cambia el tipo documental automaticamente al entrar a un hueco de un expediente
        ///</summary>
        public bool ChangeDocTypeOnHolder { get; set; }

        ///<summary>
        /// Código del metadato del folder que indica la transición que se ejecutará en los documentos
        ///</summary>
        public string MetadataCodeForDocumentTransitions { get; set; }

        /// <summary>
        /// Expresión regular que indica la estructura de los tipos documentales de Entrada
        /// </summary>
        public string ModeInRegularExpression { get; set; }

        /// <summary>
        /// Expresión regular que indica la estructura de los tipos documentales de Salida
        /// </summary>
        public string ModeOutRegularExpression { get; set; }

        /// <summary>
        /// Expresión regular que indica la estructura de los tipos documentales Normales
        /// </summary>
        public string ModeNormalRegularExpression { get; set; }

        /// <summary>
        /// Indica si el seleccionar Tipo en Alta rápida de documentos será por medio del árbol
        /// </summary>
        public bool ChooseDocumentTypeByTree { get; set; }

        /// <summary>
        /// Lista de códigos de tipos documentales que se exportarán en el informe con el parámetro DownloadZip
        /// </summary>
        public string DocumentTypesListInDownloadZip { get; set; }

        /// <summary>
        /// Tipo de carpeta utilizado en la creación de las carpetas personales de los ususrios.
        /// </summary>
        public string FolderCodeToUserFolders { get; set; }

        /// <summary>
        /// Sugerencia de titulo segun tipo
        /// </summary>
        public bool SuggestTittle { get; set; }

        public bool ShowDocumentFormatInCasefolderContentsView { get; set; }
        public string CodeHolderForReferenceMultiple { get; set; }
        public bool OrderOfficialDate { get; set; }

        public bool DownloadWithAnnexes { get; set; }

        /// <summary>
        /// Listado de propiedades a ocultar en el reporte de listado de mis Documentos
        /// </summary>
        public string ListPropertiesHiddenForDocument { get; set; }

        /// <summary>
        /// Listado de propiedades a ocultar en el reporte de listado de mis Expediente
        /// </summary>
        public string ListPropertiesHiddenForCaseFolder { get; set; }

        public bool ShowFinderTab { get; set; }

        public bool RecalculatePermissionsMultipleMoveTo { get; set; }

        public string CodeTransitionDocument { get; set; }
        public bool ConfirmDeleteDocument { get; set; }

        public DocumentSettings(IConfigurationService configurationService)
        {
            this.configurationService = configurationService;
            this.UpdateSettings();
        }

        public void UpdateSettings()
        {
            this.SupportedDocumentExtensions = this.configurationService.GetStringValue(Section, "SupportedDocumentExtensions").Split(',');
            this.HasDocumentWorkflow = this.configurationService.GetBoolValue(Section, "DocumentWorkflow");
            this.HasTasks = this.configurationService.GetBoolValue(Section, "Tasks");
            this.HasCaseFolderWorkflow = this.configurationService.GetBoolValue(Section, "CaseFolderWorkflow");
            this.HasRelations = this.configurationService.GetBoolValue(Section, "Relations");
            this.HasVersions = this.configurationService.GetBoolValue(Section, "Versions");
            this.HasCaseFolders = this.configurationService.GetBoolValue(Section, "CaseFolders");
            this.HasCaseFolderRelations = this.configurationService.GetBoolValue(Section, "HasCaseFolderRelations");
            this.OldVersionsAreAvailable = this.configurationService.GetBoolValue(Section, "OldVersionsAreAvailable");
            this.DocumentsCodeGenerator = this.configurationService.GetStringValue(Section, "DocumentsCodeGenerator");
            this.CaseFoldersCodeGenerator = this.configurationService.GetStringValue(Section, "CaseFoldersCodeGenerator");
            this.DocumentTypesCodeGenerator = this.configurationService.GetStringValue(Section, "DocumentTypesCodeGenerator");
            this.CaseFolderTypesCodeGenerator = this.configurationService.GetStringValue(Section, "CaseFolderTypesCodeGenerator");
            this.FoldersCodeGenerator = this.configurationService.GetStringValue(Section, "FoldersCodeGenerator");
            this.HasRecords = this.configurationService.GetBoolValue(Section, "Records");
            this.WriteFolderNameInCreateZipFolder = this.configurationService.GetBoolValue(Section, "WriteFolderNameInCreateZipFolder");
            this.FiscalClosureWorkflowId = this.configurationService.GetStringValue(Section, "FiscalClosureWorkflowId");
            this.FiscalClosureDocumentStateName = this.configurationService.GetStringValue(Section, "FiscalClosureDocumentState");
            this.FiscalClosureDocumentTransitionName = this.configurationService.GetStringValue(Section, "FiscalClosureDocumentTransitionName");
            this.LastDocumentCode = this.configurationService.GetStringValue(Section, "LastDocumentCode");
            this.LastDocumentCodeDate = this.configurationService.GetDateTimeValue(Section, "LastDocumentCodeDate");
            this.IsDocumentRegistryEnabled = this.configurationService.GetBoolValue(Section, "IsDocumentRegistryEnabled");
            this.OrganizationFieldCode = this.configurationService.GetStringValue(Section, "OrganizationFieldCode");
            this.HideFolderBrowserToRoles = this.configurationService.GetStringValue(Section, "HideFolderBrowserToRoles");
            this.IsEnabledSeeMoreOnBrowser = this.configurationService.GetBoolValue(Section, "IsEnabledSeeMoreOnBrowser");
            this.ShowDocumentRenderViewFormOptions = this.configurationService.GetBoolValue(Section, "ShowDocumentRenderViewFormOptions");
            this.OrderHoldersListToCreateDocumentDate = this.configurationService.GetBoolValue(Section, "OrderHoldersListToCreateDocumentDate");
            this.OrderDocumentTypesByName = this.configurationService.GetBoolValue(Section, "OrderDocumentTypesByName");
            this.ChangeDocTypeOnHolder = this.configurationService.GetBoolValue(Section, "ChangeDocTypeOnHolder");
            this.MetadataCodeForDocumentTransitions = this.configurationService.GetStringValue(Section, "MetadataCodeForDocsTransitions");
            this.ModeInRegularExpression = this.configurationService.GetStringValue(Section, "ModeInRegularExpression");
            this.ModeOutRegularExpression = this.configurationService.GetStringValue(Section, "ModeOutRegularExpression");
            this.ModeNormalRegularExpression = this.configurationService.GetStringValue(Section, "ModeNormalRegularExpression");
            this.ChooseDocumentTypeByTree = this.configurationService.GetBoolValue(Section, "ChooseDocumentTypeByTree");
            this.DocumentTypesListInDownloadZip = this.configurationService.GetStringValue(Section, "DocumentTypesListInDownloadZip");
            this.FolderCodeToUserFolders = this.configurationService.GetStringValue(Section, "FolderCodeToUserFolders");
            this.SuggestTittle = this.configurationService.GetBoolValue(Section, "SuggestTitleContent");
            this.ShowDocumentFormatInCasefolderContentsView = this.configurationService.GetBoolValue(Section, "ShowDocumentFormatInCasefolderContentsView");
            this.OrderOfficialDate = this.configurationService.GetBoolValue(Section, "OrderOfficialDate");
            this.CodeHolderForReferenceMultiple = this.configurationService.GetStringValue(Section, "CodeHolderForReferenceMultiple");
            this.ShowFinderTab = this.configurationService.GetBoolValue(Section, "ShowFinderTab");
            this.DownloadWithAnnexes = this.configurationService.GetBoolValue(Section, "DownloadWithAnnexes");
            this.ListPropertiesHiddenForDocument = this.configurationService.GetStringValue(Section, "ListPropertiesHiddenForDocument");
            this.ListPropertiesHiddenForCaseFolder = this.configurationService.GetStringValue(Section, "ListPropertiesHiddenForCaseFolder");
            this.RecalculatePermissionsMultipleMoveTo = this.configurationService.GetBoolValue(Section, "RecalculatePermissionsMultipleMoveTo");
            this.CodeTransitionDocument = this.configurationService.GetStringValue(Section, "CodeTransitionDocument");
            this.ConfirmDeleteDocument = this.configurationService.GetBoolValue(Section, "ConfirmDeleteDocument");
        }
    }
}
