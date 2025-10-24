namespace Adapting.Core.Web.Settings
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Membership;
    using Application;
    using Microsoft.Practices.ServiceLocation;

    public class GlobalSettings : IGlobalSettings
    {
        private readonly IConfigurationService configurationService;

        public static IGlobalSettings Current
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IGlobalSettings>();
            }
        }

        public GlobalSettings(IConfigurationService configurationService)
        {
            this.configurationService = configurationService;

            this.UpdateSettings();
        }

        public bool HasOrganizationGroups { get; set; }
        public bool HasOrganizations { get; set; }
        public bool HasOrganizationsHierarchy { get; set; }
        public bool AllowChangeEntityTypeUp { get; set; }
        public bool HasOrganizationTypes { get; set; }
        public bool HasUserGroups { get; set; }
        public bool HasUserTypes { get; set; }
        public int PageSize { get; set; }
        public string[] PaginationSizes { get; set; }
        public int ExplorerMaxLevel { get; set; }
        public int PasswordMinLength { get; set; }
        public int PasswordMaxLength { get; set; }

        public int NumMonthAllowResetStats { get; set; }

        public string Client { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        public string TwitterUser { get; set; }

        public string PartnerName { get; set; }
        public string PartnerSite { get; set; }

        public virtual string[] AvailableCultures { get; set; }
        public string CurrencyCulture { get; set; }

        public string SiteViewMode { get; set; }
        public string SiteUrl { get; set; }

        // TODO :: Extraer a los settings del FileRepository
        public int MaxFileSize { get; set; }
        public string[] SupportedExtensions { get; set; }
        public string[] SupportedImageExtensions { get; set; }
        public string[] SupportedMediaExtensions { get; set; }

        public string[] NotSupportedMimeTypes { get; set; }
        public string FieldPopupsUserSelection { get; set; }
        public string FieldsCodeGenerator { get; set; }
        public string SchemasCodeGenerator { get; set; }
        public string UserTypesCodeGenerator { get; set; }
        public string TaskCategoriesCodeGenerator { get; set; }
        public string OrganizationsCodeGenerator { get; set; }
        public string BannersCodeGenerator { get; set; }

        public int DaysToExpireTask { get; set; }
        public int DaysToShowAlarmTask { get; set; }
        public int DaysToKeepCookies { get; set; }
        public bool SendIcsByMailFromTaskNotification { get; set; }

        public int PasswordExpirationDays { get; set; }

        public string SiteUrlForJobs { get; set; }

        /// <summary>
        /// Envía una notificación periodica de todas las tareas expiradas
        /// </summary>
        public bool SendNotificationWhenATaskExpires { get; set; }

        /// <summary>
        /// Envía una notificación el día que expira una tarea
        /// </summary>
        public bool SendAlarmTaskNotification { get; set; }

        public bool EnableCaptureDownloads { get; set; }

        public bool ShowCultureSelector { get; set; }

        public bool ShowOrganizationsTreeDropDownList { get; set; }

        public bool HasUserComments { get; set; }

        public bool ShowMySpace { get; set; }

        /// <summary>
        /// Indica el nombre de la imagen que se muestra en el error 500 amigable
        /// </summary>
        public string Error500Image { get; set; }

        /// <summary>
        /// Indica el identificador de la etiqueta html donde se aplicará fancybox por jquery. 
        /// El comportamiento de este identificador se define en FancyBoxLib.js
        /// </summary>
        public string FancyBoxCssId { get; set; }

        /// <summary>
        /// Indica si se va a mostrar una imagen en el error 404 amigable. Se muestra la imagen que tiene definido el sitio web o la imagen por defecto.
        /// </summary>
        public bool Show404Image { get; set; }

        public bool ShowVersion { get; set; }

        public int FailedAttemptNumber { get; set; }

        public int FoldersPageSize { get; set; }

        public string[] FoldersPaginationSizes { get; set; }

        public string[] SupportedIndexedExtensions { get; set; }

        ///<summary>
        /// Permite avanzar y retroceder el estado de un contenido automaticamente (Forward = .F y Back = .B)
        ///</summary>
        public bool ShowGoForwardOrBacKToState { get; set; }

        ///<summary>
        /// Indica si los ficheros se indexaran siempre (Al actualizar cualquier dato del documento)
        ///</summary>
        public bool IndexFilesEver { get; set; }

        public string ReportDocumentsCodeBeforeMassiveTransitions { get; set; }
        public string ReportDocumentsCodeAfterMassiveTransitions { get; set; }
        public string ReportCaseFoldersCodeBeforeMassiveTransitions { get; set; }
        public string ReportCaseFoldersCodeAfterMassiveTransitions { get; set; }

        ///<summary>
        /// Indica si se usará la papelera de riclaje.
        ///</summary>
        public bool UseRecycleBin { get; set; }

        public string EulaWebPage { get; set; }
        public int CaseFolderVolumeSize { get; set; }

        /// <summary>
        /// Optiene o establece el numero de subfoders que se muestran en los arboles de carpetas y organizaciones del explorador.
        /// </summary>
        public int NumSubfolderOnBrowser { get; set; }


        public string TaskMassAction { get; set; }
        public string ListMetadataForTask { get; set; }
        public string ListMetadataHiddenForTask { get; set; }

        /// <summary>
        /// Check para mostrar fecha oficial en los documentos
        /// </summary>
        public bool ShowOfficialDate { get; set; }

        /// <summary>
        /// Check para mostrar accion generar stikert en expedientes
        /// </summary>
        public bool ShowGenerateStikertCaseFolders { get; set; }

        public int ExplorerMaxLevelEntityType { get; set; }


        public string CodeGenerateKeywordsNetwork { get; set; }
        public List<Role> RoleForComment { get; set; }

        /// <summary>
        /// Check para saber si recalcular permisos en Expedientes o carpetas
        /// </summary>
        public bool DoNotRecalculatePermissions { get; set; }

        /// <summary>
        /// Check para ejecutar visualizar menu de reportes que funcionan con la vista de tareas
        /// </summary>
        public bool ReportViewerForTask { get; set; }

        /// <summary>
        /// Check para ejecutar visualizar menu de reportes que funcionan con la vista de tareas
        /// </summary>
        public bool SelectInactiveUser { get; set; }

        /// <summary>
        /// Campo para añadir el codigo del tipo documental para comentarios - ticket #5377
        /// </summary>
        public string DocumentTypeForComment { get; set; }

        /// <summary>
        /// Check para buscar en el inactivo o no
        /// </summary>
        public bool SearchInactive { get; set; }

        /// <summary>
        /// Campo pa añadir los codigos de los metadatos de las organizaciones
        /// </summary>
        public string MetadataForOrganization { get; set; }

        /// <summary>
        /// Campo para indicar si se agrega la firma a la galeria de documentos
        /// </summary>
        public bool IsAddSignatureDocumentGallery { get; set; }

        public void UpdateSettings()
        {
            var settings = (from entry in this.configurationService.FindAllConfigurationEntries()
                            where entry.Section == "Network"
                            select entry).ToDictionary(e => e.Keyword, e => e);

            this.HasOrganizationGroups = settings["OrganizationGroups"].GetValueAsBool();
            this.HasOrganizations = settings["Organizations"].GetValueAsBool();
            this.HasOrganizationsHierarchy = settings["OrganizationsHierarchy"].GetValueAsBool();
            this.AllowChangeEntityTypeUp = settings["AllowChangeEntityTypeUp"].GetValueAsBool();
            this.HasOrganizationTypes = settings["OrganizationTypes"].GetValueAsBool();
            this.HasUserGroups = settings["UserGroups"].GetValueAsBool();
            this.HasUserTypes = settings["UserTypes"].GetValueAsBool();
            this.PageSize = settings["PageSize"].GetValueAsInt();
            this.PaginationSizes = settings["PaginationSizes"].GetValueAsString().Split(',');
            this.ExplorerMaxLevel = settings["ExplorerMaxLevel"].GetValueAsInt();
            this.NumSubfolderOnBrowser = settings["NumSubfoldersOnBrowser"].GetValueAsInt();
            this.PasswordMinLength = settings["PasswordMinLength"].GetValueAsInt();
            this.PasswordMaxLength = settings["PasswordMaxLength"].GetValueAsInt();
            this.PasswordExpirationDays = settings["PasswordExpirationDays"].GetValueAsInt();
            this.NumMonthAllowResetStats = settings["NumMonthAllowResetStats"].GetValueAsInt();

            this.Client = settings["Client"].GetValueAsString();
            this.Address = settings["AddressClient"].GetValueAsString();
            this.PhoneNumber = settings["PhoneNumber"].GetValueAsString();
            this.TwitterUser = settings["TwitterUser"].GetValueAsString();

            this.PartnerName = settings["PartnerName"].GetValueAsString();
            this.PartnerSite = settings["PartnerSite"].GetValueAsString();

            this.MaxFileSize = settings["MaxFileSize"].GetValueAsInt();
            this.SupportedExtensions = settings["SupportedExtensions"].GetValueAsString().Split(',');
            this.SupportedImageExtensions = settings["SupportedImageExtensions"].GetValueAsString().Split(',');
            this.SupportedMediaExtensions = settings["SupportedMediaExtensions"].GetValueAsString().Split(',');
            this.NotSupportedMimeTypes = settings["NotSupportedMimeTypes"].GetValueAsString().Split(',');

            this.AvailableCultures = settings["AvailableCultures"].GetValueAsString().Split(',');
            this.CurrencyCulture = settings["CurrencyCulture"].GetValueAsString();

            this.SiteViewMode = settings["SiteViewMode"].GetValueAsString();
            this.SiteUrl = settings["SiteUrl"].GetValueAsString();

            this.FieldPopupsUserSelection = settings["FieldPopupsUserSelection"].GetValueAsString();

            this.FieldsCodeGenerator = settings["FieldsCodeGenerator"].GetValueAsString();
            this.SchemasCodeGenerator = settings["SchemasCodeGenerator"].GetValueAsString();
            this.UserTypesCodeGenerator = settings["UserTypesCodeGenerator"].GetValueAsString();
            this.TaskCategoriesCodeGenerator = settings["TaskCategoriesCodeGenerator"].GetValueAsString();
            this.OrganizationsCodeGenerator = settings["OrganizationsCodeGenerator"].GetValueAsString();
            this.BannersCodeGenerator = settings["BannersCodeGenerator"].GetValueAsString();

            this.DaysToExpireTask = settings["DaysToExpireTask"].GetValueAsInt();
            this.DaysToShowAlarmTask = settings["DaysToShowAlarmTask"].GetValueAsInt();
            this.DaysToKeepCookies = settings["DaysToKeepCookies"].GetValueAsInt();
            this.SendNotificationWhenATaskExpires = settings["SendNotificationWhenATaskExpires"].GetValueAsBool();
            this.SendAlarmTaskNotification = settings["SendAlarmTaskNotification"].GetValueAsBool();
            this.SiteUrlForJobs = settings["SiteUrlForJobs"].GetValueAsString();
            this.SendIcsByMailFromTaskNotification = settings["SendIcsByMailFromTaskNotification"].GetValueAsBool();

            this.EnableCaptureDownloads = settings["EnableCaptureDownloads"].GetValueAsBool();

            this.ShowCultureSelector = settings["ShowCultureSelector"].GetValueAsBool();

            this.ShowOrganizationsTreeDropDownList = settings["ShowOrganizationsTreeDropDownList"].GetValueAsBool();
            this.HasUserComments = settings["UserComments"].GetValueAsBool();
            this.Error500Image = settings["Error500Image"].GetValueAsString();

            this.ShowMySpace = settings["MySpace"].GetValueAsBool();

            this.FancyBoxCssId = settings["FancyBoxCssId"].GetValueAsString();
            this.Show404Image = settings["Show404Image"].GetValueAsBool();

            this.ShowVersion = settings["ShowVersion"].GetValueAsBool();
            this.FailedAttemptNumber = settings["FailedAttemptNumber"].GetValueAsInt();

            this.FoldersPageSize = settings["FoldersPageSize"].GetValueAsInt();
            this.FoldersPaginationSizes = settings["FoldersPaginationSizes"].GetValueAsString().Split(',');

            this.SupportedIndexedExtensions = settings["SupportedIndexedExtensions"].GetValueAsString().Split(',');

            this.ShowGoForwardOrBacKToState = settings["ShowGoForwardOrBacKToState"].GetValueAsBool();
            this.IndexFilesEver = settings["IndexFilesEver"].GetValueAsBool();

            ReportDocumentsCodeBeforeMassiveTransitions = settings["ReportDocumentsCodeBeforeMassiveTransitions"].GetValueAsString();
            ReportDocumentsCodeAfterMassiveTransitions = settings["ReportDocumentsCodeAfterMassiveTransitions"].GetValueAsString();
            ReportCaseFoldersCodeBeforeMassiveTransitions = settings["ReportCaseFoldersCodeBeforeMassiveTransitions"].GetValueAsString();
            ReportCaseFoldersCodeAfterMassiveTransitions = settings["ReportCaseFoldersCodeAfterMassiveTransitions"].GetValueAsString();

            this.UseRecycleBin = settings["UseRecycleBin"].GetValueAsBool();

            this.EulaWebPage = settings["EulaWebPage"].GetValueAsString();

            this.CaseFolderVolumeSize = settings.ContainsKey("CaseFolderVolumeSize") ? settings["CaseFolderVolumeSize"].GetValueAsInt() : 0;
            this.TaskMassAction = settings["TaskMassAction"].GetValueAsString();
            this.ListMetadataForTask = settings["ListMetadataForTask"].GetValueAsString();
            this.ShowOfficialDate = settings["ShowOfficialDate"].GetValueAsBool();
            this.CodeGenerateKeywordsNetwork = settings["CodeGenerateKeywordsNetwork"].GetValueAsString();
            this.ShowGenerateStikertCaseFolders = settings["ShowGenerateStikertCaseFolders"].GetValueAsBool();

            this.RoleForComment = settings["RoleForComment"].GetValueAsRoleLinkComment();
            this.ExplorerMaxLevelEntityType = settings["ExplorerMaxLevelEntityType"].GetValueAsInt();
            this.DoNotRecalculatePermissions = settings["DoNotRecalculatePermissions"].GetValueAsBool();
            this.ReportViewerForTask = settings["ReportViewerForTask"].GetValueAsBool();
            this.SelectInactiveUser = settings["SelectInactiveUser"].GetValueAsBool();
            this.ListMetadataHiddenForTask = settings["ListMetadataHiddenForTask"].GetValueAsString();
 			this.DocumentTypeForComment = settings["DocumentTypeForComment"].GetValueAsString(); 
 			this.SearchInactive = settings["SearchInactive"].GetValueAsBool();
            this.MetadataForOrganization = settings["MetadataForOrganization"].GetValueAsString();
            this.IsAddSignatureDocumentGallery = settings["IsAddSignatureDocumentGallery"].GetValueAsBool();
        }
    }
}