namespace Adapting.Common.XmlRpc
{
    /// <summary>
    /// Enumeración de los códigos de error que proporciona la Api
    /// </summary>
    public enum ErrorCodes
    {
        /// <summary>
        /// Sesión no válida o caducada
        /// </summary>
        InvalidSession = -2,
        /// <summary>
        /// Nivel de acceso incorrecto, existen 3: CreateDocument, ViewDocument y EditDocument (código del documento)
        /// </summary>
        InvalidLevelAccess = -3,
        /// <summary>
        /// No tiene permisos para realizar la acción requerida
        /// </summary>
        InvalidPermissions = -4,
        /// <summary>
        /// Indica que la licencia de abox no es válida para utilizar la capturadora
        /// </summary>
        InvalidLicense = -5,
        /// <summary>
        /// No se ha indicado el código del documento
        /// </summary>
        MissingDocumentCode = -7,
        /// <summary>
        /// No existe ninguna transición del workflow con el nombre especificado
        /// </summary>
        InvalidTransitionName = -8,
        /// <summary>
        /// Ha fallado la guarda de la transición especificada
        /// </summary>
        GuardFailMessage = -9,
        /// <summary>
        /// La acción del workflow no se ha ejecutado
        /// </summary>
        NotExecutedAction = -10,
        /// <summary>
        /// Documento no encontrado
        /// </summary>
        DocumentNotFound = -11,
        /// <summary>
        /// Nivel de acceso no reconocido o código de documento inexistente
        /// </summary>
        AccessLevelError = -12,
        /// <summary>
        /// El usuario registrado no es super, partner o admin
        /// </summary>
        NotAdminAuthentication = -13,
        /// <summary>
        /// email inválido
        /// </summary>
        InvalidEmail = -14,
        /// <summary>
        /// No hay ningún usuario en la BD con ese email
        /// </summary>
        EmailNotRegistered = -15,
        /// <summary>
        /// 
        /// </summary>
        MissingLevelAccess = -16,
        /// <summary>
        /// falta el nombre de usuario o la contraseña
        /// </summary>
        MissingUsernameOrPassword = -17,
        /// <summary>
        /// nombre de usuario o contraseña inválidos
        /// </summary>
        InvalidUsernameOrPassword = -18,
        /// <summary>
        /// Campo no encontradi
        /// </summary>
        FieldNotFound = -19,
        /// <summary>
        /// falta el título del documento
        /// </summary>
        MissingDocumentTitle = -20,
        /// <summary>
        /// formato de fichero no soportado
        /// </summary>
        NotSupportedFileFormat = -21,
        /// <summary>
        /// tamaño máximo superado
        /// </summary>
        FileSizeExceeded = -22,
        /// <summary>
        /// nombre de fichero inválido
        /// </summary>
        InvalidFileName = -23,
        /// <summary>
        /// Se ha producido un error al guardar el fichero en disco
        /// </summary>
        SaveFileError = -24,
        /// <summary>
        /// falta el tipo documental
        /// </summary>
        MissingDocumentType = -25,
        /// <summary>
        /// falta carpeta
        /// </summary>
        MissingFolder = -26,
        /// <summary>
        /// Ya existe algún documento con ese código
        /// </summary>
        DuplicateDocumentCode = -27,
        /// <summary>
        /// El generador de códigos no ha devuelto ningún error
        /// </summary>
        CodeGeneratorError = -28,
        /// <summary>
        /// El tipo documental indicado no acepta versiones
        /// </summary>
        DocumentTypeNoVersionable = -29,
        /// <summary>
        /// Error en borrado de documento
        /// </summary>
        DeleteDocumentFailure = -30,
        /// <summary>
        /// No se reconoce el modo de entrada: input, output
        /// </summary>
        InvalidDocumentMode = -31,
        /// <summary>
        /// No hay ninguna entrada de configuración con ese código
        /// </summary>
        MissingConfigurationInput = -32,
        /// <summary>
        /// Indica que no se puede reemplazar el fichero principal de un record
        /// </summary>
        ReplaceFileForbiden = -33,
        /// <summary>
        /// carpeta no encontrada
        /// </summary>
        FolderNotFound = -34,
        /// <summary>
        /// Carpeta cerrada
        /// </summary>
        FolderIsClosed = -35,
        /// <summary>
        /// Falta el nombre
        /// </summary>
        MissingName = -36,
        /// <summary>
        /// Falta el tipo de carpeta
        /// </summary>
        MissingFolderType = -37,
        /// <summary>
        /// Indica que el código de la entidad está duplicado
        /// </summary>
        DuplicateCode = -38,
        /// <summary>
        /// Indica que la carpeta padre es válida
        /// </summary>
        InvalidParentFolder = -39,
        /// <summary>
        /// No se encuentra el workflow en abox
        /// </summary>
        WorkflowNotFound = -40,
        /// <summary>
        /// El fichero xml del workflow no se encuentra
        /// </summary>
        WorkflowFileNotFound = -41,
        /// <summary>
        /// Indica que el workflow está protegido, no se puede editar ni borrar
        /// </summary>
        WorkflowProtected = -42,
        /// <summary>
        /// No se encuentra la organización indicada
        /// </summary>
        MissingOrganization = -43,
        /// <summary>
        /// La organización padre no es válida
        /// </summary>
        InvalidParentOrganization = -44,
        /// <summary>
        /// No se ha indicado el tipo de organización
        /// </summary>
        MissingOrganizationType = -45,
        /// <summary>
        /// No se ha encontrado el expediente
        /// </summary>
        CaseFolderNotFound = -46,
        /// <summary>
        /// Todas las ubicaciones del expediente están rellenas (cardinalidad del hueco)
        /// </summary>
        AllCaseFolderLocationsFilled = -47,
        /// <summary>
        /// Falta el tipo de expediente
        /// </summary>
        MissingCaseFolderType = -48,
        /// <summary>
        /// falta expediente
        /// </summary>
        MissingCaseFolder = -49,
        /// <summary>
        /// Documento es record
        /// </summary>
        DocumentIsRecord = -50,
        /// <summary>
        /// Documento bloqueado
        /// </summary>
        LockedDocument = -51,
        /// <summary>
        /// No existe el hueco dentro del expediente
        /// </summary>
        MissingHolderOnCaseFolder = -52,
        /// <summary>
        /// Tipo documental bloqueado
        /// </summary>
        LockedDocumentType = -53,
        /// <summary>
        /// Se ha producido un error al guardar el valor del metadato
        /// </summary>
        InvalidFieldValue = -54
    }
}
