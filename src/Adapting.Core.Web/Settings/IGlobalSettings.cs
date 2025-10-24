using Adapting.Core.Membership;
using System.Collections.Generic;

namespace Adapting.Core.Web.Settings
{
    public interface IGlobalSettings : ISettings
    {
        bool HasOrganizationGroups { get; set; }
        bool HasOrganizations { get; set; }
        bool HasOrganizationsHierarchy { get; set; }
        bool AllowChangeEntityTypeUp { get; set; }
        bool HasOrganizationTypes { get; set; }
        bool HasUserGroups { get; set; }
        bool HasUserTypes { get; set; }
        int PageSize { get; set; }
        string[] PaginationSizes { get; set; }
        int ExplorerMaxLevel { get; set; }
        int PasswordMinLength { get; set; }
        int PasswordMaxLength { get; set; }

        int NumMonthAllowResetStats { get; set; }

        string TwitterUser { get; set; }

        string Client { get; set; }
        string Address { get; set; }
        string PhoneNumber { get; set; }

        string PartnerName { get; set; }
        string PartnerSite { get; set; }

        string[] AvailableCultures { get; set; }
        string CurrencyCulture { get; set; }

        string SiteViewMode { get; set; }
        string SiteUrl { get; set; }

        // TODO :: Extraer a los settings del FileRepository
        int MaxFileSize { get; set; }
        string[] SupportedExtensions { get; set; }
        string[] SupportedImageExtensions { get; set; }
        string[] SupportedMediaExtensions { get; set; }
        string[] NotSupportedMimeTypes { get; set; }
        string FieldPopupsUserSelection { get; set; }
        /// <summary>
        /// Obtiene o establece el generador de códigos para los campos
        /// </summary>
        string FieldsCodeGenerator { get; set; }

        /// <summary>
        /// Obtiene o establece el generador de códigos para los esquemas
        /// </summary>
        string SchemasCodeGenerator { get; set; }

        /// <summary>
        /// Obtiene o establece el generador de códigos para los tipos de usuario
        /// </summary>
        string UserTypesCodeGenerator { get; set; }

        /// <summary>
        /// Obtiene o establece el generador de códigos para las categorías de las noticias
        /// </summary>
        string TaskCategoriesCodeGenerator { get; set; }

        /// <summary>
        /// Obtiene o establece el generador de códigos para las organizaciones
        /// </summary>
        string OrganizationsCodeGenerator { get; set; }

        /// <summary>
        /// Obtiene o establece el generador de códigos para los banners
        /// </summary>
        string BannersCodeGenerator { get; set; }

        /// <summary>
        /// Número de días en los que caducará una tarea
        /// </summary>
        int DaysToExpireTask { get; set; }

        /// <summary>
        /// Número de días que se mostrará una tarea antes de que caduque
        /// </summary>
        int DaysToShowAlarmTask { get; set; }

        /// <summary>
        /// Número de días que se guardaran las variables en cookies
        /// </summary>
        int DaysToKeepCookies { get; set; }

        /// <summary>
        /// Adjuntar archivo ical para agendar la tarea.
        /// </summary>
        bool SendIcsByMailFromTaskNotification { get; set; }

        /// <summary>
        /// Días restantes para la caducidad de la contraseña. Menor que 1 será ilimitado.
        /// </summary>
        int PasswordExpirationDays { get; set; }

        /// <summary>
        /// Los IJobs no tienen HttpContext, por lo que es necesario configurar la url raíz para utilizarlo en estas tareas. Por ejemplo en SendAlarmTaskJob.
        /// </summary>
        string SiteUrlForJobs { get; set; }

        /// <summary>
        /// Indica si se enviará una notificación periodica de recordatorio de las tareas expiradas que no estén realizada
        /// </summary>
        bool SendNotificationWhenATaskExpires { get; set; }

        /// <summary>
        /// Envía una notificación el día que expira una tarea
        /// </summary>
        bool SendAlarmTaskNotification { get; set; }

        /// <summary>
        /// Indica si estarán disponibles las demos de captura de office para descargarlas
        /// </summary>
        bool EnableCaptureDownloads { get; set; }

        /// <summary>
        /// Indica si se mostrará un selector de idiomas para cambiar de idioma en la interfaz
        /// </summary>
        bool ShowCultureSelector { get; set; }

        /// <summary>
        /// Indica si se van a cargar todas las organizaciones en un combo jerarquico (disminuye el rendimiento con muchas organizaciones)
        /// </summary>
        bool ShowOrganizationsTreeDropDownList { get; set; }

