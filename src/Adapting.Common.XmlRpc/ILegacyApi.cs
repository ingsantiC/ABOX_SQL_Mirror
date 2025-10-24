namespace Adapting.Common.XmlRpc
{
    using System;
    using System.ServiceModel;
    
    [Obsolete("La idea de esta clase era que las distintas apis de los módulos de abox la heredaran, pero xmlrpc no soporta la herencia, los métodos han de estar en la propia interfaz. No se utiliza.")]
    [ServiceContract]
    public interface ILegacyApi
    {
        /// <summary>
        /// Su objetivo es comprobar que el servidor y la versión del gestor documental son correctos,
        /// además de asegurar que la comunicación con el servicio Web es correcta.
        /// </summary>
        /// <returns>Devuelve una cadena que identifica el servidor y la versión.</returns>
        [OperationContract()]
        XmlRpcResult<string> IdentServidor();

        /// <summary>
        /// Obtiene información básica del servidor con el formato "campo1=valor1;campo2=valor2"
        /// campos: DateTime, Culture, AboxVersion
        /// </summary>        
        [OperationContract()]
        XmlRpcResult<string> GetServerInfo();

        /// <summary>
        /// La llamada a esta función es necesaria para la ejecución de todas las funciones del servicio web
        /// excepto la anterior (IdentServidor). Devuelve una cadena si la autorización es correcta que será
        /// utilizada para llamar al resto de funciones. En caso de error o que el usuario no disponga de
        /// acceso para realizar la operación solicitada, devuelve el valor -1.
        /// 
        /// El parámetro acceso puede tomar los siguientes valores:
        /// <ul>
        /// <li>{Create} - Para solicitar acceso a dar de alta una entidad</li>
        /// <li>{Query} - Para solicitar acceso a realizar consultas al gestor.</li>
        /// <li>Código de una entidad - Si se especifica un código de entidad existente se permitirá el acceso a realizar cambios en dicha entidad.</li>
        /// </ul>
        /// </summary>
        /// <param name="usuario">El login del usuario.</param>
        /// <param name="clave">La clave del usuario.</param>
        /// <param name="acceso">El parámetro acceso. Si se trata de un código, se puede indicar el tipo de entidad de la forma "folder#51321". Por defecto será "document".</param>        
        /// <returns>Un token de sesión para realizar el resto de llamadas.</returns>
        [OperationContract()]
        XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso);

        /// <summary>
        /// Comprueba si la sesión actual es válida, no ha expirado
        /// </summary>
        /// <param name="token">Token válido de la sesión actual</param>
        /// <returns>1 si la sesión es válida, código de error en caso contrario</returns>
        [OperationContract()]
        XmlRpcResult<int> IsValidSession(string token);

        /// <summary>
        /// Cambia el modo de sesión que se esta manteniendo, sin necesidad de tener que volver a logearse
        /// </summary>
        /// <param name="token">Token válido de la sesión actual</param>
        /// <param name="access">Tipo de acceso: {Create}, {Query} o el código del documento</param>
        /// <returns>Nuevo token válido para la sesión</returns>
        [OperationContract()]
        XmlRpcResult<string> ChangeSessionMode(string token, string access);

        /// <summary>
        /// Inicia la sesión en el servidor para el usuario que se indica en el parámetro email. Para autenticar al usuario del 
        /// email, el usuario que inicia sesión debe ser administrador (super, partner o admin).
        /// 
        /// El parámetro acceso puede tomar los siguientes valores:
        /// <ul>
        /// <li>{Create} - Para solicitar acceso a dar de alta documentos.</li>
        /// <li>{Query} - Para solicitar acceso a realizar consultas al gestor.</li>
        /// <li>Código de un documento - Si se especifica un código de documento existente se permitirá el acceso a realizar cambios en dicho documento.</li>
        /// </ul>
        /// </summary>
        /// <param name="adminUsername">Nombre de usuario de un administrador (super, partner o admin)</param>
        /// <param name="adminPassword">Contraseña del administrador</param>
        /// <param name="acceso">El parámetro acceso.</param>
        /// <param name="email">Dirección de correo del usuario que será autenticado</param>
        /// <returns>Devuelve una cadena si la autorización es correcta que será
        /// utilizada para llamar al resto de funciones. En caso de error o que el usuario no disponga de
        /// acceso para realizar la operación solicitada, devuelve el valor -1.</returns>
        [OperationContract()]
        XmlRpcResult<string> StartSesionByMail(string adminUsername, string adminPassword, string acceso, string email);

        /// <summary>
        /// En la sesión actual, se actualiza el valor del campo variable especificado. Cuando se llame a la
        /// función UpdateField se agregaran o modificarán los campos cuyo valor puede
        /// actualizarse con esta función. Para eliminar el valor de un campo basta con llamar a esta función
        /// con el argumento valor a cadena vacia.
        /// 
        /// NOTA: Los valores de los campos no se actualizarán hasta que se realice con éxito la llamada a la
        /// fucion ActualizarDocumento.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="fieldCode">El código del campo a actualizar.</param>
        /// <param name="value">El valor del campo a actualizar.</param>
        /// <returns>0 si no hay errores.</returns>
        [OperationContract()]
        XmlRpcResult<int> UpdateField(string token, string fieldCode, string value);

        /// <summary>
        /// Finaliza la sesión. Tras esta llamada ya no es posible utilizar el valor de pass para llamar a más
        /// funciones.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>0 si no hay ningún error.</returns>
        [OperationContract()]
        XmlRpcResult<int> CierraSesion(string token);

        /// <summary>
        /// Envia un correo electrónico desde abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada. El usuario autenticado debe ser super, partner o admin.</param>        
        /// <param name="recipient">Dirección de correo válida a la que se enviará el correo, o bien código de un usuario registrado</param>       
        /// <param name="subject">Asunto del correo</param>
        /// <param name="body">Cuerpo del correo</param>
        /// <returns>0 si no ha habido ningún error</returns>
        [OperationContract()]
        XmlRpcResult<int> SendMail(string token, string recipient, string subject, string body);

        /// <summary>
        /// Obtiene el idioma del usuario actual asociado al token
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns></returns>
        [OperationContract()]
        XmlRpcResult<string> GetUserLanguage(string token);

        /// <summary>
        /// Obtiene el valor de una entrada de configuración
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="key">Código de la entrada de configuración</param>
        /// <param name="section">Nombre de la sección en la que se encuentra la clave, generalmente se corresponde con el nombre del módulo</param>
        /// <returns>valor de la clave o -1 en caso de error</returns>
        [OperationContract()]
        XmlRpcResult<string> GetConfigurationValue(string token, string section, string key);
    }
}
