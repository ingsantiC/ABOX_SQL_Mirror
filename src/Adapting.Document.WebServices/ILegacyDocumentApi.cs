namespace Adapting.Document.WebServices
{
    using System;
    using System.ServiceModel;
    using Common.XmlRpc;

    /// <summary>
    /// Este contrato contiene las funciones que se implementan en la interfaz XML-RPC para hacer compatibles
    /// los sistemas de captura existentes.
    /// </summary>
    [ServiceContract]
    public interface ILegacyDocumentApi
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        XmlRpcResult<string> GetFileStream(string token, string code, string version, string file);
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        XmlRpcResult<string> CreateContact(string token, string type, string tipoIdentificacion, string numIdentificacion, string name, string lastname, string email, string address, string country, string phone, string cellPhone, string enabled,
            string nickName, string senderName, string jobTitle, string birthday, string location, string website, string sector, string externalId);
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        XmlRpcResult<string> ConsultContact(string token, string type, string idOrCode);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        XmlRpcResult<string> EditContact(string token, string type, string idOrCode, string tipoIdentificacion, string numIdentificacion, string name, string lastname, string email, string address, string country, string phone, string cellPhone, string enabled,
            string nickName, string senderName, string jobTitle, string birthday, string location, string website, string sector, string externalId);

        /// <summary>
        /// Su objetivo es comprobar que el servidor y la versión del gestor documental son correctos,
        /// además de asegurar que la comunicación con el servicio Web es correcta.
        /// </summary>
        /// <returns>Devuelve una cadena que identifica el servidor y la versión.</returns>
        [OperationContract]
        XmlRpcResult<string> IdentServidor();

        /// <summary>
        /// Obtiene información básica del servidor con el formato "campo1=valor1;campo2=valor2"
        /// campos: DateTime, Culture, AboxVersion
        /// </summary>        
        [OperationContract]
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
        /// <param name="rememberMe">Indica si alargará la sesión actual para que no caduque en el timeout por defecto de la sesión</param>
        /// <param name="deviceToLogin">Sistema desde el cual se esta conectado</param>
        /// <returns>Un token de sesión para realizar el resto de llamadas.</returns>
        [OperationContract]
        XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe, string deviceToLogin);

        /// <summary>
        /// Comprueba si la sesión actual es válida, no ha expirado
        /// </summary>
        /// <param name="token">Token válido de la sesión actual</param>
        /// <returns>1 si la sesión es válida, código de error en caso contrario</returns>
        [OperationContract()]
        XmlRpcResult<int> IsValidSession(string token);

        /// <summary>
        /// Registra un usuario en abox para que pueda hacer autologina a través de una url (Caduca su sesión en 24h)
        /// </summary>        
        /// <param name="token">Token válido para la sesión actual</param>         
        /// <param name="userToLogIn">Nombre de usuario </param>     
        /// <returns>Token con el que el usuario podrá hacer login pasándoselo en la url</returns>
        [OperationContract()]
        XmlRpcResult<string> AutoLogIn(string token, string userToLogIn);

        /// <summary>
        /// Cambia el modo de sesión que se esta manteniendo, sin necesidad de tener que volver a logearse
        /// </summary>
        /// <param name="token">Token válido de la sesión actual</param>
        /// <param name="access">Tipo de acceso: {Create}, {Query} o el código del documento</param>
        /// <returns>Nuevo token válido para la sesión</returns>
        [OperationContract]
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
        [OperationContract]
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
        [OperationContract]
        XmlRpcResult<int> UpdateField(string token, string fieldCode, string value);

        /// <summary>
        /// Finaliza la sesión. Tras esta llamada ya no es posible utilizar el valor de pass para llamar a más
        /// funciones.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>0 si no hay ningún error.</returns>
        [OperationContract]
        XmlRpcResult<int> CierraSesion(string token);

        /// <summary>
        /// Envia un correo electrónico desde abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada. El usuario autenticado debe ser super, partner o admin.</param>        
        /// <param name="recipient">Dirección de correo válida a la que se enviará el correo, o bien código de un usuario registrado</param>       
        /// <param name="subject">Asunto del correo</param>
        /// <param name="body">Cuerpo del correo</param>
        /// <returns>0 si no ha habido ningún error</returns>
        [OperationContract]
        XmlRpcResult<int> SendMail(string token, string recipient, string subject, string body);

        /// <summary>
        /// Obtiene el idioma del usuario actual asociado al token
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns></returns>
        [OperationContract]
        XmlRpcResult<string> GetUserLanguage(string token);

        /// <summary>
        /// Crea una nueva version del documento
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada. El usuario autenticado debe ser super, partner o admin.</param>        
        /// <param name="document">id o codigo del documento</param>       
        /// <param name="filename">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="bytearry_archivo">Array de bytes con el fichero en Base64.</param>
        /// <param name="versionNumber">Cuerpo del correo</param>
        /// <param name="active">version activa</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        [OperationContract]
        XmlRpcResult<string> CreateDocumentVersion(string token, string document, string filename, byte[] bytearry_archivo, string versionNumber, bool active, string description);

        /// <summary>
        /// Obtiene el valor de una entrada de configuración
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="key">Código de la entrada de configuración</param>
        /// <param name="section">Nombre de la sección en la que se encuentra la clave, generalmente se corresponde con el nombre del módulo</param>
        /// <returns>valor de la clave o -1 en caso de error</returns>
        [OperationContract]
        XmlRpcResult<string> GetConfigurationValue(string token, string section, string key);

        /// <summary>
        /// Devuelve una cadena XML con el listado de los tipos documentales a los que se tiene acceso
        /// para dar de alta documentos. La estructura del XML es la misma que la que tendría un DataSet
        /// de .NET y es la siguiente:
        /// <code><![CDATA[
        ///   <dsDocument xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
        ///     <TiposDocumentales>
        ///       <idtipo>6</idtipo>
        ///       <codigotipo>010212</codigotipo>
        ///       <nombre>Factura proveedor</nombre>
        ///       <idpadre></idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///     </TiposDocumentales>
        ///     <TiposDocumentales>
        ///       <idtipo>11</idtipo>
        ///       <codigotipo>030102</codigotipo>
        ///       <nombre>Plano</nombre>
        ///       <idpadre>2</idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///     </TiposDocumentales>
        ///     <TiposDocumentales>
        ///       <idtipo>13</idtipo>
        ///       <codigotipo>030214</codigotipo>
        ///       <nombre>Contrato</nombre>
        ///       <idpadre>1</idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///     </TiposDocumentales>
        ///   </dsDocument>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>El XML de respuesta</returns>
        [Obsolete("Utilizar la función FindAllEntityTypes indicando como parámetro la entidad 'document'")]
        [OperationContract]
        XmlRpcResult<string> TiposDocumentalesDisponibles(string token);

        /// <summary>
        /// Obtiene en una estructura xml todos los tipos de la entidad solicitada
        /// Ejemplo para listado de tipos documentales:
        /// <code><![CDATA[
        ///   <dsDocument xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
        ///     <TiposDocumentales>
        ///       <idtipo>6</idtipo>
        ///       <codigotipo>010212</codigotipo>
        ///       <nombre>Factura proveedor</nombre>
        ///       <idpadre></idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///       <codMetadatosObl>00102,00201,00304</codMetadatosObl>
        ///       <codMetadatos>00102,00201,00304,00405</codMetadatos>
        ///     </TiposDocumentales>
        ///     <TiposDocumentales>
        ///       <idtipo>11</idtipo>
        ///       <codigotipo>030102</codigotipo>
        ///       <nombre>Plano</nombre>
        ///       <idpadre>2</idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///       <codMetadatosObl>00506,00607,00708</codMetadatosObl>
        ///       <codMetadatos>00506,00607,00708,00809</codMetadatos>
        ///     </TiposDocumentales>
        ///     <TiposDocumentales>
        ///       <idtipo>13</idtipo>
        ///       <codigotipo>030214</codigotipo>
        ///       <nombre>Contrato</nombre>
        ///       <idpadre>1</idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///       <codMetadatosObl>00910,01011,01112</codMetadatosObl>
        ///       <codMetadatos>00910,01011,01112,01213</codMetadatos>
        ///     </TiposDocumentales>
        ///   </dsDocument>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="entity">Entidad de la que se quieren obtener los tipos (document, casefolder o folder)</param>
        /// <returns>El XML de respuesta</returns>
        [OperationContract]
        XmlRpcResult<string> FindAllEntityTypes(string token, string entity);

        /// <summary>
        /// /// Obtiene en una estructura xml todos los tipos de la entidad solicitada por usuario
        /// Ejemplo para listado de tipos documentales:
        /// <code><![CDATA[
        ///   <dsDocument xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
        ///     <TiposDocumentales>
        ///       <idtipo>6</idtipo>
        ///       <codigotipo>010212</codigotipo>
        ///       <nombre>Factura proveedor</nombre>
        ///       <idpadre></idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///       <codMetadatosObl>00102,00201,00304</codMetadatosObl>
        ///       <codMetadatos>00102,00201,00304,00405</codMetadatos>
        ///     </TiposDocumentales>
        ///     <TiposDocumentales>
        ///       <idtipo>11</idtipo>
        ///       <codigotipo>030102</codigotipo>
        ///       <nombre>Plano</nombre>
        ///       <idpadre>2</idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///       <codMetadatosObl>00506,00607,00708</codMetadatosObl>
        ///       <codMetadatos>00506,00607,00708,00809</codMetadatos>
        ///     </TiposDocumentales>
        ///     <TiposDocumentales>
        ///       <idtipo>13</idtipo>
        ///       <codigotipo>030214</codigotipo>
        ///       <nombre>Contrato</nombre>
        ///       <idpadre>1</idpadre>
        ///       <carpetaPorDefecto></carpetaPorDefecto>
        ///       <codMetadatosObl>00910,01011,01112</codMetadatosObl>
        ///       <codMetadatos>00910,01011,01112,01213</codMetadatos>
        ///     </TiposDocumentales>
        ///   </dsDocument>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="entity">Entidad de la que se quieren obtener los tipos (document, casefolder o folder)</param>
        /// <returns>El XML de respuesta</returns>
        [OperationContract]

        XmlRpcResult<string> FindAllEntityTypesByUser(string token, string entity);
        /// <summary>
        /// Devuelve un XML con todas las carpetas disponibles en el sistema. La estructura del XML
        /// es la siguiente:
        /// <code><![CDATA[
        ///     <dsDocument>
        ///     <Carpetas>
        ///         <idcarpeta>E4D7777C-6EC5-440E-82F8-0BC91615C569</idcarpeta>
        ///         <nombre>Mis Documentos</nombre>
        ///         <codigo>01234</codigo>
        ///         <idpadre></idpadre>
        ///         <isCaseFolder>false</isCaseFolder>
        ///     </Carpetas>
        ///     <Carpetas>
        ///         <idcarpeta>F2442856-18D1-4418-9980-4E151EB8B864</idcarpeta>
        ///         <nombre></nombre>
        ///         <codigo></codigo>
        ///         <idpadre>E4D7777C-6EC5-440E-82F8-0BC91615C569</idpadre>
        ///         <isCaseFolder>true</isCaseFolder>
        ///     </Carpetas>
        ///     </dsDocument>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>El XML de respuesta</returns>
        [Obsolete("Se ha deshabilitado el cálculo de permisos en esta función, pues era impracticable para muchas carpetas. Utilizar GetFolders()")]
        [OperationContract]
        XmlRpcResult<string> CarpetasDisponibles(string token);

        /// <summary>
        /// Devuelve un XML con las carpetas disponibles hasta un nivel N indicado. La estructura del XML:        
        /// <code><![CDATA[
        ///     <dsDocument>
        ///     <Carpetas>
        ///         <idcarpeta>E4D7777C-6EC5-440E-82F8-0BC91615C569</idcarpeta>
        ///         <nombre>Mis Documentos</nombre>
        ///         <codigo>01234</codigo>
        ///         <idpadre></idpadre>
        ///         <isCaseFolder>false</isCaseFolder>
        ///     </Carpetas>
        ///     <Carpetas>
        ///         <idcarpeta>F2442856-18D1-4418-9980-4E151EB8B864</idcarpeta>
        ///         <nombre></nombre>
        ///         <codigo></codigo>
        ///         <idpadre>E4D7777C-6EC5-440E-82F8-0BC91615C569</idpadre>
        ///         <isCaseFolder>true</isCaseFolder>
        ///     </Carpetas>
        ///     </dsDocument>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="parentCode">Código de la carpeta a partir de la que se quiere obtener el árbol, si no se indica se tomarán las carpetas de nivel 0</param>
        /// <param name="level">Nivel de carpetas que se quiere obtener a partir del nodo indicado. Un valor negativo ignora este parámetro, aunque no es recomendable pues si hay muchas carpetas puede dar time out en la llamada debido al cálculo de permisos.</param>        
        /// <returns>El XML de respuesta</returns>        
        [OperationContract]
        XmlRpcResult<string> GetFolders(string token, string parentCode, int level);        

        /// <summary>
        /// Anexa un archivo al documento actual que se está tratando. Previamente hay que convertir el
        /// archivo en un array de bytes en base 64. Realmente lo que hay que pasar por este parámetro es
        /// una cadena del archivo en base 64.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="codigo">El código del documento. En el caso de querer especificar una versión concreta del documento
        /// lo indicaremos como en el siguiente ejemplo: "105421#version2.1", siendo 105421 el código y 2.1 la versión.
        /// Si no se indica la versión se considera la versión activa para ese código</param>
        /// <param name="nombre">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="descripcion">La descripción del anexo.</param>
        /// <param name="bytearray_archivo">Array de bytes con el fichero en Base64.</param>
        /// <returns>0 si no hay errores.</returns>
        [OperationContract]
        XmlRpcResult<int> AnexarArchivo(string token, string codigo, string nombre, string descripcion, byte[] bytearray_archivo);

        /// <summary>
        /// Anexa un archivo al documento actual que se está tratando. Previamente hay que convertir el
        /// archivo en un array de bytes en base 64. Realmente lo que hay que pasar por este parámetro es
        /// una cadena del archivo en base 64.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="codigo">El código o identificador del documento. En el caso de querer especificar una versión concreta del documento
        /// lo indicaremos como en el siguiente ejemplo: "105421#version2.1", siendo 105421 el código y 2.1 la versión.
        /// Si no se indica la versión se considera la versión activa para ese código</param>
        /// <param name="nombre">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="descripcion">La descripción del anexo.</param>
        /// <param name="bytearray_archivo">Array de bytes con el fichero en Base64.</param>
        /// <param name="updatemode">condicional para actualizar, 2 modos: update (pasa principal a secundario) y onlyreplace (solo reemplaza principal)</param>
        /// <returns>0 si no hay errores.</returns>
        [OperationContract(Name = "AnexarArchivoConModo")]
        XmlRpcResult<int> AnexarArchivo(string token, string codigo, string nombre, string descripcion,byte[] bytearray_archivo, string updatemode);

        /// <summary>
        /// Anexa un archivo al documento actual forzandolo a ser anexo secundario que se está tratando. Previamente hay que convertir el
        /// archivo en un array de bytes en base 64. Realmente lo que hay que pasar por este parámetro es
        /// una cadena del archivo en base 64.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="codigo">El código o identificador del documento. En el caso de querer especificar una versión concreta del documento
        /// lo indicaremos como en el siguiente ejemplo: "105421#version2.1", siendo 105421 el código y 2.1 la versión.
        /// Si no se indica la versión se considera la versión activa para ese código</param>
        /// <param name="nombre">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="descripcion">La descripción del anexo.</param>
        /// <param name="bytearray_archivo">Array de bytes con el fichero en Base64.</param>
        /// <returns>0 si no hay errores.</returns>
        [OperationContract]
        XmlRpcResult<int> AnexarArchivoSecondForced(string token, string codigo, string nombre, string descripcion, byte[] bytearray_archivo);
        /// <summary>
        /// Da de alta o actualiza el documento que se está tratando en la sesión actual.
        /// Esta función creará un nuevo documento cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro acceso. Si se ha abierto la sesión con
        /// el valor de un código de documento, esta función modificará dicho documento. En este último
        /// caso el valor del parámetro codigoTipo se ignorará, puesto que no está permitido cambiar el
        /// código de documento ni el tipo documental de los documentos existentes. Si no se indicar la carpeta se almacena en la carpeta
        /// personal del usuario autenticado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">El título del documento.</param>
        /// <param name="code">Será el código que tendrá el nuevo documento, si no se especifica lo proporcionará el generador de códigos automáticamente. Solo par el alta, en la edición el código se obtiene de la sesión.</param>
        /// <param name="documentTypeCode">El código del tipo (sólo para nuevos documentos). Si no se indica se asignará al Tipo Genérico</param>
        /// <param name="folderCode">Si es vacío se asigna a la carpeta por defecto del tipo, y si no tiene a la bandeja de entrada. También se puede indicar el código de un expediente, e incluso la ubicación dentro del expediente utilizando la nomenclatura codigoExpediente#codigoUbicacion</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        /// <param name="keywords">Ids de palabras claves del documento separadas por comas: guid1,guid2,...</param>        
        /// <returns>El código del documento creado o actualizado.</returns>
        [OperationContract]
        XmlRpcResult<string> SaveOrUpdateDocument(string token, string title, string code, string documentTypeCode, string folderCode, string description, string keywords);



        /// <summary>
        /// Crea un documento inactivo
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">El título del documento.</param>
        /// <param name="code">Será el código que tendrá el nuevo documento, si no se especifica lo proporcionará el generador de códigos automáticamente. Solo par el alta, en la edición el código se obtiene de la sesión.</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        /// <param name="dataSourceCompress">El codigo de donde es importado.</param>
        /// <param name="creationDate">Fecha de alta del documento</param>
        /// <param name="documentTypeCode">El código del tipo (sólo para nuevos documentos). Si no se indica se asignará al Tipo Genérico</param>
        /// <param name="folderCode">Si es vacío se asigna a la carpeta por defecto del tipo, y si no tiene a la bandeja de entrada. También se puede indicar el código de un expediente, e incluso la ubicación dentro del expediente utilizando la nomenclatura codigoExpediente#codigoUbicacion</param>
        /// <param name="fileBytearray">Array de bytes con el fichero en Base64.</param>
        /// <param name="fileName">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="metadataValues">Un xml con  de la siguiente forma:
        /// <code><![CDATA[<?xml version="1.0" encoding="UTF-8"?>
        /// <metadataValues>
        /// <metadataValue code="código_del_metadato1">valor_del_metadato1</metadataValue>
        /// <metadataValue code="código_del_metadato2">valor_del_metadato2</metadataValue>
        /// </metadataValues>]]></code></param>
        /// <returns>El código del documento inactivo creado.</returns>
        [OperationContract]
        XmlRpcResult<string> CreateCompressDocument(string token, string title, string code, string author, string description, 
            string dataSourceCompress, string creationDate, string documentTypeCode, string folderCode, byte[] fileBytearray, string fileName, string metadataValues);

        /// Da de alta o actualiza el documento que se está tratando en la sesión actual.
        /// Esta función creará un nuevo documento cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro acceso. Si se ha abierto la sesión con
        /// el valor de un código de documento, esta función modificará dicho documento. En este último
        /// caso el valor del parámetro codigoTipo se ignorará, puesto que no está permitido cambiar el
        /// código de documento ni el tipo documental de los documentos existentes. Si no se indicar la carpeta se almacena en la carpeta
        /// personal del usuario autenticado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">El título del documento.</param>
        /// <param name="code">Será el código que tendrá el nuevo documento, si no se especifica lo proporcionará el generador de códigos automáticamente. Solo par el alta, en la edición el código se obtiene de la sesión.</param>
        /// <param name="documentTypeCode">El código del tipo (sólo para nuevos documentos). Si no se indica se asignará al Tipo Genérico</param>
        /// <param name="folderCode">Si es vacío se asigna a la carpeta por defecto del tipo, y si no tiene a la bandeja de entrada. También se puede indicar el código de un expediente, e incluso la ubicación dentro del expediente utilizando la nomenclatura codigoExpediente#codigoUbicacion</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        /// <param name="keywords">Ids de palabras claves del documento separadas por comas: guid1,guid2,...</param>
        /// <param name="relationship">codigos de los documentos a relacionar separados por ',': code1,code2,code3...</param>
        /// <returns>El código del documento creado o actualizado.</returns>
        [OperationContract]
        XmlRpcResult<string> SaveOrUpdateDocumentRelationship(string token, string title, string code,string documentTypeCode, string folderCode, string description, string keywords, string relationship);

        /// <summary>
        /// Da de alta o actualiza una carpeta
        /// Creará un nueva carpeta cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro de acceso. Si se ha abierto la sesión con
        /// el valor de un código de carpeta, esta función modificará dicha carpeta.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">Nombre de la carpeta</param>
        /// <param name="code">Codigo de la carpeta a modificar, en el caso de un alta se utiliza el generador de códigos configurado en abox</param>
        /// <param name="folderTypeCode">Código del tipo de carpeta (sólo para nuevas carpetas), de no indicarlo será el tipo raíz</param>
        /// <param name="parentCode">Opcional, código de la carpeta padre, por defecto será la carpeta raíz</param>
        /// <param name="description">Descripción de la carpeta (puede contenter HTML)</param>
        /// <param name="keywords">Códigos de palabras clave, separadas por comas: code1,code2,...</param>
        /// <returns>Código del error (número negativo) o código de la carpeta generada</returns>
        [OperationContract]
        XmlRpcResult<string> SaveOrUpdateFolder(string token, string title, string code, string folderTypeCode, string parentCode, string description, string keywords);

        /// <summary>
        /// Da de alta o actualiza un expediente
        /// Creará un nuevo expediente cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro de acceso. Si se ha abierto la sesión con
        /// el valor de un código del expediente, esta función modificará dicho expediente.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">Nombre del expediente</param>
        /// <param name="code">Codigo del expediente a modificar, en el caso de un alta se utiliza el generador de códigos configurado en abox</param>
        /// <param name="caseFolderTypeCode">Código del tipo de expediente (sólo para nuevos expedientes), de no indicarlo será el tipo raíz</param>
        /// <param name="parentCode">Opcional, código de la carpeta padre, por defecto será la carpeta raíz</param>
        /// <param name="description">Descripción de la carpeta (puede contenter HTML)</param>
        /// <param name="keywords">Códigos de palabras clave, separadas por comas: code1,code2,...</param>
        /// <returns>Código del error (número negativo) o código de la carpeta generada</returns>
        [OperationContract]
        XmlRpcResult<string> SaveOrUpdateCaseFolder(string token, string title, string code, string caseFolderTypeCode, string parentCode, string description, string keywords);

        /// <summary>
        /// Devuelve el id del document a partir del código
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del documento</param>
        /// <returns>id del documento, -1 si no existe</returns>
        [OperationContract]
        XmlRpcResult<string> GetDocumentId(string token, string code);

        /// <summary>
        /// Guarda una nueva versión del documento
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del documento a partir del cual se creará la nueva versión</param>
        /// <param name="majorVersion">Indica si será un verión mayor (1.0, 2.0), en caso contrario será menor (0.1, 0.2) Posibles valores: true, false, 1, 0</param>
        /// <param name="description">Descripción del cambio de versión</param>
        /// <param name="mainFileName">Nombre del anexo principal para la nueva versión</param>        
        /// <param name="mainFileBase64">Anexo principal de la nueva versión. Fichero codificado en base64, pasado como un array de bytes</param>
        /// <returns>Número de versión, -1 en caso de error</returns>
        [OperationContract]
        XmlRpcResult<string> SaveVersion(string token, string code, bool majorVersion, string description, string mainFileName, byte[] mainFileBase64);

        /// <summary>
        /// Obtiene información del documento a partir del código. Obtiene la versión activa del documento.
        /// <code><![CDATA[
        ///     <dsDocument xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
        ///         <id></id>
        ///         <dateCreated></dateCreated>
        ///         <dateModified></dateModified>
        ///         <code></code>
        ///         <language></language>
        ///         <folder></folder>
        ///         <title></title>
        ///         <author></author>
        ///         <description></description>
        ///         <workflowState></workflowState>
        ///         <workflowStateDate></workflowStateDate>
        ///         <versionSerieId></versionSerieId>
        ///         <versionLabel></versionLabel>
        ///         <versionDetail></versionDetail>
        ///         <hasRelations></hasRelations>
        ///         <isArchived></isArchived>
        ///         <isDraft></isDraft>
        ///         <isRecord></isRecord>
        ///         <isLocked></isLocked>
        ///         <lockedBy></lockedBy>
        ///         <documentType></documentType>
        ///     </dsDocument>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">El código del documento. En el caso de querer especificar una versión concreta del documento
        /// lo indicaremos como en el siguiente ejemplo: "105421#version2.1", siendo 105421 el código y 2.1 la versión.
        /// Si no se indica la versión se considera la versión activa para ese código</param>
        /// <returns>Xml de respuesta</returns>        
        [OperationContract]
        XmlRpcResult<string> GetDocumentInfo(string token, string code);

        /// <summary>
        /// Obtiene información del documento a partir del código. Obtiene la versión especificada del documento.
        /// <code>
        ///     <dsDocument xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
        ///         <id></id>
        ///         <dateCreated></dateCreated>
        ///         <dateModified></dateModified>
        ///         <code></code>
        ///         <language></language>
        ///         <folder></folder>
        ///         <title></title>
        ///         <author></author>
        ///         <description></description>
        ///         <workflowState></workflowState>
        ///         <workflowStateDate></workflowStateDate>
        ///         <versionSerieId></versionSerieId>
        ///         <versionLabel></versionLabel>
        ///         <versionDetail></versionDetail>
        ///         <hasRelations></hasRelations>
        ///         <isArchived></isArchived>
        ///         <isDraft></isDraft>
        ///         <isRecord></isRecord>
        ///         <isLocked></isLocked>
        ///         <lockedBy></lockedBy>
        ///         <documentType></documentType>
        ///     </dsDocument>
        /// </code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del documento</param>
        /// <param name="versionLabel">Versión del documento que se quiere recuperar</param>
        /// <returns>Xml de respuesta</returns>        
        [OperationContract]
        XmlRpcResult<string> GetDocumentVersionInfo(string token, string code, string versionLabel);

        /// <summary>
        /// Obtiene la información básica y la estructura de un expediente
        /// <code>
        ///     <caseFolder xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
        ///         <id></id>
        ///         <code></code>
        ///         <creationDate></creationDate>
        ///         <modificationDate></modificationDate>
        ///         <language></language>
        ///         <title></title>
        ///         <author></author>
        ///         <description></description>
        ///         <isProtected></isProtected> 
        ///         <isClosed></isClosed>
        ///         <isArchived></isArchived>
        ///         <isLabeled></isLabeled>
        ///         <parent></parent>
        ///         <caseFolderType></caseFolderType>
        ///         <workflowState></workflowState>
        ///         <workflowStateDate></workflowStateDate>
        ///         <caseFolderElements>
        ///             <caseFolderElement>
        ///                 <code></code>
        ///                 <name></name>
        ///                 <description></description>
        ///                 <isMandatory></isMandatory>
        ///                 <position></position>
        ///                 <cardinality></cardinality>
        ///                 <prerequisite></prerequisite>
        ///                 <documentType></documentType>
        ///                 <isFilled></isFilled>
        ///                 <isReference></isReference>
        ///                 <documentCode></documentCode>
        ///             </caseFolderElement>
        ///         </caseFolderElements>
        ///     </caseFolder>
        /// </code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del expediente</param>
        /// <returns>Xml de respuesta</returns>
        [OperationContract]
        XmlRpcResult<string> GetCaseFolderInfo(string token, string code);

            /// <summary>
        /// Obtiene todas las palabras claves del sistema
        /// </summary>
        /// <code><![CDATA[
        ///     <dsDocument>
        ///         <keywords>
        ///             <keyword>
        ///                 <word>Palabra 1</word>
        ///                 <definition>Definición de la palabra 1</definition>
        ///             </keyword>
        ///             <keyword>
        ///                 <word>Palabra 2</word>
        ///                 <definition>Definición de la palabra 2</definition>
        ///             </keyword>
        ///         </keywords>
        ///     </dsDocument>
        /// ]]></code>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>Xml de respuesta</returns>
        [OperationContract]
        XmlRpcResult<string> FindAllKeywords(string token);



        /// <summary>
        /// Elimina un documento de la base de datos.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>        
        /// <returns>0 si no hay errores, -1 en caso contrario</returns>
        [OperationContract]
        XmlRpcResult<int> DeleteDocument(string token);

        /// <summary>
        /// Obtiene un listado de las acciones de workflow realizables sobre el documento especificado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>Un array con el listado de acciones.</returns>
        [OperationContract]
        XmlRpcResult<string[]> GetWorkflowActions(string token);

        /// <summary>
        /// Ejecuta una transición del workflow sobre el documento activo en la sesión.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="transition">Nombre de la transición que se va a ejecutar</param>
        /// <returns>0 si se ha ejecutado correctamente, -1 en caso de error</returns>
        [OperationContract]
        XmlRpcResult<int> DoWorkflowAction(string token, string transition);

        /// <summary>
        /// Establece el modo de alta. Los valores admitidos actualmente son "input", "output" o en blanco
        /// para el modo normal por defecto.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="mode">El código del modo de alta.</param>
        /// <returns>0 si se usa un modo correcto, -2 si el modo no es válido y -1 si no se está en modo alta de documento.</returns>
        [OperationContract]
        XmlRpcResult<int> SetMode(string token, string mode);

        /// <summary>
        /// Convierte un documento a borrador, eliminando el anexo principal
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="version">En caso de haber versiones, necesitamos la versión para saber que documento convertir a borrador</param>
        /// <returns>0, -1 en caso de error</returns>
        [OperationContract]
        XmlRpcResult<int> ConvertDocumentToDraft(string token, string version);

        /// <summary>
        /// Lanza la importación o validación del contenido de un xml a abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="importId">Valor con el que rescatar los fichero a importar del repositorio temporal</param>        
        /// <param name="isTest">Indica si es una prueba de importación (no persistirá nada) o una importación real</param>
        /// <param name="overwrite">Indica si hay que sobreescribir la información en caso de existir la entidad en abox</param>
        /// <returns></returns>
        [OperationContract]
        XmlRpcResult<string> ImportXml(string token, string importId, bool overwrite, bool isTest);

        /// <summary>
        /// Devuelve un XML con los campos disponibles para el tipo documental especificado. La estructura
        /// del XML es la siguiente:
        /// <code><![CDATA[
        /// <dsDocument>
        ///   <CamposVariables>
        ///     <idseccion>28</idseccion>
        ///     <idcampo>243</idcampo>
        ///     <formato>5</formato>
        ///     <campo>Cliente</campo>
        ///   </CamposVariables>
        ///   <CamposVariables>
        ///     <idseccion>28</idseccion>
        ///     <idcampo>246</idcampo>
        ///     <formato>3</formato>
        ///     <campo>Importe</campo>
        ///   </CamposVariables>
        ///   <Secciones>
        ///     <idseccion>28</idseccion>
        ///     <idtipo>6</idtipo>
        ///     <seccion>Datos proveedor</seccion>
        ///   </Secciones>
        ///   <ElementosLista idcampo="243">
        ///     <elemento id="1">Cliente 1</elemento>
        ///     <elemento id="2">Cliente 2</elemento>
        ///     <elemento id="3">Cliente 3</elemento>
        ///     <elemento id="4">Cliente 4</elemento>
        ///   </ElementosLista>
        /// </dsDocument>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="idTipo">Id del tipo a consultar</param>
        /// <returns>El XML de respuesta.</returns>
        [OperationContract]
        XmlRpcResult<string> CamposDisponibles(string token, string idTipo);

        /// <summary>
        /// En la sesión actual, se actualiza el valor de varios campos variables especificado por medio del xml.
        /// 
        /// NOTA: Para usar este servicio se debe iniciar sesión con el código del contenido a ser modificado
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="metadataValues">Un xml con  de la siguiente forma:
        /// <code><![CDATA[<?xml version="1.0" encoding="UTF-8"?>
        /// <metadataValues>
        /// <metadataValue code="código_del_metadato1">valor_del_metadato1</metadataValue>
        /// <metadataValue code="código_del_metadato2">valor_del_metadato2</metadataValue>
        /// </metadataValues>]]></code></param>
        /// <returns>0 o un valor negativo en caso de error</returns>
        [OperationContract]
        XmlRpcResult<string> UpdateMetadataValues(string token, string metadataValues);


        /// <summary>
        /// En la sesión actual, se actualiza el valor de varios campos variables especificado por medio del xml.
        /// 
        /// NOTA: Para usar este servicio se debe iniciar sesión con el código del contenido a ser modificado
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="metadataValues">Un xml con  de la siguiente forma:
        /// <code><![CDATA[<?xml version="1.0" encoding="UTF-8"?>
        /// <metadataValues>
        /// <metadataValue code="código_del_metadato1">valor_del_metadato1</metadataValue>
        /// <metadataValue code="código_del_metadato2">valor_del_metadato2</metadataValue>
        /// </metadataValues>]]></code></param>
        /// <returns>0 o un valor negativo en caso de error</returns>
        /// 
        [OperationContract]
        XmlRpcResult<string> UpdateDocumentMetadataValues(string token, string metadataValues);



        /// <summary>
        /// Da de alta o actualiza el documento que se está tratando en la sesión actual.
        /// Esta función creará un nuevo documento cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro acceso. Si se ha abierto la sesión con
        /// el valor de un código de documento, esta función modificará dicho documento. En este último
        /// caso el valor del parámetro codigoTipo se ignorará, puesto que no está permitido cambiar el
        /// código de documento ni el tipo documental de los documentos existentes. Si no se indicar la carpeta se almacena en la carpeta
        /// personal del usuario autenticado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">El título del documento.</param>
        /// <param name="dateCreated">Fecha de creacion del documento</param>
        /// <param name="code">Será el código que tendrá el nuevo documento, si no se especifica lo proporcionará el generador de códigos automáticamente. Solo par el alta, en la edición el código se obtiene de la sesión.</param>
        /// <param name="documentTypeCode">El código del tipo (sólo para nuevos documentos). Si no se indica se asignará al Tipo Genérico</param>
        /// <param name="folderCode">Si es vacío se asigna a la carpeta por defecto del tipo, y si no tiene a la bandeja de entrada. También se puede indicar el código de un expediente, e incluso la ubicación dentro del expediente utilizando la nomenclatura codigoExpediente#codigoUbicacion</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        /// <param name="keywords">Ids de palabras claves del documento separadas por comas: guid1,guid2,...</param> 
        /// <param name="filename">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="fileDescription">La descripción del anexo.</param>
        /// <param name="fileBytearray">Array de bytes con el fichero en Base64.</param>
        /// <param name="metadataValues">Un xml con  de la siguiente forma:
        /// <code><![CDATA[<?xml version="1.0" encoding="UTF-8"?>
        /// <metadataValues>
        /// <metadataValue code="código_del_metadato1">valor_del_metadato1</metadataValue>
        /// <metadataValue code="código_del_metadato2">valor_del_metadato2</metadataValue>
        /// </metadataValues>]]></code></param>
        /// <returns>El código del documento creado o actualizado.</returns>
        [OperationContract]
        XmlRpcResult<string> CreateDocument(string token, string title, string code, string dateCreated, string documentTypeCode, string folderCode,
            string description, string keywords, string filename, string fileDescription, byte[] fileBytearray, string metadataValues);


        /// <summary>
        /// Da de alta o actualiza el documento que se está tratando en la sesión actual.
        /// Esta función creará un nuevo documento cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro acceso. Si se ha abierto la sesión con
        /// el valor de un código de documento, esta función modificará dicho documento. En este último
        /// caso el valor del parámetro codigoTipo se ignorará, puesto que no está permitido cambiar el
        /// código de documento ni el tipo documental de los documentos existentes. Si no se indicar la carpeta se almacena en la carpeta
        /// personal del usuario autenticado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="autor">El autor del documento.</param>
        /// <param name="title">El título del documento.</param>
        /// <param name="code">Será el código que tendrá el nuevo documento, si no se especifica lo proporcionará el generador de códigos automáticamente. Solo par el alta, en la edición el código se obtiene de la sesión.</param>
        /// <param name="documentTypeCode">El código del tipo (sólo para nuevos documentos). Si no se indica se asignará al Tipo Genérico</param>
        /// <param name="folderCode">Si es vacío se asigna a la carpeta por defecto del tipo, y si no tiene a la bandeja de entrada. También se puede indicar el código de un expediente, e incluso la ubicación dentro del expediente utilizando la nomenclatura codigoExpediente#codigoUbicacion</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        /// <param name="keywords">Ids de palabras claves del documento separadas por comas: guid1,guid2,...</param> 
        /// <param name="filename">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="fileDescription">La descripción del anexo.</param>
        /// <param name="fileBytearray">Array de bytes con el fichero en Base64.</param>
        /// <param name="metadataValues">Un xml con  de la siguiente forma:
        /// <code><![CDATA[<?xml version="1.0" encoding="UTF-8"?>
        /// <metadataValues>
        /// <metadataValue code="código_del_metadato1">valor_del_metadato1</metadataValue>
        /// <metadataValue code="código_del_metadato2">valor_del_metadato2</metadataValue>
        /// </metadataValues>]]></code></param>
        /// <returns>El código del documento creado o actualizado.</returns>
        [OperationContract]
        XmlRpcResult<string> CreateDocumentByAutor(string token, string autor, string title, string code, string documentTypeCode, string folderCode,
            string description, string keywords, string filename, string fileDescription, byte[] fileBytearray, string metadataValues);

        /// <summary>
        /// [ACUA]
        /// Da de alta o actualiza el documento que se está tratando en la sesión actual.
        /// Esta función creará un nuevo documento cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro acceso. Si se ha abierto la sesión con
        /// el valor de un código de documento, esta función modificará dicho documento. En este último
        /// caso el valor del parámetro codigoTipo se ignorará, puesto que no está permitido cambiar el
        /// código de documento ni el tipo documental de los documentos existentes. Si no se indicar la carpeta se almacena en la carpeta
        /// personal del usuario autenticado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="autor">El autor del documento.</param>
        /// <param name="name">Nombre de la empresa.</param>
        /// <param name="nit">NIT de la empresa.</param>
        /// <param name="DateCreated">Fecha de creacion del documento.</param>
        /// <param name="title">El título del documento.</param>
        /// <param name="code">Será el código que tendrá el nuevo documento, si no se especifica lo proporcionará el generador de códigos automáticamente. Solo par el alta, en la edición el código se obtiene de la sesión.</param>
        /// <param name="documentTypeCode">El código del tipo (sólo para nuevos documentos). Si no se indica se asignará al Tipo Genérico</param>
        /// <param name="folderCode">Si es vacío se asigna a la carpeta por defecto del tipo, y si no tiene a la bandeja de entrada. También se puede indicar el código de un expediente, e incluso la ubicación dentro del expediente utilizando la nomenclatura codigoExpediente#codigoUbicacion</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        /// <param name="keywords">Ids de palabras claves del documento separadas por comas: guid1,guid2,...</param> 
        /// <param name="filename">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="fileDescription">La descripción del anexo.</param>
        /// <param name="fileBytearray">Array de bytes con el fichero en Base64.</param>
        /// <param name="metadataValues">Un xml con  de la siguiente forma:
        /// <code><![CDATA[<?xml version="1.0" encoding="UTF-8"?>
        /// <metadataValues>
        /// <metadataValue code="código_del_metadato1">valor_del_metadato1</metadataValue>
        /// <metadataValue code="código_del_metadato2">valor_del_metadato2</metadataValue>
        /// </metadataValues>]]></code></param>
        /// <returns>El código del documento creado o actualizado.</returns>
        [OperationContract]
        XmlRpcResult<string> CreateDocumentOrg(string token, string autor, string name, string nit, string title, string DateCreated, string code, string documentTypeCode, string folderCode,
                    string description, string keywords, string filename, string fileDescription, byte[] fileBytearray, string metadataValues);

        [OperationContract]
        XmlRpcResult<string> SearchDocuments(string token, string parameters);

        [OperationContract]
        XmlRpcResult<string> SearchCaseFolders(string token, string parameters);
        /// <summary>
        /// Da de alta o actualiza el documento que se está tratando en la sesión actual.
        /// Esta función creará un nuevo documento cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro acceso. Si se ha abierto la sesión con
        /// el valor de un código de documento, esta función modificará dicho documento. En este último
        /// caso el valor del parámetro codigoTipo se ignorará, puesto que no está permitido cambiar el
        /// código de documento ni el tipo documental de los documentos existentes. Si no se indicar la carpeta se almacena en la carpeta
        /// personal del usuario autenticado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">El título del documento.</param>
        /// <param name="dateCreated">Fecha de creacion del documento</param>
        /// <param name="code">Será el código que tendrá el nuevo documento, si no se especifica lo proporcionará el generador de códigos automáticamente. Solo par el alta, en la edición el código se obtiene de la sesión.</param>
        /// <param name="documentTypeCode">El código del tipo (sólo para nuevos documentos). Si no se indica se asignará al Tipo Genérico</param>
        /// <param name="folderCode">Si es vacío se asigna a la carpeta por defecto del tipo, y si no tiene a la bandeja de entrada. También se puede indicar el código de un expediente, e incluso la ubicación dentro del expediente utilizando la nomenclatura codigoExpediente#codigoUbicacion</param>
        /// <param name="description">La descripción del documento (puede contener HTML).</param>
        /// <param name="keywords">Ids de palabras claves del documento separadas por comas: guid1,guid2,...</param> 
        ///  <param name="workflowTransition">transition a ejecutar del workflow despues de crear la relacion de documento</param>
        /// <param name="filename">El nombre del anexo. Debería tener una extensión válida en el sistema.</param>
        /// <param name="fileDescription">La descripción del anexo.</param>
        /// <param name="fileBytearray">Array de bytes con el fichero en Base64.</param>
        /// <param name="metadataValues">Un xml con  de la siguiente forma:
        /// <code><![CDATA[<?xml version="1.0" encoding="UTF-8"?>
        /// <metadataValues>
        /// <metadataValue code="código_del_metadato1">valor_del_metadato1</metadataValue>
        /// <metadataValue code="código_del_metadato2">valor_del_metadato2</metadataValue>
        /// </metadataValues>]]></code></param>
        /// Cuando cree el documento se podra relacionar con el documento que tenga en un metadato especifico si es principal y con un codigo de referencia unico
        /// <returns>El código del documento creado , con que documento esta relacion y que tipo de relacion tienen.</returns>

        [OperationContract]
        XmlRpcResult<string> CreateDocumentRelationsJsp7(string token, string title, string code, string dateCreated, string documentTypeCode, string folderCode,
            string description, string keywords, string workflowTransition, string filename, string fileDescription, byte[] fileBytearray, string metadataValues);
        /// <summary>
        /// En la sesión actual, se actualiza el valor del codigo del documento variables especificado por medio del xml.
        /// 
        /// NOTA: Para usar este servicio se debe iniciar sesión con el código del contenido a ser modificado
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="codigoDocument">Codigo del documento a modificar.</param>
        /// <returns>El codigo del documento modificado</returns>
        /// 
        [OperationContract]
        XmlRpcResult<string> UploadPendingDocumentCode(string token, string codigoDocument);
    }

    
}