        /// <summary>
        /// Indica si los usuarios registrados pueden añadir comentarios a los contenidos
        /// </summary>
        bool HasUserComments { get; set; }

        /// <summary>
        /// Indica el nombre de la imagen que se muestra en el error 500 amigable
        /// </summary>
        string Error500Image { get; set; }

        /// <summary>
        /// Indica si se va a mostrar Mi espacio en la aplicación
        /// </summary>
        bool ShowMySpace { get; set; }

        /// <summary>
        /// Indica el identificador de la etiqueta html donde se aplicará fancybox por jquery. 
        /// El comportamiento de este identificador se define en FancyBoxLib.js
        /// </summary>
        string FancyBoxCssId { get; set; }

        /// <summary>
        /// Indica si se va a mostrar una imagen en el error 404 amigable. Se muestra la imagen que tiene definido el sitio web o la imagen por defecto.
        /// </summary>
        bool Show404Image { get; set; }

        /// <summary>
        /// Indica si se va a mostrar la version de abox en "footer".
        /// </summary>
        bool ShowVersion { get; set; }

        int FailedAttemptNumber { get; set; }

        /// <summary>
        /// Indica si el tamaño de pagina de los folders.
        /// </summary>        
        int FoldersPageSize { get; set; }

        /// <summary>
        /// Indica todos los tamaños de las paginas de los folders.
        /// </summary>
        string[] FoldersPaginationSizes { get; set; }

        string[] SupportedIndexedExtensions { get; set; }

        ///<summary>
        /// Permite avanzar y retroceder el estado de un contenido automaticamente (Forward = .F y Back = .B)
        ///</summary>
        bool ShowGoForwardOrBacKToState { get; set; }

        ///<summary>
        /// Indica si los ficheros se indexaran siempre (Al actualizar cualquier dato del documento)
        ///</summary>
        bool IndexFilesEver { get; set; }

        string ReportDocumentsCodeBeforeMassiveTransitions { get; set; }
        string ReportDocumentsCodeAfterMassiveTransitions { get; set; }
        string ReportCaseFoldersCodeBeforeMassiveTransitions { get; set; }
        string ReportCaseFoldersCodeAfterMassiveTransitions { get; set; }

        ///<summary>
        /// Indica si se usará la papelera de riclaje.
        ///</summary>
        bool UseRecycleBin { get; set; }

        string EulaWebPage { get; set; }

        int CaseFolderVolumeSize { get; set; }

        /// <summary>
        /// Optiene o establece el numero de subfoders que se muestran en los arboles de carpetas y orgazaciones del explorador.
        /// </summary>
        int NumSubfolderOnBrowser { get; set; }

        string TaskMassAction { get; set; }
        string ListMetadataForTask { get; set; }
        string ListMetadataHiddenForTask { get; set; }
        /// <summary>
        /// Check para mostrar fecha oficial en los documentos
        /// </summary>
        bool ShowOfficialDate { get; set; }
        /// <summary>
        /// Check para mostrar accion generar stikert en expedientes
        /// </summary>
        bool ShowGenerateStikertCaseFolders { get; set; }

        string CodeGenerateKeywordsNetwork { get; set; }

        int ExplorerMaxLevelEntityType { get; set; }

        List<Role> RoleForComment { get; set; }
        /// <summary>
        /// Check para saber si recalcular permisos en Expedientes o carpetas
        /// </summary>
        bool DoNotRecalculatePermissions { get; set; }

        /// <summary>
        /// Check para ejecutar visualizar menu de reportes que funcionan con la vista de tareas
        /// </summary>
        bool ReportViewerForTask { get; set; }

        /// <summary>
        /// Check para ejecutar visualizar menu de reportes que funcionan con la vista de tareas
        /// </summary>
        bool SelectInactiveUser { get; set; }

        /// <summary>
        /// Campo para añadir el codigo del tipo documental para comentarios - ticket #5377
        /// </summary>
        string DocumentTypeForComment { get; set; }

        /// <summary>
        /// Check para buscar en el inactivo o no
        /// </summary>
        bool SearchInactive { get; set; }


        /// <summary>
        /// Campo pa añadir los codigos de los metadatos de las organizaciones
        /// </summary>
        string MetadataForOrganization { get; set; }

        /// <summary>
        /// Campo para indicar si se agrega la firma a la galeria de documentos
        /// </summary>
        bool IsAddSignatureDocumentGallery { get; set; }
    }
}