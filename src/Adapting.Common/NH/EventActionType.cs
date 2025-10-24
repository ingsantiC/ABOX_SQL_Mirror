namespace Adapting.Common.NH
{
    using NHibernate.Type;

    /// <summary>
    /// Tipo de acciones de los eventos
    /// </summary>
    public enum EventAction
    {
        /// <summary>
        /// Creación de entidades
        /// </summary>
        Create,

        /// <summary>
        /// Actualización de entidades
        /// </summary>
        Update,

        /// <summary>
        /// Borrado de entidades
        /// </summary>
        Delete,

        /// <summary>
        /// Acceso a entidades
        /// </summary>
        View,

        /// <summary>
        /// Envio de mail
        /// </summary>
        SendMail,

        /// <summary>
        /// Mover una entidad de un contenedor a otro (Ejem: cambiar un documento de carpeta)
        /// </summary>
        Move, 

        /// <summary>
        /// Crear una copia de una entidad
        /// </summary>
        Copy,

        /// <summary>
        /// Crear zip de anexos principales de los documentos
        /// </summary>
        CreateZip,

        /// <summary>
        /// Alta de archivos a un documento
        /// </summary>
        UploadFile,

        /// <summary>
        /// Eliminación de archivos a un documento
        /// </summary>
        RemoveFile,

        /// <summary>
        /// Acceso no autorizado a un contenido
        /// </summary>
        AccessDenied,

        /// <summary>
        /// Anular cierre del expediente
        /// </summary>
        AvoidClousure,

        /// <summary>
        /// Anular archivado del expediente
        /// </summary>
        AvoidArchive,

        /// <summary>
        /// Anular cierre con indice del expediente
        /// </summary>
        AvoidRecord,

        /// <summary>
        /// Desbloquear contenido
        /// </summary>
        Unlock,

        /// <summary>
        /// Referenciar documento desde un holder de un expediente
        /// </summary>
        Reference,

        /// <summary>
        /// Exportar una entidad
        /// </summary>
        Export,

        /// <summary>
        /// Importar una entidad
        /// </summary>
        Import,

        /// <summary>
        /// Importación avanzada
        /// </summary>
        AdvancedImport,

        /// <summary>
        /// Ejecutar un informe
        /// </summary>
        ExecuteReport,

        /// <summary>
        /// No recalcula permisos
        /// </summary>
        NotRecalculatePermissions,


        /// <summary>
        /// Importar TrdPermission
        /// </summary>
        ImportTrdPermission,


         /// <summary>
         /// Importar Worflow
         /// </summary>
        ImportWorkflow,

        /// <summary>
        /// Importar TrdData (All Entitys)
        /// </summary>
        ImportTrdData
    }

    /// <summary>
    /// Tipo de datos para persistir el tipo de acción en NHibernate
    /// </summary>
    public class EventActionType : EnumStringType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EventActionType"/> class.
        /// </summary>
        public EventActionType() : base(typeof(EventAction), 255)
        {
        }
    }
}