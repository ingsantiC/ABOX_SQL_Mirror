namespace Adapting.Network.WebServices
{
    using System.ServiceModel;
    using Common.XmlRpc;

    /// <summary>
    /// Contrato de servicios web generales a la plataforma abox (funciones de identificación y genéricas del core)
    /// </summary>
    [ServiceContract]
    public interface ILegacyNetworkApi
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
        /// <param name="rememberMe">Indica si alargará la sesión actual para que no caduque en el timeout por defecto de la sesión</param>
        /// <returns>Un token de sesión para realizar el resto de llamadas.</returns>
        [OperationContract()]
        XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe);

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
        /// <param name="access">Tipo de acceso: {Create}, {Query} o el código de la entidad</param>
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
        /// <li>Código de la entidad - Si se especifica un código de entidad existente se permitirá el acceso a realizar cambios en dicha entidad.</li>
        /// </ul>
        /// </summary>
        /// <param name="adminUsername">Nombre de usuario de un administrador (super, partner o admin)</param>
        /// <param name="adminPassword">Contraseña del administrador</param>
        /// <param name="acceso">Tipo de acceso: {Create}, {Query} o el código de la entidad</param>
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

        /// <summary>
        /// Obtiene un xml de todos los usuarios con la siguiente estructura
        /// <code><![CDATA[
        ///     <users>
        ///         <user>
        ///             <username>user1</username>
        ///             <fullname>Pedro Cervantes</fullname>
        ///             <entityType>01.05</entityType>
        ///             <roles>
        ///                 <role>ADM</role>
        ///             </roles>
        ///         </user>
        ///     </users>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns></returns>
        [OperationContract()]
        XmlRpcResult<string> FindAllUsers(string token);

        /// <summary>
        /// Obtiene un xml de todos los usuarios con la siguiente estructura
        /// <code><![CDATA[
        ///     <organizations>
        ///         <organization>
        ///             <code>org2</code>
        ///             <name>Industrias Martínez</name>
        ///             <parentCode>org1</parentCode>
        ///             <entityType>01.05</entityType>
        ///         </organization>
        ///     </organizations>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>xml</returns>
        [OperationContract()]
        XmlRpcResult<string> FindAllOrganizations(string token);

        /// <summary>
        /// Obtiene un xml de todos los roles con la siguiente estructura
        /// <code><![CDATA[
        ///     <roles>
        ///         <role>
        ///             <code>ADM</code>
        ///             <name>Administrador</name>
        ///             <entity>role</entity> <!--Podría ser role, organization o user-->
        ///         </role>
        ///     </roles>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>xml</returns>
        [OperationContract()]
        XmlRpcResult<string> FindAllRoles(string token);

        /// <summary>
        /// Obtiene un xml de todos los metadatos con la siguiente estructura
        /// <code><![CDATA[
        ///     <metadata>
        ///         <field>
        ///             <code>01.02</code>
        ///             <name>Razón social</name>
        ///             <format>string</format>
        ///             <position>2</position>
        ///             <schemaCode>1234</schemaCode>
        ///             <schemaName>Datos de interés</schemaName>
        ///             <schemaEntity>document</schemaEntity>
        ///         </field>
        ///     </metadata>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>xml</returns>
        [OperationContract()]
        XmlRpcResult<string> FindAllMetadata(string token);

        /// <summary>
        /// Obtiene todas las acciones registradas en abox disponibles para aplicarlas a una transición de un workflow
        /// <code><![CDATA[
        ///     <actions>
        ///         <action>        
        ///             <name>Nombre de la acción</name>
        ///             <displayName>Nombre de la acción para mostrar en UI</displayName>
        ///             <description>Descripción de la acción</description>
        ///             <arguments>
        ///                 <argument isRequired="true">
        ///                     <name>Nombre de un argumento aceptado por la acción</name>
        ///                     <displayName>Nombre del argumento para mostrar en UI</displayName>
        ///                     <description>Explicación de la funcionalidad del argumento</description>
        ///                 </argument>
        ///             <arguments>
        ///         </action>
        ///     </actions>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>xml</returns>
        [OperationContract()]
        XmlRpcResult<string> FindAllWorkflowActions(string token);

        /// <summary>
        /// Obtiene todas las guardas registradas en abox disponibles para aplicarlas como precondición a una transición de un workflow
        /// <code><![CDATA[
        ///     <guards>
        ///         <guard>        
        ///             <name>Nombre identificativo de la guarda</name>
        ///             <displayName>Nombre de la guarda para mostrar en UI</displayName>
        ///             <description>Descripción de la guarda</description>
        ///             <arguments>
        ///                 <argument isRequired="true">
        ///                     <name>Nombre de un argumento aceptado por la guarda</name>
        ///                     <displayName>Nombre del argumento para mostrar en UI</displayName>
        ///                     <description>Explicación de la funcionalidad del argumento</description>
        ///                 </argument>
        ///             <arguments>
        ///         </guard>
        ///     </guards>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>xml</returns>
        [OperationContract()]
        XmlRpcResult<string> FindAllWorkflowGuards(string token);

        /// <summary>
        /// Valida que el xml contiene una especificación correcta para un workflow de abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="xml">Xml a validar</param>
        /// <returns>0 si es correcto, número negativo en caso contrario</returns>
        [OperationContract()]
        XmlRpcResult<int> IsValidWorkflow(string token, string xml);

        /// <summary>
        /// Valida que el xml contiene una especificación correcta para una guarda de abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="xmlGuard">Xml a validar. Ejemplo:
        ///  <code><![CDATA[
        ///     <guard type=\"CompareMetadataValue\">
        ///         <param name=\"fieldCode\">1102</param>
        ///         <param name=\"fieldValue\">2008</param>
        ///         <param name=\"operator\">Greater</param>
        ///     </guard>
        /// ]]></code>
        /// </param>
        /// <returns>0 si es correcto, número negativo en caso contrario</returns>
        [OperationContract()]
        XmlRpcResult<int> IsValidGuard(string token, string xmlGuard);

        /// <summary>
        /// Valida que el xml contiene una especificación correcta para una acción de abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="xmlAction">Xml a validar. Ejemplo:
        ///  <code><![CDATA[
        ///     <action type=\"CreateTask\">
        ///         <param name=\"taskName\">Validar albarán</param>
        ///         <param name=\"role\">ADM</param>        
        ///     </action>
        /// ]]></code>
        /// </param>
        /// <returns>0 si es correcto, número negativo en caso contrario</returns>
        [OperationContract()]
        XmlRpcResult<int> IsValidAction(string token, string xmlAction);

        /// <summary>
        /// Obtiene un xml con los datos básicos de un workflow
        /// <code><![CDATA[
        ///     <workflows>
        ///         <workflow>
        ///             <name>Básico</name>
        ///             <code>Basic</code>
        ///             <dateCreated>01/01/2011 15:54:50</dateCreated>
        ///             <dateModified>01/01/2011 15:54:50</dateModified>
        ///             <isAvailable>true</isAvailable>
        ///             <isFrozen>false</isFrozen>
        ///             <isProtected>false</isProtected>
        ///         </workflow>
        ///     </workflows>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del workflow</param>
        /// <returns>xml con los datos básicos del workflow</returns>
        [OperationContract()]
        XmlRpcResult<string> GetWorkflow(string token, string code);

        /// <summary>
        /// Obtiene el xml del workflow que contiene los estados y transiciones que lo definen
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del workflow</param>
        /// <returns>xml del workflow</returns>
        [OperationContract()]
        XmlRpcResult<string> GetWorkflowFile(string token, string code);

        /// <summary>
        /// Elimina un workflow si el usuario autenticado tiene permiso para ello
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del workflow</param>
        /// <returns>0 si es correcto, número negativo en caso contrario</returns>
        [OperationContract()]
        XmlRpcResult<int> DeleteWorkflow(string token, string code);

        /// <summary>
        /// Obtiene un xml con información de todos los workflow de abox
        /// <code><![CDATA[
        ///     <workflows>
        ///         <workflow>
        ///             <name>Facturas</name>
        ///             <code>fac</code>
        ///             <dateCreated>01/01/2011 15:54:50</dateCreated>
        ///             <dateModified>01/01/2011 15:54:50</dateModified>
        ///             <isAvailable>true</isAvailable>
        ///             <isFrozen>false</isFrozen>
        ///             <isProtected>false</isProtected>
        ///         </workflow>
        ///         <workflow>
        ///             <name>Albaranes</name>
        ///             <code>alb</code>
        ///             <dateCreated>01/01/2011 15:54:50</dateCreated>
        ///             <dateModified>01/01/2011 15:54:50</dateModified>
        ///             <isAvailable>true</isAvailable>
        ///             <isFrozen>false</isFrozen>
        ///             <isProtected>false</isProtected>
        ///         </workflow>
        ///     </workflows>
        /// ]]></code>
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>        
        /// <returns>xml</returns>
        [OperationContract()]
        XmlRpcResult<string> FindAllWorkflows(string token);

        /// <summary>
        /// Da de alta o actualiza un workflow.
        /// Creará un nuevo workflow cuando se haya abierto la sesión con la función IniciaSesion() y el valor “{Create}” en el parámetro de acceso. 
        /// Si se ha abierto la sesión con el valor de un código de worklfow, esta función modificará dicho workflow.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="name">Nombre del workflow</param>
        /// <param name="code">Código del workflow</param>                
        /// <param name="isAvailable"> Indica si el workflow esta disponible o no para enlazarlo a un tipo</param>
        /// <param name="isFrozen">Indica si un workflow esta congelado (los elementos de un workflow congelado no se pueden cambiar de estado)</param>
        /// <param name="xml">Array de bytes con el fichero xml en Base64.</param>
        /// <returns></returns>
        [OperationContract()]
        XmlRpcResult<string> SaveOrUpdateWorkflow(string token, string name, string code, bool isAvailable, bool isFrozen, byte[] xml);

        /// <summary>
        /// Da de alta o actualiza un workflow.
        /// Creará un nuevo workflow cuando se haya abierto la sesión con la función IniciaSesion() y el valor “{Create}” en el parámetro de acceso. 
        /// Si se ha abierto la sesión con el valor de un código de worklfow, esta función modificará dicho workflow.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="name">Nombre del workflow</param>
        /// <param name="code">Código del workflow</param>                
        /// <param name="isAvailable"> Indica si el workflow esta disponible o no para enlazarlo a un tipo</param>
        /// <param name="isFrozen">Indica si un workflow esta congelado (los elementos de un workflow congelado no se pueden cambiar de estado)</param>
        /// <param name="isProtected"> Indica si el workflow esta protegido(no podra ser borrada o editada, tan solo por roles especiales)</param>
        /// <param name="xmlOrBpmn">xml del flujo</param>
        /// <param name="fileName">Nombre del documento(debe incluir extención)</param>
        /// <param name="mimeType">Tipo de documento</param>
        /// <param name="entityName"> Indica si el workflow esta disponible o no para enlazarlo a un tipo</param>
        /// <param name="isDmn"> Indica si el workflow es DMN</param>
        /// <returns></returns>
        [OperationContract()]
        XmlRpcResult<string> SaveOrUpdateWorkflowFile(string token, string name, string code,
            bool isAvailable, bool isFrozen, bool isProtected,
            string xmlOrBpmn, string fileName, string mimeType, string entityName, bool isDmn = false);
        /// <summary>
        /// Da de alta o actualiza una organización
        /// Creará una nueva organización cuando se haya abierto la sesión con la función IniciaSesion() y el valor “{Create}” o "{Update}" en el parámetro de acceso. 
        /// Si se ha abierto la sesión con el valor de un código de organización existente, esta función modificará dicha organización.        
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="name">Nombre de la organización</param>
        /// <param name="code">Código de la organización</param>
        /// <param name="description">Descripción de la organización</param>
        /// <param name="isEnabled">Indica si la organización estará habilitada</param>
        /// <param name="parentOrganization">Estable la jerarquía de organizaciones</param>
        /// <param name="organizationType">Tipo de la organización, si no se indica será del tipo por defecto</param>
        /// <param name="usersToAdd">Códigos de usuarios a añadir a la organización</param>
        /// <param name="usersToRemove">En caso de ser una modificación, códigos de usuarios a quitar de la organización</param>
        /// <returns></returns>
        [OperationContract()]
        XmlRpcResult<string> SaveOrUpdateOrganization(string token, string name, string code, string description, bool isEnabled, string parentOrganization, string organizationType, string usersToAdd, string usersToRemove);

        /// <summary>
        /// Actualizar etiquetas.
        /// Se quiere actualizar la etiquetas desde quien consulte. Se valida el token y se actualizan las etiquetas ya existentes, las nuevas estiquetas serán añadidas el final. 
        /// Se devolverá Json con las etiquetas actualizadas.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="nameResource">Nombre del recurso a actualizar.</param>
        /// <param name="comment">Comentario que se desea añadir en la etiqueta.</param>
        /// <param name="dataJSON">Objecto json con las nuevas etiquetas a actualizar. Ej: [{code:"ToStarted",value:"Para iniciar"},{...},...]</param> 
        /// <param name="replace">Condición que permite o no reemplazar la etiquetas existentes.</param>
        /// <param name="replaceOnlyComment">Condición que permite reemplazar solo las etiquetas que tengan comentarios.</param> 
        /// <returns></returns>
        [OperationContract()]
        XmlRpcResult<string> UpdateResource(string token, string nameResource, string comment, string dataJSON, string replace, string replaceOnlyComment);

        /// <summary>
        /// Actualizar etiquetas del Workflow.
        /// Se quiere actualizar las etiquetas del Workflow. Se valida el token y se actualizan las etiquetas que tiene comentarios, las nuevas estiquetas serán añadidas el final. 
        /// Se devolverá Json con las etiquetas actualizadas.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="comment">Comentario que se desea añadir en la etiqueta.</param>
        /// <param name="dataJSON">Objecto json con las nuevas etiquetas a actualizar. Ej: [{code:"ToStarted",value:"Para iniciar"},{...},...]</param> 
        /// <param name="replace">Condición que permite o no reemplazar la etiquetas existentes.</param>
        /// <returns></returns>
        [OperationContract()]
        XmlRpcResult<string> UpdateWorkflowResource(string token, string comment, string dataJSON, string replace);


    }
}
