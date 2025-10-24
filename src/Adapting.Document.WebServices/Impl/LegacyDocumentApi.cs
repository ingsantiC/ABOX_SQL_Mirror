namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;    
    using System.Security.Authentication;
    using System.Security.Principal;
    using System.ServiceModel;
    using System.ServiceModel.Activation;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Text;
    using System.Text.RegularExpressions;
    using Common.Culture;
    using Common.Interfaces;
    using Common.NH;
    using Common.Providers;
    using Common.Util;
    using Common.Validation;
    using Common.XmlRpc;
    using Common.XmlRpc.Tools;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Interfaces;
    using Core.Serializers;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Domain.Compress;
    using Microsoft.Practices.ServiceLocation;
    using Network.Services;
    using Services;
    using File = Core.Contents.File;
    using Utils;
    using NHibernate;
    using NHibernate.Criterion;
    using Syncfusion.Compression.Zip;
    using Adapting.Core.Application;
    using System.Configuration;
    using MvcContrib.Pagination;
    using Adapting.Common.Configuration;
    using System.Reflection;
    using Newtonsoft.Json;
    using Adapting.Network;
    using Adapting.Common.Data;
    using iTextSharp.text.pdf;
    using Syncfusion.DocIO.DLS;
    using Syncfusion.DocToPDFConverter;

    /// <summary>
    /// Implementación de los servicios XML-RPC de acceso al DMS.
    /// </summary>
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class LegacyDocumentApi : ILegacyDocumentApi, IDisposable
    {
       
        private IDocumentService documentService;
        private ICustomFieldService customFieldService;
        private IWorkflowService workflowService;
        private IUserService userService;
        private IContentService contentService;
        private IRepositoryService repositoryService;
        private IAuthorizationService authorizationService;
        private ICommonWebServices _commonWebServices;
        private IDbSession dbSession;

        private ICompressService compressService;


        private ICompressService CompressService
        {
            get { return this.compressService ?? (this.compressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        /// <summary>
        /// Obtiene o establece la sesión con la bd
        /// </summary>
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        private IUserService UserService
        {
            get { return this.userService ?? (this.userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private ICommonWebServices CommonWebServices
        {
            get {
                return this._commonWebServices ??
                       (this._commonWebServices = ServiceLocator.Current.GetInstance<ICommonWebServices>());
            }
        }

        private IDocumentService DocumentService
        {
            get {
                return this.documentService ??
                       (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private ICustomFieldService CustomFieldService
        {
            get {
                return this.customFieldService ??
                       (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private IWorkflowService WorkflowService
        {
            get {
                return this.workflowService ??
                       (this.workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>());
            }
        }

        private IContentService ContentService
        {
            get {
                return this.contentService ??
                       (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        private IRepositoryService RepositoryService
        {
            get {
                return this.repositoryService ??
                       (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }


        private IAuthorizationService AuthorizationService
        {
            get {
                return this.authorizationService ??
                       (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());
            }
        }

        public IPersistentUtil _PersistentUtil { get; set; }
        private IPersistentUtil PersistentUtil
        {
            get { return this._PersistentUtil ?? (this._PersistentUtil = ServiceLocator.Current.GetInstance<IPersistentUtil>()); }
        }

        private IRepository<Field> FieldRepository { get; set; }

        /// <summary>
        /// Su objetivo es comprobar que el servidor y la versión del gestor documental son correctos,
        /// además de asegurar que la comunicación con el servicio Web es correcta.
        /// </summary>
        /// <returns>Devuelve una cadena que identifica el servidor y la versión.</returns>
        public XmlRpcResult<string> IdentServidor()
        {
            return CommonApi.IdentServidor();
        }

        /// <summary>
        /// Obtiene información básica del servidor con el formato "campo1=valor1;campo2=valor2"
        /// campos: DateTime, Culture, AboxVersion
        /// </summary>    
        public XmlRpcResult<string> GetServerInfo()
        {
            return CommonApi.GetServerInfo();
        }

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
        public XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe, string deviceToLogin)
        {
            return CommonWebServices.IniciaSesion(usuario, clave, acceso, rememberMe, deviceToLogin);
        }

        public XmlRpcResult<int> IsValidSession(string token)
        {
            return CommonWebServices.IsValidSession(token);
        }

        public XmlRpcResult<string> AutoLogIn(string token, string userToLogIn)
        {
            return CommonWebServices.AutoLogIn(token, userToLogIn);
        }

        /// <summary>
        /// Cambia el modo de sesión que se esta manteniendo, sin necesidad de tener que volver a logearse
        /// </summary>
        /// <param name="token">Token válido de la sesión actual</param>
        /// <param name="access">Tipo de acceso: {Create}, {Query} o el código del documento</param>
        /// <returns>Nuevo token válido para la sesión</returns>
        public XmlRpcResult<string> ChangeSessionMode(string token, string access)
        {
            return CommonWebServices.ChangeSessionMode(token, access);
        }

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
        public XmlRpcResult<string> StartSesionByMail(string adminUsername, string adminPassword, string acceso, string email)
        {
            return CommonWebServices.StartSesionByMail(adminUsername, adminPassword, acceso, email);
        }
        private string FormatZipStream(string stream, int count, int size, string mainAnnexName, string annexesNames)
        {
            return "<mainAnnex>" + mainAnnexName + "</mainAnnex>" +
                "<annexes>" + annexesNames + "</annexes>" +
                "<count>" + count + "</count>" +
                "<size>" + size + "</size>" +
                "<mimeType>application/zip</mimeType>" +
                "<stream>" + stream + "</stream>";
        }
        private string FormatAnnexStream(File f) 
        {
            var repName = f.RepositoryName;
            var rep = RepositoryService.GetRepository(repName);
            var file = rep.GetContent(f.Path);
            if (file != null)
            {
                return  "<annex>" +
                "<id>" + f.Id + "</id>" +
                "<name>" + f.Name + "</name>" +
                "<dateCreated>" + f.DateCreated + "</dateCreated>" +
                "<author>" + f.AuthorName + "</author>" +
                "<size>" + f.Size + "</size>" +
                "<description>" + f.Description + "</description>" +
                "<mimeType>" + f.MimeType + "</mimeType>" +
                "<stream>" + Convert.ToBase64String(GetBytes(GetStream(f))) + "</stream>" +
                "</annex>";
            }
            return string.Empty;
        }

        private string FormatAnnexStreamInactivo(string name, string size, string mimeType, string base64)
        {

            if (!string.IsNullOrEmpty(base64))
            {
                return "<annex>" +
                "<name>" + name + "</name>" +
                "<size>" + size + "</size>" +
                "<description>Inactive</description>" +
                "<mimeType>" + mimeType + "</mimeType>" +
                "<stream>" + base64 + "</stream>" +
                "</annex>";
            }
            return string.Empty;
        }

        private string FormatFieldStreem(string name, string size, string mimeType, string base64)
        {
            if (!string.IsNullOrEmpty(base64))
            {
                return "<Metadata>" +
                "<name>" + name + "</name>" +
                "<size>" + size + "</size>" +
                "<description>Metadata</description>" +
                "<mimeType>" + mimeType + "</mimeType>" +
                "<stream>" + base64 + "</stream>" +
                "</Metadata>";
            }
            return string.Empty;
        }

        private Stream GetStream(File fileContent)
        {
            if (fileContent != null)
            {
                var repName = fileContent.RepositoryName;
                var rep = RepositoryService.GetRepository(repName);
                var file = rep.GetContent(fileContent.Path);
                if (file != null)
                {
                    return file;
                }
            }
            return null;
        }
        private byte[] GetBytes(Stream file)
        {
            byte[] myBinary = null;
            if (file != null)
            {
                myBinary = new byte[file.Length];
                file.Read(myBinary, 0, (int)file.Length);
                return myBinary;
            }
            return myBinary;
        }
        public XmlRpcResult<string> GetFileStream(string token,string code,string version, string file)
        {
            var xmlresult = new XmlRpcResult<string>();
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.InvalidSession);
            }
            try
            {
                DbSession.OpenDbSession();

                // Validate empty code
                if (string.IsNullOrEmpty(code))
                {
                    return ErrorMessage(((int)ErrorCodes.MissingDocumentCode).ToString(), ApiCommonErrors.MissingDocumentCode);
                }

                if (ClientCache.Instance.GetSessionLevel(token) != ClientCache.AccessLevel.Query)
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
                }

                var username = ClientCache.Instance.GetSessionUser(token);
                var user = UserService.GetUser(username);
                var userPrincipal = new UserPrincipal(user);

                var caseFolder = GetCaseFolder(code);

                if (caseFolder != null)
                {
                    if (!AuthorizationService.CheckAccess(username, new[] { "CaseFolder_View" }))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar expedientes"));
                    }
                    if (!AuthorizationService.CheckAccess(username, new[] { "CaseFolder_Download" }))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar expedientes"));
                    }

                    if (!AuthorizationService.CheckStaticAccess("View", userPrincipal, caseFolder))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar contenido"));
                    }

                    if (!string.IsNullOrEmpty(file))
                        return xmlresult = GetMetadataBase64(file);
                    else
                       ErrorMessage("0", $"file: {file}");
                }

                var doc = GetDocument(code, version);

                if (doc != null)
                {
                    if (!AuthorizationService.CheckAccess(username, new[] { "Document_View" }))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                    }
                    if (!AuthorizationService.CheckAccess(username, new[] { "Document_Download" }))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                    }

                    if (!AuthorizationService.CheckStaticAccess("View", userPrincipal, doc))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar contenido"));
                    }

                    switch (file.ToLower())
                    {
                        case "mainannex":
                            if (doc.MainFile != null)
                            {
                                xmlresult.exitvalue = FormatAnnexStream(doc.MainFile);
                            }
                            else
                            {
                                return ErrorMessage("0", "Este documento no tiene anexo principal");
                            }
                            break;
                        case "annexes":
                            if (doc.Files != null && doc.Files.Count > 0)
                            {
                                using (var zipArchive = new ZipArchive
                                { DefaultCompressionLevel = Syncfusion.Compression.CompressionLevel.Best })
                                {

                                    var annexesName = new StringBuilder();
                                    foreach (var annex in doc.Files)
                                    {
                                        var filename = $"{annex.Name}{Path.GetExtension(annex.Path)}";
                                        zipArchive.AddItem(filename, GetStream(annex), false, FileAttributes.Normal);
                                        annexesName.Append(filename + ",");
                                    }

                                    using (var stream = new MemoryStream())
                                    {
                                        zipArchive.Save(stream, false);
                                        var bytes = stream.ToArray();
                                        var size = bytes.Length;

                                        xmlresult.exitvalue = FormatZipStream(Convert.ToBase64String(bytes), doc.Files.Count, size, "", annexesName.ToString().Trim(','));
                                    }
                                }
                            }
                            else
                            {
                                return ErrorMessage("0", "Este documento no tiene anexos secundarios");
                            }
                            break;
                        case "all":
                            if (doc.MainFile != null || (doc.Files != null && doc.Files.Count > 0))
                            {
                                using (var zipArchive = new ZipArchive
                                { DefaultCompressionLevel = Syncfusion.Compression.CompressionLevel.Best })
                                {
                                    var count = 0;
                                    var mainAnnexName = "";
                                    if (doc.MainFile != null)
                                    {
                                        mainAnnexName = $"{doc.MainFile.Name}";
                                        zipArchive.AddItem(mainAnnexName, GetStream(doc.MainFile), false,
                                            FileAttributes.Normal);
                                        count++;
                                    }

                                    var annexesName = new StringBuilder();
                                    if (doc.Files != null && doc.Files.Count > 0)
                                    {
                                        foreach (var annex in doc.Files)
                                        {
                                            var filename = $"{annex.Name}{Path.GetExtension(annex.Path)}";
                                            zipArchive.AddItem(filename, GetStream(annex), false, FileAttributes.Normal);
                                            annexesName.Append(filename + ",");
                                        }

                                        count = count + doc.Files.Count;
                                    }

                                    using (var stream = new MemoryStream())
                                    {
                                        zipArchive.Save(stream, false);
                                        var bytes = stream.ToArray();
                                        var size = bytes.Length;

                                        xmlresult.exitvalue = FormatZipStream(Convert.ToBase64String(bytes), count, size, mainAnnexName, annexesName.ToString().Trim(','));
                                    }
                                }
                            }
                            else
                            {
                                return ErrorMessage("0", "Este documento no tiene anexos");
                            }
                            break;
                        default:
                            if (Guid.TryParse(file, out var idToSearch))
                            {
                                if (doc.MainFile != null && doc.MainFile.Id == idToSearch)
                                {
                                    xmlresult.exitvalue = FormatAnnexStream(doc.MainFile);
                                }
                                else
                                {
                                    File annex;
                                    if (doc.Files != null && doc.Files.Count > 0 && ((annex = doc.Files.FirstOrDefault(x => x.Id == idToSearch)) != null))
                                    {
                                        xmlresult.exitvalue = FormatAnnexStream(annex);
                                    }
                                    else
                                    {
                                        return ErrorMessage("-1", "Anexo no encontrado");
                                    }
                                }
                            }
                            else
                            {
                                return ErrorMessage("-1", "Parámetro 'file' no válido");
                            }
                            break;
                    }
                }
                else
                {
                    var docInactive = GetDocumentInactive(code);

                    if (!AuthorizationService.CheckAccess(username, new[] { "Compress_View" }))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                    }
                    if (!AuthorizationService.CheckAccess(username, new[] { "Compress_Download" }))
                    {
                        return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                    }

                    // Validate null Document
                    if (docInactive == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.DocumentNotFound).ToString(), string.Format(ApiCommonErrors.DocumentNotFound, code));
                    }

                    xmlresult = GetAnnexesInactivo(docInactive, file);
                }
            }
            catch(Exception e)
            { 
                return ErrorMessage("-999", e.Message);
            }
            finally
            {
                DbSession.CloseDbSession();
            }
            xmlresult.exitvalue = "<fileStream>" + xmlresult.exitvalue + "</fileStream>";
            return xmlresult;
        }
        public XmlRpcResult<string> FindAllEntityTypes(string token, string entity)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.InvalidSession);
            }
            
            if (entity == Document.EntityName && !AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "DocumentType_View" }))
            {
                return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(CultureInfo.InvariantCulture), string.Format(ApiCommonErrors.InvalidPermissions, "consultar tipos documentales"));
            }

            if (entity == Folder.EntityName && !AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "FolderType_View" }))
            {
                return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(CultureInfo.InvariantCulture), string.Format(ApiCommonErrors.InvalidPermissions, "consultar tipos de carpeta"));
            }

            if (entity == CaseFolder.EntityName && !AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "CaseFolderType_View" }))
            {
                return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(CultureInfo.InvariantCulture), string.Format(ApiCommonErrors.InvalidPermissions, "consultar tipos de expedientes"));
            }

            try
            {
                DbSession.OpenDbSession();

                var returnValue = string.Empty;

                if (entity == Document.EntityName)
                {
                    var docTypes = SerializableDocumentTypeList.BuildFromTypeList(this.DocumentService.FindAllDocumentTypes());

                    returnValue = CommonApi.Serialize(docTypes);

                }
                else if (entity == CaseFolder.EntityName)
                {
                    var caseFolderTypes = SerializableCaseFolderTypeList.BuildFromTypeList(this.DocumentService.FindAllCaseFolderTypes()) as SerializableCaseFolderTypeList;

                    returnValue = CommonApi.Serialize(caseFolderTypes);

                }
                else if (entity == Folder.EntityName)
                {
                    var folderTypes = SerializableFolderTypeList.BuildFromTypeList(this.DocumentService.FindAllFolderTypes()) as SerializableFolderTypeList;

                    returnValue = CommonApi.Serialize(folderTypes);
                }
                else
                {
                    //Para ningún caso
                }

                return new XmlRpcResult<string>
                {
                    exitvalue = returnValue,
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        [Obsolete("Utilizar la función FindAllEntityTypes indicandole como parámetro la entidad 'document'")]
        public XmlRpcResult<string> TiposDocumentalesDisponibles(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "DocumentType_View" }))
            {
                return ErrorMessage(((int) ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar tipos documentales"));
            }

            try
            {
                DbSession.OpenDbSession();

                // TODO :: Filtrar por los tipos disponibles para el rol del usuario
                var list = SerializableDocumentTypeList.BuildFromTypeList(this.DocumentService.FindAllDocumentTypes());

                return new XmlRpcResult<string>
                                 {
                                     exitvalue = CommonApi.Serialize(list),
                                     errormsg = string.Empty
                                 };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        [Obsolete("Se ha deshabilitado el cálculo de permisos en esta función, pues era impracticable para muchas carpetas. Utilizar GetFolders()")]
        public XmlRpcResult<string> CarpetasDisponibles(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                var folders = this.DocumentService.FindAllFolders();

                var foldersFiltered = new List<Folder>();

                var userName = ClientCache.Instance.GetSessionUser(token);

                if (folders != null && !string.IsNullOrEmpty(userName))
                {
                    var user = UserService.GetUser(userName);

                    if (user != null)
                    {

                        foldersFiltered = folders.ToList();
                    }
                }

                var list = SerializableFolderList.BuildFromFolderList(foldersFiltered);

                var result = new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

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
        public XmlRpcResult<string> CamposDisponibles(string token, string idTipo)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Metadata_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar campos de metadatos"));
                }

                // TODO :: Filtrar por los tipos disponibles para el rol del usuario
                var list =
                    SerializableMetadataCollection.BuildFromType(this.DocumentService.GetDocumentType(new Guid(idTipo)));

                return new XmlRpcResult<string>
                                 {
                                     exitvalue = CommonApi.Serialize(list),
                                     errormsg = string.Empty
                                 };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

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
        public XmlRpcResult<int> UpdateField(string token, string fieldCode, string value)
        {
            return CommonWebServices.UpdateField(token, fieldCode, value);
        }
        
        private XmlRpcResult<int> AnexarArchivoValidate(string token, string codigo)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage((int)ErrorCodes.InvalidLevelAccess, ApiCommonErrors.InvalidLevelAccess);
            }

            if (string.IsNullOrEmpty(codigo))
            {
                return ErrorMessage((int)ErrorCodes.MissingDocumentCode, ApiCommonErrors.MissingDocumentCode);
            }

            return ErrorMessage(0, string.Empty);
        }

        private XmlRpcResult<int> FileValidate(Stream stream, string nombre)
        {
            // Validamos el tamaño del archivo
            if (stream.Length > GlobalSettings.Current.MaxFileSize)
            {
                return ErrorMessage((int)ErrorCodes.FileSizeExceeded, string.Format(ApiCommonErrors.FileSizeExceeded, GlobalSettings.Current.MaxFileSize.ParseFileSize()));
            }

            // Validamos extensión del archivo
            if (!ValidationHelpers.IsSupportedExtension(nombre, DocumentSettings.Current.SupportedDocumentExtensions))
            {
                return ErrorMessage((int)ErrorCodes.NotSupportedFileFormat, ApiCommonErrors.NotSupportedFileFormat);
            }

            // Validamos nombre del fichero, por si queda algún carácter invalido no controlado con SanetizeFileName
            if (!nombre.IsValidFileName())
            {
                return ErrorMessage((int)ErrorCodes.InvalidFileName, ApiCommonErrors.InvalidFileName);
            }

            return ErrorMessage(0, string.Empty);
        }

        private File NewFile(string nombre, Stream stream, string descripcion, Document document, bool setAsSecundaryAnnex = false)
        {
            var mimeType = MimeHelper.MimeType(nombre);

            File lastPosition = null;
            if (setAsSecundaryAnnex)
            {
                lastPosition = document.FileAnnexes.OrderBy(x => x.Position).LastOrDefault();
            }

            var file = new File
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = descripcion,
                Name = nombre,
                Size = stream.Length,
                RepositoryName = DocumentModule.DocumentRepository,
                MimeType = mimeType,
                Code = string.Format("{0}_{1}", document.Code, DateTime.Now.Ticks),
                Path = string.Format("{0}_{1}", document.Id, nombre),
                Position = lastPosition == null ? 0 : lastPosition.Position + 1,
                Parent = setAsSecundaryAnnex ? document : null,
                Reason = $"Anexo creado WS: {nombre}"


            };

            return file;
        }

        private XmlRpcResult<int> SavePhysicalFile(Stream stream, File file)
        {
            var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);

            try
            {
                repository.SaveContent(stream, file);
            }
            catch (Exception ex)
            {
                return ErrorMessage((int)ErrorCodes.SaveFileError, string.Format(ApiCommonErrors.SaveFileError, ex.Message));
            }

            return ErrorMessage(0, string.Empty);
        }

        private void SetDocumentToRecord(string token, Document document)
        {
            if (DocumentSettings.Current.HasRecords && ((DocumentType)document.EntityType).Record)
            {
                document.IsRecord = true;
                document.RecordDateCreated = DateTime.Now.ToUniversalTime();
                document.RecordAuthor = ClientCache.Instance.GetSessionUser(token);
                document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
            }
        }

        private void SetDocumentFormatField(Document document)
        {
            var originalFormat = document.FieldValues.SingleOrDefault(x => x.Field.Code == DocumentCaptureMetadata.OriginalFormat);
            Field field;
            if (originalFormat == null)
            {

                try
                {
                    field = CustomFieldService.FindAllFields().FirstOrDefault(
                                        x => x.Code == DocumentCaptureMetadata.OriginalFormat);
                }
                catch (Exception)
                {
                    return;
                }

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = document.MainFile.MimeType });
                }
            }             
        }

        private void SetMainAnnex(string token, Document document, File file, bool isOnlyReplace = false)
        {
            if (!isOnlyReplace)
            {
                file.Parent = document;
            }
            document.MainFile = file;

            // Marcamos un documento como record si el tipo acepta records
            SetDocumentToRecord(token, document);

            // Indicamos metadato con el formato del fichero   
            SetDocumentFormatField(document);

            documentService.CountPagesAnnexe(document);

        }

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
        /// <returns>0 si no hay errores.</returns>
        public XmlRpcResult<int> AnexarArchivo(string token, string codigo, string nombre, string descripcion, byte[] bytearray_archivo)
        {
            return AnexarArchivo(token, codigo, nombre, descripcion, bytearray_archivo, null);
        }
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
        public XmlRpcResult<int> AnexarArchivoSecondForced(string token, string codigo, string nombre, string descripcion, byte[] bytearray_archivo)
        {
            try
            {
                string extension = string.Empty;

                if (bytearray_archivo != null)
                {
                    // Validacion de ficheros pdf y Word entrados por Ws Soap
                    if (bytearray_archivo.Length >= 4)
                    {

                        if (bytearray_archivo[0] == 0x25 && bytearray_archivo[1] == 0x50 && bytearray_archivo[2] == 0x44 && bytearray_archivo[3] == 0x46)
                        {
                            extension = ".pdf";
                        }
                        else if (IsDocx(bytearray_archivo))
                        {
                            extension = ".docx";
                        }


                        switch (extension.ToLower())
                        {
                            case ".pdf":
                                using (var stream = new MemoryStream(bytearray_archivo))
                                {
                                    PdfReader pdfReader = new PdfReader(stream);
                                    // Leer propiedades
                                    int numberOfPages = pdfReader.NumberOfPages;
                                    string author = pdfReader.Info.ContainsKey("Author") ? pdfReader.Info["Author"] : "Desconocido";
                                    pdfReader.Close();

                                }

                                break;
                            case ".docx":
                                int numeroPaginas = 0;
                                using (var stream = new MemoryStream(bytearray_archivo))
                                {
                                    // Abrir documento Word desde stream
                                    WordDocument wordDocx = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
                                    // Convertir a PDF
                                    DocToPDFConverter converter = new DocToPDFConverter();
                                    Syncfusion.Pdf.PdfDocument pdfDoc = converter.ConvertToPDF(wordDocx);
                                    // Contar páginas
                                    numeroPaginas = pdfDoc.Pages.Count;
                                    // Cerrar documentos
                                    pdfDoc.Close();
                                    wordDocx.Close();
                                }
                                break;

                        }
                    }
                }
                
            }
            catch (Exception e)
            {
                return new XmlRpcResult<int>
                {
                    exitvalue = 1,
                    errormsg = "No se ha podido crear el documento, posible archivo corrupto" + e.Message
                };
            }

            // Validate required params
            var result = AnexarArchivoValidate(token, codigo);

            if (!string.IsNullOrEmpty(result.errormsg))
            {
                return result;
            }

            try
            {
                // Open DbSession
                DbSession.OpenDbSession();

                // Validate user access
                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage((int)ErrorCodes.InvalidPermissions, string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                // Get code and version
                var version = string.Empty;

                if (codigo.Contains("#version"))
                {
                    var codeVersion = codigo.Replace("version", "").Split('#');
                    codigo = codeVersion[0];
                    version = codeVersion[1];
                }

                // Validate empty code
                if (string.IsNullOrEmpty(codigo))
                {
                    return ErrorMessage((int)ErrorCodes.MissingDocumentCode, ApiCommonErrors.MissingDocumentCode);
                }

                // GetDocument
                var document = GetDocument(codigo, version);

                // Validate null Document
                if (document == null)
                {
                    return ErrorMessage((int)ErrorCodes.DocumentNotFound, string.Format(ApiCommonErrors.DocumentNotFound, codigo));
                }

                // Validate lockedDocument
                if (document.IsLocked)
                {
                    return ErrorMessage((int)ErrorCodes.LockedDocument, ApiCommonErrors.LockedDocumentError);
                }

                // Limpiamos caracteres inválidos
                nombre = nombre.SanitizeFileName();
                var stream = new MemoryStream(bytearray_archivo);

                // Validación del fichero
                var fileValidateResult = FileValidate(stream, nombre);

                if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                {
                    return fileValidateResult;
                }

                // NewFile
                var extension = Path.GetExtension(nombre);
                nombre = nombre.Length > 100 ? nombre.Substring(0, 100) + extension : nombre;
                var file = NewFile(nombre, stream, descripcion, document, true);
                var guid = Guid.Empty;
                guid = Guid.NewGuid();
                file.Path = string.Format("{0}_{1}_{2}", guid, document.Id, nombre);
                file.AuthorName = UserService.GetUser(ClientCache.Instance.GetSessionUser(token)).Name;
                
                // Guardamos fichero físico
                var savedPhisicalFileResult = SavePhysicalFile(stream, file);

                if (!string.IsNullOrEmpty(savedPhisicalFileResult.errormsg))
                {
                    return savedPhisicalFileResult;
                }

                // Guardadmos fichero lógico
                ContentService.SaveFile(file, false);
                file.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(file);
                // Asigna como anexo secundario para records

                //document.AddChildren(file);
                DocumentService.CountPagesAnnexesSecondary(document, file, true);
                DocumentService.SaveDocument(document, true);

                // Guardamos fichero lógico de nuevo (sino no se heredan los permisos del padre)
                ContentService.SaveFile(file, true);
                return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };

            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        bool IsDocx(byte[] fileBytes)
        {
            try
            {
                using (var stream = new MemoryStream(fileBytes))
                {
                    using (var doc = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx))
                    {
                        return true; // Se abrió como Word, es un DOCX válido
                    }
                }
            }
            catch
            {
                return false; // No se puede abrir como Word → no es DOCX
            }
        }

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
        public XmlRpcResult<int> AnexarArchivo(string token, string codigo, string nombre, string descripcion, byte[] bytearray_archivo, string updatemode)
        {
            try
            {
                string extension = string.Empty;

                if (bytearray_archivo != null)
                {
                    // Validacion de ficheros pdf y Word entrados por Ws Soap
                    if (bytearray_archivo.Length >= 4)
                    {

                        if (bytearray_archivo[0] == 0x25 && bytearray_archivo[1] == 0x50 && bytearray_archivo[2] == 0x44 && bytearray_archivo[3] == 0x46)
                        {
                            extension = ".pdf";
                        }
                        else if (IsDocx(bytearray_archivo))
                        {
                            extension = ".docx";
                        }


                        switch (extension.ToLower())
                        {
                            case ".pdf":
                                using (var stream = new MemoryStream(bytearray_archivo))
                                {
                                    PdfReader pdfReader = new PdfReader(stream);
                                    // Leer propiedades
                                    int numberOfPages = pdfReader.NumberOfPages;
                                    string author = pdfReader.Info.ContainsKey("Author") ? pdfReader.Info["Author"] : "Desconocido";
                                    pdfReader.Close();

                                }

                                break;
                            case ".docx":
                                int numeroPaginas = 0;
                                using (var stream = new MemoryStream(bytearray_archivo))
                                {
                                    // Abrir documento Word desde stream
                                    WordDocument wordDocx = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
                                    // Convertir a PDF
                                    DocToPDFConverter converter = new DocToPDFConverter();
                                    Syncfusion.Pdf.PdfDocument pdfDoc = converter.ConvertToPDF(wordDocx);
                                    // Contar páginas
                                    numeroPaginas = pdfDoc.Pages.Count;
                                    // Cerrar documentos
                                    pdfDoc.Close();
                                    wordDocx.Close();
                                }
                                break;

                        }
                    }
                }
                
            }
            catch (Exception e)
            {
                return new XmlRpcResult<int>
                {
                    exitvalue = 1,
                    errormsg = "No se ha podido crear el documento, posible archivo corrupto " + e.Message
                };
            }

            //validacion de parametro updatemodel
            if (!updatemode.IsNullOrEmpty() && !updatemode.Equals("update"))
            {
                if (!updatemode.Equals("onlyreplace"))
                return new XmlRpcResult<int>
                {
                    exitvalue = 1,
                    errormsg = "El parametro updatemode solo admite \"update\" y \"onlyreplace\" en su contenido"
                };
            }

            // Validate required params
            var result = AnexarArchivoValidate(token, codigo);

            if (!string.IsNullOrEmpty(result.errormsg))
            {
                return result;
            }

            try
            {
                // Open DbSession
                DbSession.OpenDbSession();

                // Validate user access
                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage((int)ErrorCodes.InvalidPermissions, string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                // Get code and version
                var version = string.Empty;

                if (codigo.Contains("#version"))
                {
                    var codeVersion = codigo.Replace("version", "").Split('#');
                    codigo = codeVersion[0];
                    version = codeVersion[1];
                }

                // Validate empty code
                if (string.IsNullOrEmpty(codigo))
                {
                    return ErrorMessage((int)ErrorCodes.MissingDocumentCode, ApiCommonErrors.MissingDocumentCode);
                }

                // GetDocument
                var document = GetDocument(codigo, version);

                // Validate null Document
                if (document == null)
                {
                    return ErrorMessage((int)ErrorCodes.DocumentNotFound, string.Format(ApiCommonErrors.DocumentNotFound, codigo));
                }

                // Validate lockedDocument
                if (document.IsLocked)
                {
                    return ErrorMessage((int)ErrorCodes.LockedDocument, ApiCommonErrors.LockedDocumentError);
                }

                // Limpiamos caracteres inválidos
                nombre = nombre.SanitizeFileName();
                var stream = new MemoryStream(bytearray_archivo);

                // Validación del fichero
                var fileValidateResult = FileValidate(stream, nombre);

                if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                {
                    return fileValidateResult;
                }

                //Siempre mueve a secundario cuando el principal esta lleno
                bool setAsSecundaryAnnex = updatemode.IsNullOrEmpty() && document.MainFile != null;
                // NewFile
                var extension = Path.GetExtension(nombre);
                nombre = nombre.Length > 100 ? nombre.Substring(0, 100) + extension : nombre;
                var file = NewFile(nombre, stream, descripcion, document, setAsSecundaryAnnex);

              
                var guid = Guid.Empty;
                
                if (updatemode.IsNullOrEmpty())
                {
                    if (document.MainFile != null)
                    {
                        guid = Guid.NewGuid();
                        file.Path = string.Format("{0}_{1}_{2}", guid, document.Id, nombre);
                        file.AuthorName = UserService.GetUser(ClientCache.Instance.GetSessionUser(token)).Name;
                    }
                }
                else
                {
                    guid = Guid.NewGuid();
                    file.Path = string.Format("{0}_{1}_{2}", guid, document.Id, nombre);
                }

                // Guardamos fichero físico
                var savedPhisicalFileResult = SavePhysicalFile(stream, file);

                if (!string.IsNullOrEmpty(savedPhisicalFileResult.errormsg))
                {
                    return savedPhisicalFileResult;
                }

                // Guardadmos fichero lógico
                ContentService.SaveFile(file, false);
                file.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(file);
                if (!updatemode.IsNullOrEmpty())
                {
                    switch (updatemode)
                    {
                        case "update":

                            if (document.IsRecord && document.MainFile != null)
                            {
                                var userName = string.Empty;
                                try
                                {
                                    userName = ClientCache.Instance.GetSessionUser(token);
                                }
                                catch (InvalidCredentialException ex)
                                {
                                    ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                                }

                                file.AuthorName = userName;
                                file.Parent = document;
                                document.AddChildren(file);
                                ContentService.SaveFile(file, true, true);
                                return new XmlRpcResult<int> { exitvalue = 1, errormsg = "El documento es record, por lo tanto, el arhivo se guardo como anexo secundario" };
                            }
                            document.AddChildren(document.MainFile);
                            SetMainAnnex(token, document, file);
                            break;
                        case "onlyreplace":
                            if (document.IsRecord)
                            {
                                return new XmlRpcResult<int> { exitvalue = 1, errormsg = "El documento que intento sustituir es record, por lo tanto, el arhivo no se ha subido" };
                            }
                            SetMainAnnex(token, document, file, true);
                            break;
                    }
                }
                else
                {
                    // Si es el 1er anexo será el principal
                    if (document.MainFile == null)
                    {
                        SetMainAnnex(token, document, file);
                    }

                    // Asigna como anexo secundario para records
                    if (setAsSecundaryAnnex)
                    {
                        DocumentService.CountPagesAnnexesSecondary(document, file, true);
                        DocumentService.SaveDocument(document, true);
                    }
                }             

                // Guardamos fichero lógico de nuevo (sino no se heredan los permisos del padre)
                ContentService.SaveFile(file, true);
              

                if (updatemode.IsNullOrEmpty() && setAsSecundaryAnnex)
                {
                    return new XmlRpcResult<int> { exitvalue = 1, errormsg = "El documento que intento sustituir es record, por lo tanto, el arhivo se colocó como anexo secundario de dicho documento" };
                }

                return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };

            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }
        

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
        public XmlRpcResult<string> SaveOrUpdateDocument(string token, string title, string code, string documentTypeCode, string folderCode, string description, string keywords)
        {
            return _SaveOrUpdateDocument(token, title, code, string.Empty, documentTypeCode, folderCode, description, keywords, 
                string.Empty, false, string.Empty, string.Empty, null, string.Empty, false);
        }

        private XmlRpcResult<string> _SaveOrUpdateDocument(string token, string title, string code, string dateCreated, string documentTypeCode, string folderCode, string description, string keywords, 
            string relationship, bool withRelationship,
            string filename, string fileDescription, byte[] fileBytearray, string metadataValues, bool createDocument)
        {
            var result = new XmlRpcResult<string>();

            var guid = Guid.Empty;

            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }

            var userName = string.Empty;
            try
            {
                userName = ClientCache.Instance.GetSessionUser(token);
            }
            catch (InvalidCredentialException ex)
            {
                ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            Document document;

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                // El idioma del documento será el idioma del usuario
                string documentCulture = string.Empty;

                try
                {
                    string extension = string.Empty;

                    if (fileBytearray != null)
                    {
                        // Validacion de ficheros pdf y Word entrados por Ws Soap
                        if (fileBytearray.Length >= 4)
                        {
                            if (fileBytearray[0] == 0x25 && fileBytearray[1] == 0x50 && fileBytearray[2] == 0x44 && fileBytearray[3] == 0x46)
                            {
                                extension = ".pdf";
                            }
                            else if (IsDocx(fileBytearray))
                            {
                                extension = ".docx";
                            }


                            switch (extension.ToLower())
                            {
                                case ".pdf":
                                    using (var stream = new MemoryStream(fileBytearray))
                                    {
                                        PdfReader pdfReader = new PdfReader(stream);
                                        // Leer propiedades
                                        int numberOfPages = pdfReader.NumberOfPages;
                                        string author = pdfReader.Info.ContainsKey("Author") ? pdfReader.Info["Author"] : "Desconocido";
                                        pdfReader.Close();

                                    }

                                    break;
                                case ".docx":
                                    int numeroPaginas = 0;
                                    using (var stream = new MemoryStream(fileBytearray))
                                    {
                                        // Abrir documento Word desde stream
                                        WordDocument wordDocx = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
                                        // Convertir a PDF
                                        DocToPDFConverter converter = new DocToPDFConverter();
                                        Syncfusion.Pdf.PdfDocument pdfDoc = converter.ConvertToPDF(wordDocx);
                                        // Contar páginas
                                        numeroPaginas = pdfDoc.Pages.Count;
                                        // Cerrar documentos
                                        pdfDoc.Close();
                                        wordDocx.Close();
                                    }
                                    break;

                            }
                        }
                    }
                   
                }
                catch (Exception e)
                {
                    return ErrorMessage("0", "No se ha podido crear el documento, posible archivo corrupto " + e.Message);
                }

                var user = UserService.GetUser(userName);

                if (user != null)
                {
                    documentCulture = user.DefaultLanguage;
                }

                //Validación del fichero en caso de existir
                if (createDocument && fileBytearray != null && fileBytearray.Any() && !string.IsNullOrEmpty(filename))
                {
                    var fileValidateResult = FileValidate(new MemoryStream(fileBytearray), filename);
                    if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                    {
                        return ErrorMessage(fileValidateResult.exitvalue.ToString(), fileValidateResult.errormsg);
                    }
                }

                //*** ALTA DOCUMENTO ***//)
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Create)
                {
                    if (string.IsNullOrEmpty(title))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentTitle).ToString(), ApiCommonErrors.MissingDocumentTitle);
                    }

                    var documentType = this.DocumentService.GetDocumentType(!string.IsNullOrEmpty(documentTypeCode) ? documentTypeCode : DocumentType.RootCode);

                    if (documentType == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentType).ToString(), ApiCommonErrors.MissingDocumentType);
                    }

                    if (documentType.IsLocked)
                    {
                        return ErrorMessage(((int)ErrorCodes.LockedDocumentType).ToString(), ApiCommonErrors.LockedDocumentType);
                    }


                    Folder folder;
                    var caseFolderElementCode = string.Empty;
                    if (!string.IsNullOrEmpty(folderCode))
                    {
                        if (folderCode.Contains("#"))
                        {
                            caseFolderElementCode = folderCode.Split('#')[1];
                            folderCode = folderCode.Split('#')[0];
                        }

                        folder = this.DocumentService.GetFolder(folderCode);

                        if (folder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));
                        }


                        //Validamos que el expediente exista, que el hueco exista y que el hueco tenga espacio disponible
                        if (!withRelationship && !string.IsNullOrWhiteSpace(caseFolderElementCode))
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);

                            //El folder no es un expediente ( Expediente no encontrado ).
                            if (cs == null || cs.CaseFolderHolders == null) return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));

                            var cfe = documentService.GetCaseFolderElement(caseFolderElementCode);

                            //No coincide el tipo documental del hueco con el del documento ( Hueco no encontrado ).
                            if (cfe == null || !cfe.DocumentType.Code.Equals(documentTypeCode)) return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);

                            //El hueco no es del tipo de expediente
                            if (cfe.CaseFolderType != cs.EntityType)
                                return ErrorMessage(((int)ErrorCodes.MissingHolderOnCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingHolderOnCaseFolder, caseFolderElementCode, folderCode));

                            var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == folderCode && x.CaseFolderElement.Code == caseFolderElementCode);

                            //Si el hueco ya tiene documentos asignados se valida la cardinalidad
                            if (caseFolderHolder != null)
                            {
                                var cfh = cs.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(caseFolderElementCode));
                                if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                                {
                                    return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString()
                                        , ApiCommonErrors.AllCaseFolderLocationsFilled);
                                }
                            }
                        }


                    }
                    else
                    {
                        folder = documentType.DefaultFolder ?? this.DocumentService.GetFolder(Folder.InboxCode);
                    }

                    if (folder.IsClosed)
                    {
                        return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                    }

                    // Hay que tener en cuenta el modo de entrada del documento si está establecido.
                    DocumentRegistryMode mode = DocumentRegistryMode.Normal;

                    var modeValue = ClientCache.Instance.GetValue(token, CommonApi.ModeKey);

                    if (!string.IsNullOrEmpty(modeValue))
                    {
                        if (modeValue.ToLower() == "input")
                        {
                            mode = DocumentRegistryMode.In;
                        }
                        else
                        {
                            if (modeValue.ToLower() == "output")
                            {
                                mode = DocumentRegistryMode.Out;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(code))
                    {
                        //Por prevensión, se quitan los espacios
                        code = code.Replace(" ", "");

                        if (DocumentService.ExistDocument(code))
                        {
                            return ErrorMessage(((int)ErrorCodes.DuplicateDocumentCode).ToString(), string.Format(ApiCommonErrors.DuplicateDocumentCode, code));
                        }
                    }
                    else
                    {
                        code = DocumentService.GenerateDocumentCode(documentType, folder, mode, true);
                    }

                    document = new Document
                    {
                        Author = userName,
                        Code = code,
                        Description = new CultureString(documentCulture, description),
                        EntityType = documentType,
                        Folder = folder,
                        Title = new CultureString(documentCulture, title),
                        VersionDetail = "Original version",
                        VersionSerieId = Guid.NewGuid(),
                        IsActiveVersion = true,
                        VersionLabel = "1.0",
                        Keywords = GetKeywords(keywords),
                        Language = documentCulture,
                        Mode = mode,
                        WorkflowStateDate = DateTime.Now.ToUniversalTime()
                    };

                    // Comprobamos si habían metadatos para actualizar
                    this.GetMetadata(token, document);

                    // Obtenemos Ip remota
                    FieldValue remoteIpFieldValue = GetRemoteIpFieldValue();

                    if (remoteIpFieldValue != null)
                    {
                        document.FieldValues.Add(remoteIpFieldValue);
                    }

                    // Obtenemos MAC remota
                    var remoteMacFieldValue = GetRemoteMacFieldValue();

                    if (remoteMacFieldValue != null)
                    {
                        document.FieldValues.Add(remoteMacFieldValue);
                    }

                    // Obtenemos el generador de código utilizado
                    var codeGeneratorFieldValue = GetCodeGeneratorFieldValue();

                    if (codeGeneratorFieldValue != null)
                    {
                        document.FieldValues.Add(codeGeneratorFieldValue);
                    }

                    // Obtenemos el dispositivo utilizado
                    var registryDeviceFieldValue = GetRegistryDeviceFieldValue(ClientCache.Instance.GetSessionDeviceToLogin(token));

                    if (registryDeviceFieldValue != null)
                    {
                        document.FieldValues.Add(registryDeviceFieldValue);
                    }

                    // TODO : se podría dar el caso de agregar campos que no pertenecen al tipo del documento, se deberían quitar o devolver un error                                                            

                    CommonWebServices.SetCurrentUserNameLog(token, document.Code);

                    this.DocumentService.SetCaptureValues(document, "webService", "CreateDocument");
                    this.DocumentService.SetRegistryCaptureValues(document, "webService", document.Code);

                    document = this.DocumentService.SaveDocument(document, false);

                    // Hacemos esto porque el SaveDocument actualiza la fecha 
                    if (document.DateCreated != ChageDate(dateCreated))
                    {
                        document.DateCreated = ChageDate(dateCreated);
                    }

                    // Hacemos esto porque puede que en el AfterSave cambien el código 
                    if (document != null)
                    {
                        code = document.Code;
                        guid = document.Id;
                    }

                    if (createDocument)
                    {
                        if (fileBytearray != null && fileBytearray.Any() && !string.IsNullOrEmpty(filename))
                        {
                            UploadFile(token, filename, fileDescription, fileBytearray, document);
                        }
                        if (!string.IsNullOrEmpty(metadataValues))
                        {
                            UpdateMetadataValues(token, document, metadataValues);
                        }
                    }

                    // Si va a un hueco de un expediente, lo asociamos al hueco
                    if (!string.IsNullOrEmpty(caseFolderElementCode))
                    {


                        try
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);
                            DocumentService.AssignDocumentToHolder(cs, document, caseFolderElementCode);
                        }
                        catch (Exception)
                        {
                            return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);
                        }

                    }

                    try
                    {
                        if (document.EntityType != null && document.EntityType.AssociatedWorkflow != null)
                        {
                            var username = ClientCache.Instance.GetSessionUser(token);

                            if (!string.IsNullOrEmpty(username))
                            {
                                if (user != null)
                                {
                                    var workflowStates = this.WorkflowService.GetAllPossibleInitialStates(document);

                                    if (workflowStates != null && workflowStates.Count > 0)
                                    {
                                        document.WorkflowState = workflowStates[0].StateName;
                                    }

                                    document.WorkflowStateDate = DateTime.Now.ToUniversalTime();

                                    var context = new WorkflowContextBase()
                                    {
                                        Content = document,
                                        User = new UserPrincipal(user),
                                        Comments = new CultureString("es-ES", "Nuevo documento desde webservice")
                                    };

                                    WorkflowService.OnCreateItemWithWorkflow(document, context);
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        //Código para capturar excepción
                    }
                    if (withRelationship) RelateBetweenDocuments(document, relationship);
                }

                //*** MODIFICACIÓN DOCUMENTO ***//
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Update)
                {
                    code = ClientCache.Instance.GetSessionEntityCode(token);

                    document = this.DocumentService.GetDocument(code);

                    if (!string.IsNullOrEmpty(title))
                    {
                        if (document.Title == null)
                        {
                            document.Title = new CultureString(documentCulture, title);
                        }
                        else
                        {
                            document.Title.AddValue(documentCulture, title);
                        }
                    }

                    if (!string.IsNullOrEmpty(description))
                    {
                        if (document.Description == null)
                        {
                            document.Description = new CultureString(documentCulture, description);
                        }
                        else
                        {
                            document.Description.AddValue(documentCulture, description);
                        }
                    }

                    Document doc;
                    if (!withRelationship)
                    {                        
                        Folder updatefolder;
                        var uploadcaseFolderElementCode = string.Empty;
                        if (!string.IsNullOrEmpty(folderCode))
                        {
                            if (folderCode.Contains("#"))
                            {
                                uploadcaseFolderElementCode = folderCode.Split('#')[1];
                                folderCode = folderCode.Split('#')[0];
                            }

                            updatefolder = this.DocumentService.GetFolder(folderCode);

                            if (updatefolder == null)
                            {
                                return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));
                            }

                            //Validamos que el expediente exista, que el hueco exista y que el hueco tenga espacio disponible
                            if (!string.IsNullOrWhiteSpace(uploadcaseFolderElementCode))
                            {
                                var cs = DocumentService.GetCaseFolder(updatefolder.Id);

                                //El folder no es un expediente ( Expediente no encontrado ).
                                if (cs == null || cs.CaseFolderHolders == null) return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));

                                var cfe = documentService.GetCaseFolderElement(uploadcaseFolderElementCode);

                                //No coincide el tipo documental del hueco con el del documento ( Hueco no encontrado ).
                                if (cfe == null || !cfe.DocumentType.Code.Equals(documentTypeCode)) return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);

                                //El hueco no es del tipo de expediente
                                if (cfe.CaseFolderType != cs.EntityType)
                                    return ErrorMessage(((int)ErrorCodes.MissingHolderOnCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingHolderOnCaseFolder, uploadcaseFolderElementCode, folderCode));

                                var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == folderCode && x.CaseFolderElement.Code == uploadcaseFolderElementCode);

                                //Si el hueco ya tiene documentos asignados se valida la cardinalidad
                                if (caseFolderHolder != null)
                                {
                                    var cfh = cs.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(uploadcaseFolderElementCode));
                                    if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                                    {
                                        return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString()
                                            , ApiCommonErrors.AllCaseFolderLocationsFilled);
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(uploadcaseFolderElementCode))
                            {
                                try
                                {
                                    var cs = DocumentService.GetCaseFolder(updatefolder.Id);
                                    DocumentService.AssignDocumentToHolder(cs, document, uploadcaseFolderElementCode);
                                }
                                catch (Exception)
                                {
                                    return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);
                                }
                            }
                            else
                            {
                                if(document.Folder.Id != updatefolder.Id)
                                {
                                    var cfh = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolderById(document.Id, document.Folder.Id);
                                    if (cfh != null)
                                        DocumentService.DeleteCaseFolderHolder(cfh);
                                }
                                document.Folder = updatefolder;
                            }

                            doc = this.DocumentService.SaveDocument(document, true, true);

                        }
                        else
                        {
                            doc = this.DocumentService.SaveDocument(document, false, true);
                        }
                    }
                    else
                    {
                         doc = this.DocumentService.SaveDocument(document, false, true);
                    }                   

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, document);

                    CommonWebServices.SetCurrentUserNameLog(token, document.Code);

                    if (doc != null)
                    {
                        code = doc.Code;
                        guid = doc.Id;
                    }
                    if (withRelationship) RelateBetweenDocuments(document, relationship);
                    if (createDocument)
                    {
                        if (fileBytearray.Length >= 1)
                        {
                            // File
                            UploadFile(token, filename, fileDescription, fileBytearray, doc);
                        }
                        if (!string.IsNullOrEmpty(metadataValues))
                        {
                            UpdateMetadataValues(token, doc, metadataValues);
                        }
                    }
                }

                result.exitvalue = code;
                result.guidvalue = guid;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }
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
        /// <param name="relationship">codigos de los documentos a relacionar separados por ',': code1,code2,code3...</param>
        /// <returns>El código del documento creado o actualizado.</returns>
        public XmlRpcResult<string> SaveOrUpdateDocumentRelationship(string token, string title, string code, string documentTypeCode, string folderCode, string description, string keywords, string relationship)
        {
            return _SaveOrUpdateDocument(token, title, code, string.Empty, documentTypeCode, folderCode, description, keywords, relationship, true, 
                string.Empty, string.Empty, null, string.Empty, false);
        }


        private string RelateBetweenDocuments(Document doc,string documentcodes)
        {
            //validando parametro
            var relationsTypeGroup = ContentService.FindAllRelationsTypesGroup();
            var listCode = new List<string>();

            if (documentcodes.IsNullOrEmpty()) return string.Empty;//error

            if (documentcodes.Contains(','))
            {
                listCode.AddRange(documentcodes.Split(','));
            }
            else
            {
                listCode.Add(documentcodes);
            }
            var relationtypes = new List<RelationTypeGroup>();
            var documents = new List<Document>();

            foreach (var code in listCode)
            {
                if (code.Contains('#'))
                {
                    var document = documentService.GetDocument(code.Split('#')[0]);
                    if (document != null) documents.Add(document);
                    if (!string.IsNullOrEmpty(code.Split('#')[1]))
                    {
                        var relation = contentService.FindAllRelationsTypesGroup().Where(x => x.Name == code.Split('#')[1]).FirstOrDefault(); 
                        relationtypes.Add(relation);
                    }
                    else
                    {
                        var relation = contentService.FindAllRelationsTypesGroup().Where(x=>x.Name.ToLower()== "bidirectionalrelation").FirstOrDefault();
                        relationtypes.Add(relation);
                    }

                }
                else
                {
                    var document = documentService.GetDocument(code);
                    if (document != null) documents.Add(document);
                    var relation = contentService.FindAllRelationsTypesGroup().Where(x => x.Name.ToLower() == "bidirectionalrelation").FirstOrDefault();
                    relationtypes.Add(relation);
                }
                
                
            }

            if (documents.Count > 0)
            {

                for (int i = 0; i < documents.Count; i++)
                {
                    if (ContentService.FindAllContentRelations(doc).Where(x => x.Target == documents[i]).Count() == 0)
                    {
                        ContentService.SaveContentRelation(new ContentRelation { Source = doc, Target = documents[i], RelationType = relationtypes[i]?.RelationTypeForSourceContent });
                    }
                    // Si la relación docRel-doc ya existía no la duplico
                    if (ContentService.FindAllContentRelations(documents[i]).Where(x => x.Target == doc).Count() == 0)
                    {
                        ContentService.SaveContentRelation(new ContentRelation { Source = documents[i], Target = doc, RelationType = relationtypes[i].RelationTypeIdForTargetContent });
                    }
                }

                //Se actualiza el documento indicando que tiene relaciones
                if (!doc.HasRelations)
                {
                    doc.HasRelations = true;
                    DocumentService.SaveDocument(doc, false);
                }
                return string.Empty;//mensaje de ok
            }
            else
            {
                return string.Empty;//mensaje de error
            }
        }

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
        public XmlRpcResult<string> SaveOrUpdateFolder(string token, string title, string code, string folderTypeCode, string parentCode, string description, string keywords)
        {
            var result = new XmlRpcResult<string>();
           
            var userName = string.Empty;

            try
            {
                userName = ClientCache.Instance.GetSessionUser(token);
            }
            catch (InvalidCredentialException ex)
            {
                ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] {"Folder_Edit"}))
                {
                    return ErrorMessage(((int) ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar carpetas"));
                }
                
                string culture = string.Empty;
               
                var user = UserService.GetUser(userName);

                if (user != null)
                {
                    culture = user.DefaultLanguage;
                }

                Folder folder;

                //*** ALTA CARPETA ***//)
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Create)
                {                    
                    if (string.IsNullOrEmpty(title))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingName).ToString(), ApiCommonErrors.MissingName);
                    }                    

                    var folderType = this.DocumentService.GetFolderType(!string.IsNullOrEmpty(folderTypeCode) ? folderTypeCode : FolderType.RootCode);

                    if (folderType == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingFolderType).ToString(), ApiCommonErrors.MissingFolderType);
                    }                                      

                    Folder parentFolder;
                    if (!string.IsNullOrEmpty(parentCode))
                    {
                        parentFolder = this.DocumentService.GetFolder(parentCode);

                        if (parentFolder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, parentCode));
                        }

                        if (parentFolder.IsClosed)
                        {
                            return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                        }                        
                    }
                    else
                    {
                        parentFolder = DocumentService.GetFolder(Folder.RootCode);
                    }

                    if (!string.IsNullOrEmpty(code))
                    {
                        if (DocumentService.GetFolder(code) != null)
                        {
                            return ErrorMessage(((int)ErrorCodes.DuplicateCode).ToString(), string.Format(ApiCommonErrors.DuplicateCode, code));
                        }
                    }
                    else
                    {
                        code = DocumentService.GenerateFolderCode(parentFolder, true);
                    }

                    folder = new Folder
                                 {
                                     Title = new CultureString(culture, title),
                                     Code = code,
                                     Description = new CultureString(culture,description),
                                     Keywords = GetKeywords(keywords),
                                     Language = culture,
                                     Author = userName,
                                     Parent = parentFolder,
                                     EntityType = folderType
                                 };

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, folder);

                    folder = this.DocumentService.SaveFolder(folder, false);

                    if (folder != null)
                    {
                        code = folder.Code;
                    }
                }

                //** MODIFICACIÓN DE CARPETA **//
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Update)
                {
                    code = ClientCache.Instance.GetSessionEntityCode(token);
                    var rebuildPermissions = false;

                    folder = this.DocumentService.GetFolder(code);

                    if (folder == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folder));
                    }

                    if (!string.IsNullOrEmpty(title))
                    {
                        if (folder.Title == null)
                        {
                            folder.Title = new CultureString(culture, title);
                        }
                        else
                        {
                            folder.Title.AddValue(culture, title);
                        }
                    }

                    if (!string.IsNullOrEmpty(description))
                    {
                        if (folder.Description == null)
                        {
                            folder.Description = new CultureString(culture, description);
                        }
                        else
                        {
                            folder.Description.AddValue(culture, description);
                        }                   
                    }
                    
                    // parentCode                   
                    if (!string.IsNullOrEmpty(parentCode))
                    {
                        var parentFolder = this.DocumentService.GetFolder(parentCode);

                        if (parentFolder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, parentCode));
                        }

                        if (parentFolder.IsClosed)
                        {
                            return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                        }

                        if (folder.Code == parentFolder.Code)
                        {
                            // Protección contra bucles infinitos
                            return ErrorMessage(((int)ErrorCodes.InvalidParentFolder).ToString(), string.Format(ApiCommonErrors.InvalidParentFolder, parentCode));
                        }

                        if (folder.Parent.Code == parentFolder.Code)
                        {
                            rebuildPermissions = true;
                        }

                        if (GlobalSettings.Current.DoNotRecalculatePermissions)
                        {
                            int Nchildren = ContentService.FindAllContentsQueryOver().Where(x => x.Parent == folder).RowCount();
                            rebuildPermissions = !(DocumentService.IsGreaterThanLimit(Nchildren));
                            // Si el # de hijos no supera el numero limite de config, entonces tenemos en cuenta los nietos del folder
                            if (rebuildPermissions) rebuildPermissions = !(DocumentService.IsGreaterThanLimit(folder.GetChildCount(true)));

                            if (!rebuildPermissions)
                            {
                                if (user != null)
                                {
                                    var userPrincipal = new UserPrincipal(user);
                                    var AuditService = ServiceLocator.Current.GetInstance<IAuditService>();
                                    AuditService.RegisterEntityAction(EventAction.NotRecalculatePermissions, userPrincipal, folder, folder.Id, $"No se recalculo permisos de: {folder.Name} [{folder.Code}]");
                                }
                            }
                        }

                        folder.Parent = parentFolder;
                    }

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, folder);

                    folder = this.DocumentService.SaveFolder(folder, rebuildPermissions);

                    if (folder != null)
                    {
                        code = folder.Code;
                    }
                }

                result.exitvalue = code;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Da de alta o actualiza una carpeta
        /// Creará un nueva carpeta cuando se haya abierto la sesión con la función
        /// IniciaSesion() y el valor “{Create}” en el parámetro de acceso. Si se ha abierto la sesión con
        /// el valor de un código de carpeta, esta función modificará dicha carpeta.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="title">Nombre de la carpeta</param>
        /// <param name="code">Codigo de la carpeta a modificar, en el caso de un alta se utiliza el generador de códigos configurado en abox</param>
        /// <param name="caseFolderTypeCode">Código del tipo de carpeta (sólo para nuevas carpetas), de no indicarlo será el tipo raíz</param>
        /// <param name="parentCode">Opcional, código de la carpeta padre, por defecto será la carpeta raíz</param>
        /// <param name="description">Descripción de la carpeta (puede contenter HTML)</param>
        /// <param name="keywords">Códigos de palabras clave, separadas por comas: code1,code2,...</param>
        /// <returns>Código del error (número negativo) o código de la carpeta generada</returns>
        public XmlRpcResult<string> SaveOrUpdateCaseFolder(string token, string title, string code, string caseFolderTypeCode, string parentCode, string description, string keywords)
        {
            var result = new XmlRpcResult<string>();

            var userName = string.Empty;

            try
            {
                userName = ClientCache.Instance.GetSessionUser(token);
            }
            catch (InvalidCredentialException ex)
            {

                ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);

            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "CaseFolder_Edit" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar expedientes"));
                }

                string culture = string.Empty;

                var user = UserService.GetUser(userName);

                if (user != null)
                {
                    culture = user.DefaultLanguage;
                }

                CaseFolder caseFolder;

                //*** ALTA CARPETA ***//)
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Create)
                {
                    //Por prevensión, se quitan los espacios
                    code = code.Replace(" ", "");

                    if (string.IsNullOrEmpty(title))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingName).ToString(), ApiCommonErrors.MissingName);
                    }

                    var caseFolderType = this.DocumentService.GetCaseFolderType(!string.IsNullOrEmpty(caseFolderTypeCode) ? caseFolderTypeCode : CaseFolderType.RootCode);

                    if (caseFolderType == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingCaseFolderType).ToString(), ApiCommonErrors.MissingFolderType);
                    }  


                    Folder parentFolder;
                    if (!string.IsNullOrEmpty(parentCode))
                    {
                        parentFolder = this.DocumentService.GetFolder(parentCode);

                        if (parentFolder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, parentCode));
                        }

                        if (parentFolder.IsClosed)
                        {
                            return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                        }
                    }
                    else
                    {
                        parentFolder = caseFolderType.DefaultFolder;
                    }

                    if (!string.IsNullOrEmpty(code))
                    {
                        if (DocumentService.GetCaseFolder(code) != null)
                        {
                            return ErrorMessage(((int)ErrorCodes.DuplicateCode).ToString(), string.Format(ApiCommonErrors.DuplicateCode, code));
                        }
                    }
                    else
                    {
                        code = DocumentService.GenerateCaseFolderCode(caseFolderType, parentFolder, true);
                    }

                    caseFolder = new CaseFolder
                    {
                        Title = new CultureString(culture, title),
                        Code = code,
                        Description = new CultureString(culture, description),
                        Keywords = GetKeywords(keywords),
                        Language = culture,
                        Author = userName,
                        Parent = parentFolder,
                        EntityType = caseFolderType,
                        WorkflowStateDate = DateTime.Now.ToUniversalTime()
                    };



                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, caseFolder);

                    caseFolder = this.DocumentService.SaveCaseFolder(caseFolder, false);

                    try
                    {
                        if (caseFolder.EntityType != null && caseFolder.EntityType.AssociatedWorkflow != null)
                        {
                            var username = ClientCache.Instance.GetSessionUser(token);

                            if (!string.IsNullOrEmpty(username))
                            {
                                if (user != null)
                                {
                                    var workflowStates = this.WorkflowService.GetAllPossibleInitialStates(caseFolder);

                                    if (workflowStates != null && workflowStates.Count > 0)
                                    {
                                        caseFolder.WorkflowState = workflowStates[0].StateName;
                                    }

                                    caseFolder.WorkflowStateDate = DateTime.Now.ToUniversalTime();

                                    var context = new WorkflowContextBase()
                                    {
                                        Content = caseFolder,
                                        User = new UserPrincipal(user),
                                        Comments = new CultureString("es-ES", "Nuevo expediente desde webservice")
                                    };

                                    WorkflowService.OnCreateItemWithWorkflow(caseFolder, context);
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        //Código para capturar excepción
                    }

                    if (caseFolder != null)
                    {
                        code = caseFolder.Code;
                    }
                }

                //** MODIFICACIÓN DE CARPETA **//
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Update)
                {
                    code = ClientCache.Instance.GetSessionEntityCode(token);
                    var rebuildPermissions = false;

                    caseFolder = this.DocumentService.GetCaseFolder(code);

                    if (caseFolder == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, caseFolder));
                    }

                    if (!string.IsNullOrEmpty(title))
                    {
                        if (caseFolder.Title == null)
                        {
                            caseFolder.Title = new CultureString(culture, title);
                        }
                        else
                        {
                            caseFolder.Title.AddValue(culture, title);
                        }
                    }

                    if (!string.IsNullOrEmpty(description))
                    {
                        if (caseFolder.Description == null)
                        {
                            caseFolder.Description = new CultureString(culture, description);
                        }
                        else
                        {
                            caseFolder.Description.AddValue(culture, description);
                        }
                    }

                    // parentCode                   
                    if (!string.IsNullOrEmpty(parentCode))
                    {
                        var parentFolder = this.DocumentService.GetFolder(parentCode);

                        if (parentFolder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, parentCode));
                        }

                        if (parentFolder.IsClosed)
                        {
                            return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                        }

                        if (caseFolder.Code == parentFolder.Code)
                        {
                            // Protección contra bucles infinitos
                            return ErrorMessage(((int)ErrorCodes.InvalidParentFolder).ToString(), string.Format(ApiCommonErrors.InvalidParentFolder, parentCode));
                        }

                        if (caseFolder.Parent.Code == parentFolder.Code)
                        {
                            rebuildPermissions = true;
                        }

                        if (GlobalSettings.Current.DoNotRecalculatePermissions)
                        {
                            int Nchildren = ContentService.FindAllContentsQueryOver().Where(x => x.Parent == caseFolder).RowCount();
                            rebuildPermissions = !(DocumentService.IsGreaterThanLimit(Nchildren));
                            // Si el # de hijos no supera el numero limite de config, entonces tenemos en cuenta los nietos del folder
                            if (rebuildPermissions) rebuildPermissions = !(DocumentService.IsGreaterThanLimit(caseFolder.GetChildCount(true)));

                            if (!rebuildPermissions)
                            {
                                if(user != null)
                                {
                                    var userPrincipal = new UserPrincipal(user);
                                    var AuditService = ServiceLocator.Current.GetInstance<IAuditService>();
                                    AuditService.RegisterEntityAction(EventAction.NotRecalculatePermissions, userPrincipal, caseFolder, caseFolder.Id, $"No se recalculo permisos de: {caseFolder.Name} [{caseFolder.Code}]");
                                }
                            }
                        }

                        caseFolder.Parent = parentFolder;
                    }

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, caseFolder);

                    caseFolder = this.DocumentService.SaveCaseFolder(caseFolder, rebuildPermissions);

                    if (caseFolder != null)
                    {
                        code = caseFolder.Code;
                    }
                }

                result.exitvalue = code;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Añade al contenido metadatos que se actualizarán al guardarlo
        /// </summary>
        /// <param name="token"></param>
        /// <param name="content"></param>
        internal void GetMetadata(string token, StaticContent content)
        {
            var fieldValues = ClientCache.Instance.GetFieldValues(token);

            if (fieldValues != null)
            {
                foreach (var cacheFieldValue in fieldValues)
                {
                    var field = CustomFieldService.GetField(cacheFieldValue.Key);

                    if (field != null)
                    {                        

                        content.SetFieldValue(field,cacheFieldValue.Value);
                    }
                }
            }
        }

        /// <summary>
        /// Añade al contenido metadatos que se actualizarán al guardarlo
        /// </summary>
        /// <param name="token"></param>
        /// <param name="doc"></param>
        /// <param name="nit"></param>
        /// <param name="name"></param>
        private void StepSaveMetadataEmpresa(string token, Document doc, string nit, string name)
        {
            try
            {
                Organization org = null;
                Field acua_proveedor = null;

                if (string.IsNullOrEmpty(nit))
                    return;


                org = UserService.GetOrganization(nit);

                acua_proveedor = CustomFieldService.GetField("acua_proveedor");

                if (org != null && acua_proveedor != null)
                {
                    doc.SetFieldValue(acua_proveedor, org.Id.ToString());
                    OrganizationContent content = (OrganizationContent)org.Content;
                    ContentService.SaveContent(content);
                    doc.SetFieldValue(acua_proveedor, org.Id.ToString());
                }
                else
                {
                    OrganizationType organizationType = UserService.FindOrganizationTypesByCode("Org.Corresp").FirstOrDefault();//Ext. Corresponsal
                    Organization parentOrganization = UserService.GetOrganization("ACUA-T");//CORRESPONSALES EXT.

                    if (organizationType != null && parentOrganization != null)
                    {
                        OrganizationContent content = new OrganizationContent()
                        {
                            Code = nit,
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.UtcNow,
                        };

                        content = (OrganizationContent)ContentService.SaveContent(content);
                        org = new Organization()
                        {
                            Code = nit,
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.UtcNow,
                            Enabled = true,
                            Name = name,
                            OrganizationType = organizationType,
                            Parent = parentOrganization,
                            Content = content
                        };
                        org = UserService.SaveOrganization(org);
                        doc.SetFieldValue(acua_proveedor, org.Id.ToString());

                    }
                    else
                    {
                        throw new ArgumentException($"TipoOrg: {organizationType} - Parent:{parentOrganization}");
                    }

                }

            }
            catch (Exception e)
            {

                throw new ArgumentException($"StepSaveMetadataEmpresa - {e.Message}");
            }
            
        }

        /// <summary>
        /// Devuelve un listado de palabras clave
        /// </summary>
        /// <param name="keywords">Ids o códigos separados por comas</param>
        /// <returns></returns>
        private IList<Keyword> GetKeywords(string keywords)
        {
            var serializedKeywords = new List<Keyword>();

            var keywordList = keywords.Trim(' ').Split(',');

            foreach (var id in keywordList)
            {             
                if (string.IsNullOrEmpty(id)) continue;

                var keyword = id.IsGuid() 
                    ? DocumentService.GetKeyword(new Guid(id)) 
                    : DocumentService.GetKeyword(id);

                if (keyword != null)
                {
                    serializedKeywords.Add(keyword);
                }
            }

            return serializedKeywords;
        }

        /// <summary>
        /// Devuelve fecha de creacion, esta no puede ser mayor al dia actual
        /// </summary>
        /// <param name="creationDate">Recibe fecha de creacion</param>
        /// <returns></returns>
        private DateTime ChageDate(string creationDate, string mssg = "")
        {
            try
            {
                if (!string.IsNullOrEmpty(creationDate) && DateTime.Parse(creationDate) < DateTime.Now)
                {
                    if (DateTime.TryParse(creationDate, out DateTime DateCreated))
                    {
                        return DateCreated.ToUniversalTime();
                    }
                    else
                    {
                        mssg = "ErrorInterno";
                    }

                    return DateTime.Now.ToUniversalTime();
                }

                return DateTime.Now.ToUniversalTime();
            }
            catch (Exception e)
            {
                throw new ArgumentException($"ErrorInterno: {e.Message}");
            }
        }


        /// <summary>
        /// Obtiene un FieldValue con la Ip de la máquina que ha llamado al webservice
        /// </summary>
        /// <returns></returns>
        private FieldValue GetRemoteIpFieldValue()
        {
            var remoteIpField = CustomFieldService.GetField("captureIp");

            if (remoteIpField != null)
            {
                return new FieldValue
                {
                    Field = remoteIpField,
                    Value = System.Web.HttpContext.Current.Request.RealUserHostAddress()
                };
            }

            return null;
        }

        /// <summary>
        /// Obtiene un FieldValue con la Mac de la máquina que ha llamado al webservice
        /// </summary>
        /// <returns></returns>
        private FieldValue GetRemoteMacFieldValue()
        {
            var remoteMacField = CustomFieldService.GetField("captureMac");

            if (remoteMacField != null)
            {
                return new FieldValue
                {
                    Field = remoteMacField,
                    Value = NetworkHelper.GetMAC(NetworkHelper.GetIP(System.Web.HttpContext.Current.Request.RealUserHostAddress()))
                };
            }

            return null;
        }

        /// <summary>
        /// Obtiene un FieldValue con el generador de códigos utilizado
        /// </summary>
        /// <returns></returns>
        private FieldValue GetCodeGeneratorFieldValue()
        {
            var codeGenerator = CustomFieldService.GetField("codeGenerator");

            if (codeGenerator != null)
            {
                return new FieldValue
                {
                    Field = codeGenerator,
                    Value = DocumentSettings.Current.DocumentsCodeGenerator
                };
            }

            return null;
        }

        /// <summary>
        /// Obtiene un FieldValue con el dispositivo utilizado en la sesión.
        /// </summary>
        /// <returns></returns>
        private FieldValue GetRegistryDeviceFieldValue(string deviceToLogin)
        {
            var codeGenerator = CustomFieldService.GetField("registryDevice");

            if (codeGenerator != null)
            {
                return new FieldValue
                {
                    Field = codeGenerator,
                    Value = deviceToLogin
                };
            }

            return null;
        }
        
        /// <summary>
        /// Finaliza la sesión. Tras esta llamada ya no es posible utilizar el valor de pass para llamar a más
        /// funciones.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>0 si no hay ningún error.</returns>
        public XmlRpcResult<int> CierraSesion(string token)
        {
            return CommonWebServices.CierraSesion(token);
        }


        public void Dispose()
        {
            DbSession.CloseDbSession();
        }


        /// <summary>
        /// Devuelve el id del document a partir del código
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código del documento</param>
        /// <returns>id del documento, -1 si no existe</returns>
        public XmlRpcResult<string> GetDocumentId(string token, string code)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            if (string.IsNullOrEmpty(code))
            {
                return ErrorMessage(((int)ErrorCodes.MissingDocumentCode).ToString(), ApiCommonErrors.MissingDocumentCode);
            }

            var document = DocumentService.GetDocument(code);

            if (document == null)
            {
                return ErrorMessage(((int)ErrorCodes.DocumentNotFound).ToString(), string.Format(ApiCommonErrors.DocumentNotFound, code));
            }

            return new XmlRpcResult<string>{ exitvalue = document.Id.ToString(), errormsg = string.Empty};            
        }

        /// <summary>
        /// Guarda una nueva versión del documento
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="code">Código o identificador del documento a partir del cual se creará la nueva versión</param>
        /// <param name="majorVersion">Indica si será un verión mayor (1.0, 2.0), en caso contrario será menor (0.1, 0.2) Posibles valores: true, false, 1, 0</param>
        /// <param name="description">Descripción del cambio de versión</param>
        /// <param name="mainFileName">Nombre del anexo principal para la nueva versión</param>        
        /// <param name="mainFileBase64">Anexo principal de la nueva versión. Fichero codificado en base64, pasado como un array de bytes</param>
        /// <returns>Número de versión, -1 en caso de error</returns>
        public XmlRpcResult<string> SaveVersion(string token, string code, bool majorVersion, string description, string mainFileName, byte[] mainFileBase64)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            var result = new XmlRpcResult<string>();

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                var versionLabel = string.Empty;

                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Create)
                {
                    if (string.IsNullOrEmpty(code))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentCode).ToString(), ApiCommonErrors.MissingDocumentCode);

                    }
                    var document = GetDocument(code);

                    if (document == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.DocumentNotFound).ToString(), string.Format(ApiCommonErrors.DocumentNotFound, code));
                    }

                    // Comprobamos si el tipo es versionable
                    var documentType = document.EntityType as DocumentType;

                    if (documentType != null)
                    {
                        if (!documentType.Versionable)
                        {
                            return ErrorMessage(((int)ErrorCodes.DocumentTypeNoVersionable).ToString(), string.Format(ApiCommonErrors.DocuemntTypeNoVersionable, documentType.Name.ToString()));                            
                        }
                    }

                    var newVersion = DocumentService.GetNewVersion(document.VersionSerieId, majorVersion, description);

                    versionLabel = newVersion.VersionLabel;

                    // Actualizamos anexo principal de la nueva versión
                    var mimeType = MimeHelper.MimeType(mainFileName);

                    Stream stream = new MemoryStream(mainFileBase64);

                    var file = new File
                                   {
                                       DateCreated = DateTime.Now,
                                       DateModified = DateTime.Now,
                                       Code = string.Format("{0}_{1}", document.Code, DateTime.Now.Ticks),
                                       Description = description,
                                       Name = mainFileName,
                                       Size = stream.Length,
                                       RepositoryName = DocumentModule.DocumentRepository,
                                       MimeType = mimeType,
                                       Path = Guid.NewGuid() + "_" + mainFileName
                                   };

                    // Guardamos fichero físico
                    var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);

                    repository.SaveContent(stream, file);

                    // Marcamos la versión como record si el tipo acepta records
                    if (DocumentSettings.Current.HasRecords && ((DocumentType)newVersion.EntityType).Record)
                    {
                        newVersion.IsRecord = true;
                    }

                    // Guardadmos fichero lógico
                    ContentService.SaveFile(file, true);

                    newVersion.MainFile = file;

                    newVersion.AddChildren(file);

                    DocumentService.SaveDocument(newVersion, true);
                }

                result.exitvalue = versionLabel;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }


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
        /// <param name="code">El código o identificador del documento. En el caso de querer especificar una versión concreta del documento
        /// lo indicaremos como en el siguiente ejemplo: "105421#version2.1", siendo 105421 el código y 2.1 la versión.
        /// Si no se indica la versión se considera la versión activa para ese código</param>
        /// <returns>Xml de respuesta</returns>        
        public XmlRpcResult<string> GetDocumentInfo(string token, string code)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {


                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (string.IsNullOrEmpty(code))
            {
                return ErrorMessage(((int)ErrorCodes.MissingDocumentCode).ToString(), ApiCommonErrors.MissingDocumentCode);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                }

                var version = string.Empty;

                if (code.Contains("#version"))
                {
                    var codeVersion = code.Replace("version", "").Split('#');
                    code = codeVersion[0];
                    version = codeVersion[1];
                }

                var document = SerializableDocumentList.BuildFromDocumentList(new List<Document> {  GetDocument(code,version)  });

                if (document == null)
                {
                    return ErrorMessage(((int)ErrorCodes.DocumentNotFound).ToString(), string.Format(ApiCommonErrors.DocumentNotFound, code));
                }

                return new XmlRpcResult<string> { exitvalue = CommonApi.Serialize(document), errormsg = string.Empty };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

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
        public XmlRpcResult<string> GetDocumentVersionInfo(string token, string code, string versionLabel)
        {
            try
            {


                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {

                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (string.IsNullOrEmpty(code))
            {
                return ErrorMessage(((int)ErrorCodes.MissingDocumentCode).ToString(), ApiCommonErrors.MissingDocumentCode);
            }            

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                }

                var document = SerializableDocumentList.BuildFromDocumentList(new List<Document> { DocumentService.GetDocument(code, versionLabel) });

                if (document == null)
                {
                    return ErrorMessage(((int)ErrorCodes.DocumentNotFound).ToString(), string.Format(ApiCommonErrors.DocumentNotFound, code));
                }

                return new XmlRpcResult<string> { exitvalue = CommonApi.Serialize(document), errormsg = string.Empty };                
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Obtiene la información básica y la estructura de un expediente
        /// <code>
        ///     <caseFolder xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
        ///         <id></id>
        ///         <code></code>
        ///         <title></title>
        ///         <author></author>
        ///         <description></description>
        ///         <isProtected></isProtected> 
        ///         <isClosed></isClosed>
        ///         <isArchived></isArchived>
        ///         <isLabeled></isLabeled>
        ///         <caseFolderType></caseFolderType>
        ///         <workflowState></workflowState>
        ///         <workflowStateDate></workflowStateDate>
        ///         <caseFolderElements>
        ///             <caseFolderElement>
        ///                 <code></code>
        ///                 <name></name>
        ///                 <description></description>
        ///                 <mandatory></mandatory>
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
        public XmlRpcResult<string> GetCaseFolderInfo(string token, string code)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);


            }
            catch (InvalidCredentialException ex)
            {

                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (string.IsNullOrEmpty(code))
            {
                return ErrorMessage(((int)ErrorCodes.MissingDocumentCode).ToString(), ApiCommonErrors.MissingDocumentCode);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "CaseFolder_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                }

                var caseFolder = DocumentService.GetCaseFolder(code);

                if (caseFolder == null)
                {
                    return ErrorMessage(((int)ErrorCodes.CaseFolderNotFound).ToString(), string.Format(ApiCommonErrors.CaseFolderNotFound, code));
                }

                var caseFolderSerializable = SerializableCaseFolderList.BuildFromCaseFolderList(new List<CaseFolder> { caseFolder });                

                return new XmlRpcResult<string> { exitvalue = CommonApi.Serialize(caseFolderSerializable), errormsg = string.Empty };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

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
        public XmlRpcResult<string> FindAllKeywords(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Keyword_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar palabras clave"));
                }

                var keywords = SerializableKeywordList.BuildFromKeywordList(DocumentService.FindAllKeywords().OrderBy(x => x.Word));

                return new XmlRpcResult<string>
                                 {
                                     exitvalue = CommonApi.Serialize(keywords),
                                     errormsg = string.Empty
                                 };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Envia un correo electrónico desde abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada. El usuario autenticado debe ser super, partner o admin.</param>        
        /// <param name="recipient">Dirección de correo válida a la que se enviará el correo, o bien código de un usuario registrado</param>       
        /// <param name="subject">Asunto del correo</param>
        /// <param name="body">Cuerpo del correo</param>
        /// <returns>0 si no ha habido ningún error</returns>
        public XmlRpcResult<int> SendMail(string token, string recipient, string subject, string body)
        {
            return CommonWebServices.SendMail(token, recipient, subject, body);
        }


        /// <summary>
        /// Elimina un documento de la base de datos.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>        
        /// <returns>0 si no hay errores, -1 en caso contrario</returns>
        public XmlRpcResult<int> DeleteDocument(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultIntErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                var username = ClientCache.Instance.GetSessionUser(token);

                if (!AuthorizationService.CheckAccess(username, new[] { "Document_Delete" }))
                {
                    return ErrorMessage((int)ErrorCodes.InvalidPermissions, string.Format(ApiCommonErrors.InvalidPermissions, "borrar documentos"));
                }

                var documentCode = DocumentService.GetDocument(ClientCache.Instance.GetSessionEntityCode(token));

                if (documentCode == null)
                {
                    return ErrorMessage((int)ErrorCodes.DocumentNotFound, string.Format(ApiCommonErrors.DocumentNotFound, documentCode));
                }                                

                var user = UserService.GetUser(username);

                if (user == null)
                {
                    return ErrorMessage((int)ErrorCodes.DeleteDocumentFailure, string.Format(ApiCommonErrors.DeleteDocumentFailure, "No existe ningún usuario con código " + username));
                }

                var principal = new UserPrincipal(user);

                try
                {
                    DocumentService.DeleteDocument(documentCode, principal);
                }
                catch (Exception ex)
                {
                    return ErrorMessage((int)ErrorCodes.DeleteDocumentFailure, string.Format(ApiCommonErrors.DeleteDocumentFailure, ex.Message));
                }

                return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }


        /// <summary>
        /// Obtiene un listado de las acciones de workflow realizables sobre el documento especificado.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns>Un array con el listado de acciones.</returns>
        public XmlRpcResult<string[]> GetWorkflowActions(string token)
        {
            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Workflow_View" }))
                {
                    return ErrorMessage(new []{((int)ErrorCodes.InvalidPermissions).ToString()}, string.Format(ApiCommonErrors.InvalidPermissions, "consultar el workflow"));
                }

                var user = UserService.GetUser(ClientCache.Instance.GetSessionUser(token));

                var principal = new UserPrincipal(user);

                var document = DocumentService.GetDocument(ClientCache.Instance.GetSessionEntityCode(token));

                CaseFolder caseFolder = null;
                if (document  == null)
                {
                    caseFolder = DocumentService.GetCaseFolder(ClientCache.Instance.GetSessionEntityCode(token));
                    var workflowContext = new WorkflowContextBase()
                    {
                        Content = caseFolder,
                        User = principal
                    };

                    var nextActions = WorkflowService.GetWorkflowTransitions(principal, caseFolder, workflowContext);

                    var actionList = (from a in nextActions select a.TransitionName).ToArray();

                    return new XmlRpcResult<string[]>
                    {
                        exitvalue = actionList,
                        errormsg = string.Empty
                    };
                }
                else {

                    var workflowContext = new WorkflowContextBase()
                    {
                        Content = document,
                        User = principal
                    };

                    var nextActions = WorkflowService.GetWorkflowTransitions(principal, document, workflowContext);

                    var actionList = (from a in nextActions select a.TransitionName).ToArray();

                    return new XmlRpcResult<string[]>
                    {
                        exitvalue = actionList,
                        errormsg = string.Empty
                    };
                }
                
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Ejecuta una transición del workflow sobre el documento activo en la sesión.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="action">Nombre de la transición que se va a ejecutar. Permite expresión regular.</param>
        /// <returns>0 si se ha ejecutado correctamente, -1 en caso de error</returns>
        public XmlRpcResult<int> DoWorkflowAction(string token, string action)
        {
            try
            {
                DbSession.OpenDbSession();

                var user = UserService.GetUser(ClientCache.Instance.GetSessionUser(token));

                var principal = new UserPrincipal(user);

                var contentStatic = (StaticContent)DocumentService.GetDocument(ClientCache.Instance.GetSessionEntityCode(token)) ?? DocumentService.GetCaseFolder(ClientCache.Instance.GetSessionEntityCode(token));

                var content = (IWorkflableContent) contentStatic;

                if(content == null)
                    return ErrorMessage((int)ErrorCodes.DocumentNotFound, string.Format(ApiCommonErrors.DocumentNotFound, action));

                if (action.Equals("[ResetWorkflow]"))
                {
                    DocumentService.ResetWorkflow(contentStatic, content.Id, principal);
                }
                else
                {
                    var transitions =
                        WorkflowService.GetWorkflowTransitions(principal, content, null)
                            .Where(x => new Regex(@"^" + action + "$").IsMatch(x.TransitionName))
                            .ToList();
                    if (transitions.Any())
                    {
                        var transitionsInfo = transitions.Where(x => !x.GuardFails);
                        if (transitionsInfo.Any())
                        {
                            var transitionInfo = transitionsInfo.First();
                            var context = new WorkflowContextBase(content.WorkflowState, transitionInfo.TransitionName,
                                principal)
                            {
                                Comments = new CultureString(CultureInfo.CurrentUICulture.Name, string.Empty),
                                Content = content
                            };
                            var result = WorkflowService.ExecuteWorkflow(content, context);

                            if (!result.IsSuccess)
                            {
                                return ErrorMessage((int) ErrorCodes.NotExecutedAction,
                                    ApiCommonErrors.NotExecutedAction);
                            }
                        }
                        else
                        {
                            return ErrorMessage((int) ErrorCodes.GuardFailMessage,
                                string.Format(ApiCommonErrors.GuardFailMessage, transitions.First().GuardFailMessage));
                        }
                    }
                    else
                    {
                        return ErrorMessage((int) ErrorCodes.InvalidTransitionName,
                            string.Format(ApiCommonErrors.InvalidTransitionName, action));
                    }
                }
                return new XmlRpcResult<int>
                               {
                                   exitvalue = 0,
                                   errormsg = string.Empty
                               };
            }
            catch(Exception ex)
            {
                return ErrorMessage((int)ErrorCodes.NotExecutedAction, ex.ToString());
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Obtiene el idioma del usuario actual asociado al token
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <returns></returns>
        public XmlRpcResult<string> GetUserLanguage(string token)
        {
            return CommonWebServices.GetUserLanguage(token);
        }

        /// <summary>
        /// Establece el modo de alta. Los valores admitidos actualmente son "input", "output" o en blanco
        /// para el modo normal por defecto.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="mode">El código del modo de alta.</param>
        /// <returns>0 si se usa un modo correcto, -2 si el modo no es válido y -1 si no se está en modo alta de documento.</returns>
        public XmlRpcResult<int> SetMode(string token, string mode)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            if (ClientCache.Instance.GetSessionLevel(token) != ClientCache.AccessLevel.Create)
            {
                return ErrorMessage((int) ErrorCodes.InvalidLevelAccess, ApiCommonErrors.InvalidLevelAccess);                
            }

            if (mode != "input" && mode != "output" && mode != "normal" && !string.IsNullOrEmpty(mode))
            {
                return ErrorMessage((int)ErrorCodes.InvalidDocumentMode, ApiCommonErrors.InvalidDocumentMode);
            }

            ClientCache.Instance.AddValue(token, CommonApi.ModeKey, mode);

            return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };
        }


        /// <summary>
        /// Obtiene el valor de una entrada de configuración
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="key">Código de la entrada de configuración</param>
        /// <param name="section">Nombre de la sección en la que se encuentra la clave, generalmente se corresponde con el nombre del módulo</param>
        /// <returns>valor de la clave o -1 en caso de error</returns>
        public XmlRpcResult<string> GetConfigurationValue(string token, string section, string key)
        {
            return CommonWebServices.GetConfigurationValue(token, section, key);
        }

        /// <summary>
        /// Convierte un documento a borrador, eliminando el anexo principal
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="version">En caso de haber versiones, necesitamos la versión para saber que documento convertir a borrador</param>
        /// <returns>0, -1 en caso de error</returns>
        public XmlRpcResult<int> ConvertDocumentToDraft(string token, string version)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultIntErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage((int) ErrorCodes.InvalidLevelAccess, ApiCommonErrors.InvalidLevelAccess);
            }

            var code = ClientCache.Instance.GetSessionEntityCode(token);

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage((int)ErrorCodes.InvalidPermissions, string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                var document = !string.IsNullOrEmpty(version) ? DocumentService.GetDocument(code, version) : this.DocumentService.GetDocument(code);

                if (document == null)
                {
                    return ErrorMessage((int) ErrorCodes.DocumentNotFound, ApiCommonErrors.DocumentNotFound);
                }
                
                // Si el documento está recien creado (unos segundos como mucho), nos saltamos la validación de si es record
                // El motivo es q para crear una versión desde una capturadora (word), se crea la versión, se convierte a borrador y después se anexa fichero (documento word)
                // Si fuera un record, no dejaría crear la nueva versión, cuando esto si q se debe permitir
                var checkIfIsRecord = true;

                var timeSpan = DateTime.Now.ToUniversalTime().Subtract(document.DateCreated);

                if (timeSpan.TotalSeconds < 5 && timeSpan.TotalSeconds > 0)
                {
                    checkIfIsRecord = false;
                }

                if (checkIfIsRecord && document.IsRecord)
                {
                    return ErrorMessage((int) ErrorCodes.ReplaceFileForbiden, ApiCommonErrors.ReplaceFileForbiden);
                }

                if (document.MainFile != null)
                {                    
                    // Borrado físico
                    RepositoryService.DeleteFile(DocumentModule.DocumentRepository, document.MainFile.Id);

                    ContentService.DeleteFile(document.MainFile);

                    document.MainFile = null;

                    DocumentService.SaveDocument(document,false);
                }
            }
            finally
            {
                DbSession.CloseDbSession();
            }
            
            return new XmlRpcResult<int>{ exitvalue = 0, errormsg = string.Empty};
        }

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
        /// <param name="folderCode">Código de la carpeta a partir de la que se quiere obtener el árbol, si no se indica se tomarán las carpetas de nivel 0</param>
        /// <param name="level">Nivel de carpetas que se quiere obtener a partir del nodo indicado. Un valor negativo ignora este parámetro, aunque no es recomendable pues si hay muchas carpetas puede dar time out en la llamada debido al cálculo de permisos.</param>        
        /// <returns>El XML de respuesta</returns> 
        public XmlRpcResult<string> GetFolders(string token, string folderCode, int level)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Folder_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar carpetas"));
                }

                var rootFolders = new List<Folder>();

                if (string.IsNullOrEmpty(folderCode))
                {
                    rootFolders = DocumentService.FindAllFolders().Where(x => x.Parent == null).ToList();
                }
                else
                {
                    var folder = DocumentService.GetFolder(folderCode);

                    if (folder == null)
                    {
                        var caseFolder = DocumentService.GetCaseFolder(folderCode);

                        if (caseFolder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.FolderNotFound).ToString(), string.Format(ApiCommonErrors.FolderNotFound, folderCode));
                        }

                        rootFolders.Add(caseFolder);
                    }
                    else
                    {
                        rootFolders.Add(folder);
                    }
                }

                var userName = ClientCache.Instance.GetSessionUser(token);
              
                if (string.IsNullOrEmpty(userName))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
                }

                var user = UserService.GetUser(userName);

                if (user == null)
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
                }

                const int currentLevel = 0;

                var userPrincipal = new UserPrincipal(user);

                var folders = new List<StaticContent>();

                foreach (var rootFolder in rootFolders)
                {
                    if (!rootFolder.IsClosed && AuthorizationService.CheckStaticAccess("View", userPrincipal, rootFolder))
                    {
                        folders.Add(rootFolder);

                        folders.Concat(GetFolderChildren(folders, rootFolder, userPrincipal, level, currentLevel));
                    }
                }

                var list = SerializableFolderList.BuildFromFolderList(folders.Cast<Folder>());

                var result = new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };

                return result;
            }
            catch(Exception ex)
            {
                return new XmlRpcResult<string> { errormsg = ex.Message, exitvalue = CommonApi.DefaultErrorCode };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Obtiene las carpetas/expedientes con permisos para el usuario indicado hasta un nivel determinado
        /// </summary>
        /// <param name="folders"></param>
        /// <param name="rootFolder">Conjunto de carpetas de las que se quieren obtener sus hijos hasta un nivel n</param>
        /// <param name="user"></param>        
        /// <param name="level">Nivel de profundidad de las carpetas. Menor que cero recorre todo el árbol</param>
        /// <param name="currentLevel"></param>
        /// <returns></returns>
        private IList<StaticContent> GetFolderChildren(IList<StaticContent> folders, StaticContent rootFolder, IPrincipal user, int level, int currentLevel)
        {
            if (level >= 0 && level <= currentLevel)
            {
                return folders;
            }

            currentLevel++;

            var visibleFolders =
                    rootFolder.GetContents<Folder>().Where(
                        folder => folder != null && !folder.IsClosed && AuthorizationService.CheckStaticAccess("View", user, folder));

            foreach (var folder in visibleFolders)
            {
                folders.Add(folder);

                GetFolderChildren(folders, folder, user, level, currentLevel);
            }

            return folders;
        }


        private static XmlRpcResult<T> ErrorMessage<T>(T exitValue, string message)
        {
            return CommonApi.XmlRpcResult(exitValue, message);
        }


        /// <summary>
        /// Lanza la importación o validación del contenido de un xml a abox
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="importId">Valor con el que rescatar los fichero a importar del repositorio temporal</param>        
        /// <param name="isTest">Indica si es una prueba de importación (no persistirá nada) o una importación real</param>
        /// <param name="overwrite">Indica si hay que sobreescribir la información en caso de existir la entidad en abox</param>
        /// <returns></returns>
        public XmlRpcResult<string> ImportXml(string token, string importId, bool overwrite, bool isTest)
        {
             try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

             try
             {
                 DbSession.OpenDbSession();

                 if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_New" }))
                 {
                     return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "dar de alta documentos"));
                 }

                 if (overwrite && !AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                 {
                     return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "editar documentos"));
                 }

                 // Obtenemos el XML con los datos de la importación
                 var tempRepository = RepositoryService.GetRepository(FileRepository.TempRepository);

                 var tempPath = Path.Combine(tempRepository.RootPath, string.Format("Import_{0}", importId));

                 var xmlPath = string.Empty;

                 // Obtenemos el xml del directorio de importación
                 if (Directory.Exists(tempPath))
                 {
                     var files = Directory.GetFiles(tempPath);

                     foreach (var file in files)
                     {
                         if (Path.GetExtension(file) == ".xml")
                         {
                             xmlPath = file;
                             break;
                         }
                     }
                 }

                 if (!System.IO.File.Exists(xmlPath))
                 {
                     return new XmlRpcResult<string> { exitvalue = "-1", errormsg = "No se ha encontrado el xml de importación." };
                 }

                 // Guardamos en un txt el username
                 var streamWriter = System.IO.File.CreateText(Path.Combine(tempPath, importId + ".txt"));
                 streamWriter.WriteLine(ClientCache.Instance.GetSessionUser(token));
                 streamWriter.Close();                 

                 var reader = new StreamReader(xmlPath);

                 // Invocamos al importador de documentos
                 var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();

                 var importSerializer = importProvider.GetImporter(typeof(Document));

                 // Importación
                 var importResult = isTest
                                        ? importSerializer.ValidateDeserialization(reader.BaseStream, overwrite, importId, 0, 0)
                                        : importSerializer.Deserialize(reader.BaseStream, overwrite, importId, 0, 0);

                 var warningMessages = importResult.WarningMessages.Aggregate(string.Empty,
                                                                              (current, warningMessage) =>
                                                                              current + warningMessage + "\n");

                 var result = importResult.WarningMessages.Count() > 1
                                  ? new XmlRpcResult<string> { exitvalue = "-1", errormsg = warningMessages }
                                  : new XmlRpcResult<string> { exitvalue = "0", errormsg = warningMessages };

                 reader.Close();

                 return result;

             }
             catch (Exception ex)
             {
                 return new XmlRpcResult<string> { errormsg = ex.Message, exitvalue = CommonApi.DefaultErrorCode };
             }
             finally
             {
                 DbSession.CloseDbSession();
             }
        }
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
        public XmlRpcResult<string> UpdateDocumentMetadataValues(string token, string metadataValues)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);

                // Se busca el contenido
                var contentCode = ClientCache.Instance.GetSessionEntityCode(token);
                Document document = DocumentService.GetDocument(contentCode);
                if (document == null)
                {
                    return CommonApi.XmlRpcResult((1000).ToString(), "El contenido no existe");
                }

                StaticContent content = document;

                if (content == null)
                {
                    return CommonApi.XmlRpcResult((1000).ToString(), "El contenido no existe");
                }
                return UpdateMetadataValues(metadataValues, content, token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), "El usuario no es válido");
            }
            
        }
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
        public XmlRpcResult<string> UpdateMetadataValues(string token, string metadataValues)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);

                // Se busca el contenido
                var contentCode = ClientCache.Instance.GetSessionEntityCode(token);
                StaticContent content = this.ContentService.GetContentByCode(contentCode);

                if (content == null)
                {
                    return CommonApi.XmlRpcResult((1000).ToString(), "El contenido no existe");
                }

                return UpdateMetadataValues(metadataValues, content, token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), "El usuario no es válido");
            }
        }

        private FieldValue GetStandarFieldValue(StaticContent sc, string fieldCode)
        {
            var result = sc.GetFieldValue(fieldCode);
            if (result != null) return result;

            var field = CustomFieldService.GetField(fieldCode);
            var obj = sc.GetType().GetProperties().SingleOrDefault(x => x.Name.ToLower() == "entitytype");
            if (obj == null || field == null) return null;

            var entityType = obj.GetValue(sc, null) as EntityTypeBase;
            if (entityType == null) return null;

            var schemas = CustomFieldService.FindAllSchemas(entityType);
            if (schemas.Any(x => x.Code == field.Schema.Code))
            {
                var fieldValue = new FieldValue {Field = field, Value = null};
                sc.FieldValues.Add(fieldValue);
                return fieldValue;
            }
            return null;
        }

        private Document GetDocument(string codeOrId, string version = null)
        {
            Document doc = null;
            Guid id;
            if (Guid.TryParse(codeOrId, out id))
            {
                doc = DocumentService.GetDocument(id);
                if (doc != null)
                {
                    codeOrId = doc.Code;
                }
            }

            if (!string.IsNullOrEmpty(version))
            {
                return DocumentService.GetDocument(codeOrId, version);
            }
            return id == Guid.Empty ? DocumentService.GetDocument(codeOrId) : doc;
        }

        private DocumentCompressed GetDocumentInactive(string codeOrId)
        {
            DocumentCompressed doc = null;
            Guid id;
            if (Guid.TryParse(codeOrId, out id))
            {
                doc = CompressService.GetDocumentCompressed(id);
                if (doc != null)
                {
                    codeOrId = doc.Code;
                }
            }

            return id == Guid.Empty ? CompressService.GetDocumentCompressed(codeOrId) : doc;
        }

        private CaseFolder GetCaseFolder(string codeOrId)
        {
            CaseFolder caseFolder = null;
            Guid id;
            if (Guid.TryParse(codeOrId, out id))
            {
                caseFolder = DocumentService.GetCaseFolder(id);
                if (caseFolder != null)
                {
                    codeOrId = caseFolder.Code;
                }
            }

            return id == Guid.Empty ? DocumentService.GetCaseFolder(codeOrId) : caseFolder;
        }

        private XmlRpcResult<string> GetAnnexesInactivo(DocumentCompressed doc, string file)
        {
            var xmlresult = new XmlRpcResult<string>();

            var rep = new FileRepository("", CompressService.GetRootPath());

            switch (file.ToLower())
            {
                case "mainannex":
                default:
                    if (!string.IsNullOrEmpty(doc.DocumentFilePath))
                    {
                        var namefile = Path.GetFileName(doc.DocumentFilePath);
                        var mimeType = Path.GetExtension(doc.DocumentFilePath);

                        using (var stream = rep.GetContent(doc.DocumentFilePath))
                        {
                            if (stream != null)
                            {
                                var base64 = GetBytes(stream);
                                var string64 = Convert.ToBase64String(base64);

                                xmlresult.exitvalue = FormatAnnexStreamInactivo(namefile, base64.Length.ToString(), mimeType, string64);
                            }
                            else
                            {
                                return ErrorMessage("0", "Fichero no encontrado en el repositorio");
                            }
                        }
                    }
                    else
                    {
                        return ErrorMessage("0", "Este documento no tiene anexo principal");
                    }
                    break;
                case "annexes":
                    if (!string.IsNullOrEmpty(doc.AnnexesFilePath))
                    {
                        using (var zipArchive = new ZipArchive
                        { DefaultCompressionLevel = Syncfusion.Compression.CompressionLevel.Best })
                        {

                            var annexesName = new StringBuilder();
                            var annexesPaths = doc.AnnexesFilePath.Split('|');
                            foreach (var annex in annexesPaths)
                            {
                                var name = Path.GetFileName(annex);
                                var filename = $"{name}{Path.GetExtension(annex)}";

                                using (var stream = rep.GetContent(annex))
                                {
                                    zipArchive.AddItem(filename, stream, false, FileAttributes.Normal);
                                    annexesName.Append(filename + ",");
                                }
                            }

                            using (var stream = new MemoryStream())
                            {
                                zipArchive.Save(stream, false);
                                var bytes = stream.ToArray();
                                var size = bytes.Length;

                                xmlresult.exitvalue = FormatZipStream(Convert.ToBase64String(bytes), annexesPaths.Length, size, "", annexesName.ToString().Trim(','));
                            }
                        }
                    }
                    else
                    {
                        return ErrorMessage("0", "Este documento no tiene anexos secundarios");
                    }
                    break;
                case "all":
                    if (!string.IsNullOrEmpty(doc.DocumentFilePath) || !string.IsNullOrEmpty(doc.AnnexesFilePath))
                    {
                        using (var zipArchive = new ZipArchive
                        { DefaultCompressionLevel = Syncfusion.Compression.CompressionLevel.Best })
                        {
                            var count = 0;
                            var mainAnnexName = "";
                            if (!string.IsNullOrEmpty(doc.DocumentFilePath))
                            {
                                var name = Path.GetFileName(doc.DocumentFilePath);

                                using (var stream = rep.GetContent(doc.DocumentFilePath))
                                {
                                    mainAnnexName = $"{name}";
                                    zipArchive.AddItem(mainAnnexName, stream, false,
                                        FileAttributes.Normal);
                                    count++;
                                }
                            }

                            var annexesName = new StringBuilder();
                            var annexesPaths = doc.AnnexesFilePath.Split('|');
                            if (!string.IsNullOrEmpty(doc.AnnexesFilePath))
                            {
                                foreach (var annex in annexesPaths)
                                {
                                    var name = Path.GetFileName(annex);
                                    var filename = $"{name}{Path.GetExtension(annex)}";

                                    using (var stream = rep.GetContent(annex))
                                    {
                                        zipArchive.AddItem(filename, stream, false, FileAttributes.Normal);
                                        annexesName.Append(filename + ",");
                                    }
                                }

                                count = count + annexesPaths.Length;
                            }

                            using (var stream = new MemoryStream())
                            {
                                zipArchive.Save(stream, false);
                                var bytes = stream.ToArray();
                                var size = bytes.Length;

                                xmlresult.exitvalue = FormatZipStream(Convert.ToBase64String(bytes), count, size, mainAnnexName, annexesName.ToString().Trim(','));
                            }
                        }
                    }
                    else
                    {
                        return ErrorMessage("0", "Este documento no tiene anexos");
                    }
                    break;
            }

            return xmlresult;
        }

        public XmlRpcResult<string> CreateDocument(string token, string title, string code, string dateCreted, string documentTypeCode, string folderCode,
            string description, string keywords, string filename, string fileDescription, byte[] fileBytearray, string metadataValues)
        {
            return _SaveOrUpdateDocument(token, title, code, dateCreted, documentTypeCode, folderCode, description, keywords, string.Empty, false,
                filename, fileDescription, fileBytearray, metadataValues, true);
        }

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
        public XmlRpcResult<string> CreateCompressDocument(string token, string title, string code, string author, string description, 
           string dataSourceCompress, string creationDate, string documentTypeCode, string folderCode, byte[] fileBytearray, string fileName, string metadataValues)
       {
            var result = new XmlRpcResult<string>();
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                result.errormsg = string.IsNullOrEmpty(code) ? "El parametro code esta vacio." : null;
                result.errormsg = string.IsNullOrEmpty(title) ? "El parametro title esta vacio." : null;
                result.errormsg = string.IsNullOrEmpty(author) ? "El parametro author esta vacio." : null;
                result.errormsg = string.IsNullOrEmpty(dataSourceCompress) ? "El parametro dataSourceCompress esta vacio." : null;
                result.errormsg = string.IsNullOrEmpty(documentTypeCode) ? "El parametro documentTypeCode esta vacio." : null;
                result.errormsg = string.IsNullOrEmpty(folderCode) ? "El parametro folderCode esta vacio." : null;
                result.errormsg = string.IsNullOrEmpty(fileName) ? "El parametro filename esta vacio." : null;

                if (string.IsNullOrEmpty(result.errormsg))
                {
                    var documentCompressed = CompressService.CompressDocument(code, title, author, description, dataSourceCompress, creationDate, documentTypeCode,
                        folderCode, fileBytearray, fileName, metadataValues);

                    result = documentCompressed;
                }

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        private void UploadFile(string token, string filename, string fileDescription, byte[] fileBytearray, Document document)
        {
            // Limpiamos caracteres inválidos
            filename = filename.SanitizeFileName();
            var stream = new MemoryStream(fileBytearray);

            // Validación del fichero


            // NewFile
            var extension = Path.GetExtension(filename);
            filename = filename.Length > 100 ? filename.Substring(0, 100) + extension : filename;
            var file = NewFile(filename, stream, fileDescription, document);

            var setAsSecundaryAnnex = false;

            if (document.MainFile != null)
            {
                var _guid = Guid.NewGuid();
                file.Path = string.Format("{0}_{1}_{2}", _guid, document.Id, filename);
                file.AuthorName = UserService.GetUser(ClientCache.Instance.GetSessionUser(token)).Name;
                //Siempre mueve a secundario cuando el principal esta lleno
                setAsSecundaryAnnex = true;

            }
            
            // Guardamos fichero físico
            var savedPhisicalFileResult = SavePhysicalFile(stream, file);

            if (file != null)
                file.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(file);

            // Guardadmos fichero lógico
            ContentService.SaveFile(file, false);

            // Si es el 1er anexo será el principal
            if (document.MainFile == null)
            {
                SetMainAnnex(token, document, file);
            }

            // Asigna como anexo secundario para records
            if (setAsSecundaryAnnex)
            {
                document.AddChildren(file);
                DocumentService.CountPagesAnnexesSecondary(document, file, true);
                DocumentService.SaveDocument(document, true);
            }

            // Guardamos fichero lógico de nuevo (sino no se heredan los permisos del padre)
            ContentService.SaveFile(file, true);
        }

        private void UpdateMetadataValues(string token, Document document, string metadataValues)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);

                // Se busca el contenido
                StaticContent content = document;

                UpdateMetadataValues(metadataValues, content, token);
            }
            catch (InvalidCredentialException)
            {
                return;
            }
            catch (XmlException)
            {
                return;
            }
        }

        private XmlRpcResult<string> UpdateMetadataValues(string metadataValues, StaticContent content, string token)
        {
            try
            {
                // Se lee el xml con los metadatos a modificar y sus valores
                var xmlDocument = new XmlDocument();
                xmlDocument.XmlResolver = null;
                xmlDocument.LoadXml(metadataValues);

                if (xmlDocument["metadataValues"].HasChildNodes)
                {
                    XmlNodeList xmlMetadataValues = xmlDocument["metadataValues"].ChildNodes;

                    var errors = new StringBuilder();

                    // Se verifica que todos los metadatos existan en el contenido
                    // Se procede a modificar el valor de cada metadato con su respectivo valor en el xml
                    foreach (XmlElement xmlMetadataValue in xmlMetadataValues)
                    {
                        UpdateMetadata(xmlMetadataValue.Attributes["code"].InnerText, xmlMetadataValue.InnerText, content, errors, token);
                    }

                    ContentService.SaveContent(content, true);

                    if (errors.Length >= 1)
                    {
                        return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidFieldValue).ToString(), string.Format("No se pudo Actualizar: {0}\n", errors.ToString()));
                    }
                }
                else
                {
                    return CommonApi.XmlRpcResult((1001).ToString(), "Debe enviar valores");
                }

                return new XmlRpcResult<string> { exitvalue = "0" };
            }
            catch (XmlException e)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.NotSupportedFileFormat).ToString(), e.Message);
            }
        }
        
        private void UpdateMetadata(string fieldCode, string value, StaticContent content, StringBuilder errors, string token)
        {
            FieldValue fieldValue = GetStandarFieldValue(content, fieldCode);

            if (fieldValue != null)
            {
                var field = fieldValue.Field;

                if (field.Type == FieldType.Image || field.Type == FieldType.File || field.Type == FieldType.Video)
                {
                    try
                    {
                        if (value.Contains(';'))
                        {
                            var fileName = value.Split(';')[0];
                            var base64 = value.Split(';')[1];

                            // Limpiamos caracteres inválidos
                            fileName = fileName.SanitizeFileName();

                            var messageError = field.ValidateValue(fileName, content);
                            if (!string.IsNullOrEmpty(messageError))
                            {
                                errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, messageError));
                            }
                            else
                            {
                                var bytesFromBase64 = System.Convert.FromBase64String(base64);
                                if (bytesFromBase64 != null && bytesFromBase64.Any())
                                {
                                    //Validación del fichero
                                    var fileValidateResult = FileMetadataValidate(new MemoryStream(bytesFromBase64), fileName, field);
                                    if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                                    {
                                        errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, fileValidateResult.errormsg));
                                    }
                                    else
                                    {
                                        UploadFileMetadata(token, fileName, bytesFromBase64, content, fieldValue);
                                    }
                                }
                                else
                                {
                                    errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, "La cadena no corresponde a un fichero en Base 64."));
                                }
                            }
                        }
                        else
                        {
                            errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, "Debe escribir el nombre del fichero con la extensión y el string Base 64 separados por ';'. Ejemplo: fichero.jpg;Base64"));
                        }

                    }
                    catch (Exception e)
                    {
                        errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, e.Message));
                    }
                }
                else
                {
                    var messageError = field.ValidateValue(value, content);
                    if (!string.IsNullOrEmpty(messageError))
                    {
                        errors.AppendLine(string.Format("Ha ocurrido un error en el metadato \"{0}\": {1}", fieldCode, messageError));
                    }
                    else
                    {
                        content.SetFieldValue(field, value);
                    }
                }
            }
            else
            {
                errors.AppendLine(string.Format("El metadato \"{0}\" no se encontró en el documento", fieldCode));
            }
        }

        private void UploadFileMetadata(string token, string filename, byte[] fileBytearray, StaticContent content, FieldValue fv)
        {
            var stream = new MemoryStream(fileBytearray);

            // Esto se hace así para que se modifique la fecha de modificación del content cuando sólo se actualizan los metadatos.
            content.DateModified = DateTime.Now.ToUniversalTime();

            if (content.DateCreated == DateTime.MinValue)
            {
                content.DateCreated = DateTime.Now.ToUniversalTime();
            }

            var fieldName = "field" + fv.Field.Id + "_" + fv.Field.Schema.Id;

            var guid = Guid.NewGuid();

            var mimeType = MimeHelper.MimeType(filename);

            if (mimeType.IsNullOrEmpty())
            {
                mimeType = MimeHelper.getMimeFromFile(stream);
            }

            var file = new File
            {
                Name = filename,
                Code = "field_" + fieldName + "_" + DateTime.Now.Ticks,
                Path = guid + "_" + filename,
                Size = stream.Length,
                MimeType = mimeType,
                AuthorName = UserService.GetUser(ClientCache.Instance.GetSessionUser(token)).Name,
                Parent = content
            };

            // Guardamos fichero físico
            var savedPhisicalFileResult = SavePhysicalFileMetadata(stream, file);

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            // Guardamos fichero lógico
            contentService.SaveFile(file, true);

            fv.Value = file.Id.ToString();
            fv.AuditWithReference(content, "Actualización de metadatos.");
            //Guadamos el nuevo valor del metadato
            CustomFieldService.SaveFieldValue(fv);
        }

        private XmlRpcResult<int> SavePhysicalFileMetadata(Stream stream, File file)
        {
            var repository = RepositoryService.GetRepository(FileRepository.CustomFileRepository);

            try
            {
                repository.SaveContent(stream, file);
            }
            catch (Exception ex)
            {
                return ErrorMessage((int)ErrorCodes.SaveFileError, string.Format(ApiCommonErrors.SaveFileError, ex.Message));
            }

            return ErrorMessage(0, string.Empty);
        }

        private XmlRpcResult<int> FileMetadataValidate(Stream stream, string nombre, Field field)
        {
            // Validamos el tamaño del archivo
            if (stream.Length > GlobalSettings.Current.MaxFileSize)
            {
                return ErrorMessage((int)ErrorCodes.FileSizeExceeded, string.Format(ApiCommonErrors.FileSizeExceeded, GlobalSettings.Current.MaxFileSize.ParseFileSize()));
            }

            // Validamos nombre del fichero, por si queda algún carácter invalido no controlado con SanetizeFileName
            if (!nombre.IsValidFileName())
            {
                return ErrorMessage((int)ErrorCodes.InvalidFileName, ApiCommonErrors.InvalidFileName);
            }


            // Validamos extensión del archivo
            if (field.Type == FieldType.Image)
            {
                if (!ValidationHelpers.IsSupportedExtension(nombre, GlobalSettings.Current.SupportedImageExtensions))
                {
                    return ErrorMessage((int)ErrorCodes.NotSupportedFileFormat, ApiCommonErrors.NotSupportedFileFormat);
                }
            }
            else
            {
                if (!ValidationHelpers.IsSupportedExtension(nombre, GlobalSettings.Current.SupportedExtensions))
                {
                    return ErrorMessage((int)ErrorCodes.NotSupportedFileFormat, ApiCommonErrors.NotSupportedFileFormat);
                }
            }

            return ErrorMessage(0, string.Empty);
        }

        public XmlRpcResult<string> SearchDocuments(string token, string parameters)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (string.IsNullOrEmpty(parameters))
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, "No hay documentos");
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar documentos"));
                }

                SearchParametersSerializer objParameters = null;
                try
                {
                    objParameters = Deserialize<SearchParametersSerializer>(parameters);
                }
                catch (FormatException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode,
                        $"Error en el formato de los datos: {ex.Message}");
                }
                catch (XmlException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode,
                        $"Error procesando el fichero xml: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    var exceptionMessage = ex.Message;

                    if (ex.InnerException.Message.StartsWith("Carácter no válido"))
                    {
                        exceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                    }
                    return ErrorMessage(CommonApi.DefaultErrorCode,
                        $"Error procesando el fichero xml: {exceptionMessage}");
                }

                if (objParameters == null)
                    return SearchContentEmptyResult();

                #region ACTIVE DOCUMENT
                var documentsQuery = DocumentService.FindAllDocumentsQueryOver();

                if (!string.IsNullOrEmpty(objParameters.Id) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (Guid.TryParse(objParameters.Id, out var guid))
                        return SearchDocumentResult(documentsQuery.Where(x => x.Id == guid).ReadOnly(), objParameters.Parameters);
                    return ErrorMessage(CommonApi.DefaultErrorCode, "id: Formato invalido");
                }

                if (!string.IsNullOrEmpty(objParameters.Code) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (!string.IsNullOrEmpty(objParameters.Version))
                        return SearchDocumentResult(documentsQuery.Where(x => x.Code == objParameters.Code && x.VersionLabel == objParameters.Version).ReadOnly(), objParameters.Parameters);
                    return SearchDocumentResult(documentsQuery.Where(x => x.Code == objParameters.Code && x.IsActiveVersion).ReadOnly(), objParameters.Parameters);
                }

                if (!string.IsNullOrEmpty(objParameters.Version) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    documentsQuery = documentsQuery.Where(x => x.VersionLabel == objParameters.Version);
                }

                if (!string.IsNullOrEmpty(objParameters.Author) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    documentsQuery = documentsQuery.Where(x => x.Author == objParameters.Author);
                }

                if (!string.IsNullOrEmpty(objParameters.EntityType) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    EntityTypeBase entityType = null;
                    documentsQuery = documentsQuery.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(() => entityType.Code == objParameters.EntityType);
                }

                if (!string.IsNullOrEmpty(objParameters.Folder) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    Folder folder = new Folder();
                    folder = null;
                    documentsQuery = documentsQuery.Inner.JoinAlias(x => x.Parent, () => folder).Where(() => folder.Code == objParameters.Folder);
                }

                if (!string.IsNullOrEmpty(objParameters.FromCreatedDate) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (DateTime.TryParse(objParameters.FromCreatedDate, out var createdDateFrom))
                        documentsQuery = documentsQuery.Where(x => x.DateCreated >= createdDateFrom);
                    else
                        return ErrorMessage(CommonApi.DefaultErrorCode, "FromCreatedDate: Formato inválido");
                }

                if (!string.IsNullOrEmpty(objParameters.ToCreatedDate) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (DateTime.TryParse(objParameters.ToCreatedDate, out var createdDateTo))
                        documentsQuery = documentsQuery.Where(x => x.DateCreated <= createdDateTo);
                    else
                        return ErrorMessage(CommonApi.DefaultErrorCode, "ToCreatedDate: Formato inválido");
                }

                if (!string.IsNullOrEmpty(objParameters.Keywords) && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    Keyword keyword = new Keyword();
                    keyword = null;
                    var keywords = objParameters.Keywords.Split(',');
                    documentsQuery = documentsQuery.Inner.JoinAlias(x => x.Keywords, () => keyword).WhereRestrictionOn(() => keyword.Code).IsIn(keywords);
                }

                if (objParameters.MetadataValues != null && objParameters.MetadataValues.Any() && objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    foreach (var metadataValue in objParameters.MetadataValues)
                    {
                        if (CustomFieldService.GetField(metadataValue.Code) != null)
                        {
                            var field = CustomFieldService.GetField(metadataValue.Code);

                            var topicSubQuery = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Id && x.RawValue == metadataValue.Value).Select(
                                    Projections.SqlProjection("contentId", new[] { "contentId" },
                                        new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                                );
                            documentsQuery = documentsQuery.WithSubquery.WhereProperty(x => x.Id).In(topicSubQuery);

                        }
                    }
                }

                #endregion

                if (objParameters.Parameters == null) objParameters.Parameters = new Parameters() { MetadataCodesToShow = "", PageNumber = "1", PageSize = "50", State = null };

                if (objParameters.Parameters.State?.ToLower() == "activo")
                {
                    return SearchDocumentResult(documentsQuery.Where(x => x.IsActiveVersion).ReadOnly(), objParameters.Parameters);
                }

                //Aquí se comprueba si el tamaño de la paginación se cubre con los documentos activos y no se hace la busqueda de los documentos inactivos.
                if (objParameters.Parameters?.State?.ToLower() != "inactivo")
                {
                    if (!int.TryParse(objParameters.Parameters.PageNumber, out var pageNumber)) pageNumber = 1;
                    if (!int.TryParse(objParameters.Parameters.PageSize, out var pageSize)) pageSize = 50;

                    var resultCount = documentsQuery.Where(x => x.IsActiveVersion).ReadOnly().Skip((pageNumber - 1) * pageSize).Take(pageSize).RowCount();

                    if (resultCount == pageSize)
                    {
                        return SearchDocumentResult(documentsQuery.ReadOnly(), objParameters.Parameters);
                    }
                }

                #region INACTIVE DOCUMENT
                var inactiveDocuments = CompressService.FindAllDocumentsCompressed();

                if (!string.IsNullOrEmpty(objParameters.Id) && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    if (Guid.TryParse(objParameters.Id, out var guid))
                        return SearchDocumentResult(null, inactiveDocuments.Where(x => x.AboxId == guid), objParameters.Parameters);
                    return ErrorMessage(CommonApi.DefaultErrorCode, "id: Formato invalido");
                }

                if (!string.IsNullOrEmpty(objParameters.Code) && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    return SearchDocumentResult(null, inactiveDocuments.Where(x => x.Code == objParameters.Code), objParameters.Parameters);
                }

                if (!string.IsNullOrEmpty(objParameters.Author) && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    inactiveDocuments = inactiveDocuments.Where(x => x.Author == objParameters.Author);
                }

                if (!string.IsNullOrEmpty(objParameters.EntityType) && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    inactiveDocuments = inactiveDocuments.Where(x => x.DocumentTypeCompressed.Code == objParameters.EntityType);
                }

                if (!string.IsNullOrEmpty(objParameters.Folder) && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    inactiveDocuments = inactiveDocuments.Where(x => x.FolderCompressed.Code == objParameters.Folder);
                }

                if (!string.IsNullOrEmpty(objParameters.FromCreatedDate) && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    if (DateTime.TryParse(objParameters.FromCreatedDate, out var createdDateFrom))
                        inactiveDocuments = inactiveDocuments.Where(x => x.DateCreated >= createdDateFrom);
                    else
                        return ErrorMessage(CommonApi.DefaultErrorCode, "FromCreatedDate: Formato inválido");
                }

                if (!string.IsNullOrEmpty(objParameters.ToCreatedDate) && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    if (DateTime.TryParse(objParameters.ToCreatedDate, out var createdDateTo))
                        inactiveDocuments = inactiveDocuments.Where(x => x.DateCreated <= createdDateTo);
                    else
                        return ErrorMessage(CommonApi.DefaultErrorCode, "ToCreatedDate: Formato inválido");
                }

                if (objParameters.MetadataValues != null && objParameters.MetadataValues.Any() && objParameters.Parameters?.State?.ToLower() != "activo")
                {
                    foreach (var metadataValue in objParameters.MetadataValues)
                    {
                        inactiveDocuments = inactiveDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(f => f.FieldCompressed.Code == metadataValue.Code && f.RawValue == metadataValue.Value));
                    }
                }

                if (objParameters.Parameters?.State?.ToLower() == "inactivo")
                {
                    return SearchDocumentResult(null, inactiveDocuments, objParameters.Parameters);
                }

                #endregion

                return SearchDocumentResult(documentsQuery.ReadOnly(), inactiveDocuments, objParameters.Parameters);
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        private T Deserialize<T>(string input) where T : class
        {
            var serializer = new XmlSerializer(typeof(T));

            using (var sr = new StringReader(input))
            {
                return (T)serializer.Deserialize(sr);
            }
        }

        private XmlRpcResult<string> SearchDocumentResult(IQueryOver<Document> documents, Parameters parameters)
        {
            if(parameters == null) parameters = new Parameters() { MetadataCodesToShow = "", PageNumber = "1", PageSize = "50"};

            if(!int.TryParse(parameters.PageNumber, out var pageNumber)) pageNumber = 1;
            if (!int.TryParse(parameters.PageSize, out var pageSize)) pageSize = 50;

            var documentsSerialized = SerializableDocumentList.BuildFromDocumentList(
                documents.Skip((pageNumber-1)*pageSize).Take(pageSize).List(), parameters.MetadataCodesToShow);

            if (documentsSerialized == null)
            {
                return SearchContentEmptyResult();
            }

            return new XmlRpcResult<string> { exitvalue = CommonApi.Serialize(documentsSerialized), errormsg = "No errors, total found: " + documents.RowCount() };
        }

        private XmlRpcResult<string> SearchDocumentResult(IQueryOver<Document> activeDocuments, IQueryable<DocumentCompressed> inactiveDocuments, Parameters parameters)
        {
            if (parameters == null) parameters = new Parameters() { MetadataCodesToShow = "", PageNumber = "1", PageSize = "50" };

            if (!int.TryParse(parameters.PageNumber, out var pageNumber)) pageNumber = 1;
            if (!int.TryParse(parameters.PageSize, out var pageSize)) pageSize = 50;

            SerializableDocumentList documentsSerialized = null;
            var totalDocs = 0;

            if (activeDocuments != null)
            {
                var actives = activeDocuments.Skip((pageNumber - 1) * pageSize).Take(pageSize).List();
                
                var skipInactivo = 0;
                int takeInactivo;

                if (actives.Count > 0)
                {
                    takeInactivo = pageSize - actives.Count;
                }
                else
                {
                    skipInactivo = ((pageNumber - 1) * pageSize) - activeDocuments.RowCount();
                    takeInactivo = pageSize;
                }

                var inactives = inactiveDocuments.Skip(skipInactivo).Take(takeInactivo);

                totalDocs += activeDocuments.RowCount() + inactiveDocuments.Count();

                documentsSerialized = SerializableDocumentList.BuildFromDocumentList(actives, inactives, parameters.MetadataCodesToShow);
            }
            else
            {
                totalDocs += inactiveDocuments.Count();
                var inactives = inactiveDocuments.Skip((pageNumber - 1) * pageSize).Take(pageSize);

                documentsSerialized = SerializableDocumentList.BuildFromDocumentList(null, inactives, parameters.MetadataCodesToShow);
            }

            if (documentsSerialized == null)
            {
                return SearchContentEmptyResult();
            }

            return new XmlRpcResult<string> { exitvalue = CommonApi.Serialize(documentsSerialized), errormsg = "No errors, total found: " + totalDocs};
        }

        public XmlRpcResult<string> SearchCaseFolders(string token, string parameters)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (string.IsNullOrEmpty(parameters))
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, "No hay expedientes");
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "CaseFolder_View" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar expedientes"));
                }

                SearchParametersSerializer objParameters = null;
                try
                {
                    objParameters = Deserialize<SearchParametersSerializer>(parameters);
                }
                catch (FormatException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode,
                        $"Error en el formato de los datos: {ex.Message}");
                }
                catch (XmlException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode,
                        $"Error procesando el fichero xml: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    var exceptionMessage = ex.Message;

                    if (ex.InnerException.Message.StartsWith("Carácter no válido"))
                    {
                        exceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                    }
                    return ErrorMessage(CommonApi.DefaultErrorCode,
                        $"Error procesando el fichero xml: {exceptionMessage}");
                }

                if (objParameters == null)
                    return SearchContentEmptyResult();

                var userName = ClientCache.Instance.GetSessionUser(token);

                if (!string.IsNullOrEmpty(userName))
                {
                    var user = UserService.GetUser(userName);
                    if (user != null)
                    {
                        var caseFoldersQuery = DocumentService.FindAllCaseFoldersQueryOver();

                        // Unique result search by ID
                        if (!string.IsNullOrEmpty(objParameters.Id))
                        {
                            if (Guid.TryParse(objParameters.Id, out var guid))
                                return SearchCaseFolderResult(caseFoldersQuery.Where(x => x.Id == guid).ReadOnly(), objParameters.Parameters);
                            return ErrorMessage(CommonApi.DefaultErrorCode, "id: Formato invalido");
                        }

                        // Unique result search by CODE
                        if (!string.IsNullOrEmpty(objParameters.Code))
                        {
                            return SearchCaseFolderResult(caseFoldersQuery.Where(x => x.Code == objParameters.Code).ReadOnly(), objParameters.Parameters);
                        }

                        if (!string.IsNullOrEmpty(objParameters.Author))
                        {
                            caseFoldersQuery = caseFoldersQuery.Where(x => x.Author == objParameters.Author);
                        }

                        if (!string.IsNullOrEmpty(objParameters.EntityType))
                        {
                            var caseFolderType = DocumentService.GetCaseFolderType(objParameters.EntityType);
                            if (caseFolderType != null)
                            {
                                caseFoldersQuery = caseFoldersQuery.Where( x => x.EntityType == caseFolderType);
                            }
                            else
                            {
                                return ErrorMessage(CommonApi.DefaultErrorCode, "Type: Tipo de expediente no encontrado");
                            }
                        }
                        
                        if (!string.IsNullOrEmpty(objParameters.Folder))
                        {
                            Folder folder = new Folder();
                            folder = null;
                            caseFoldersQuery = caseFoldersQuery.Inner.JoinAlias(x => x.Parent, () => folder).Where(() => folder.Code == objParameters.Folder);
                        }

                        if (!string.IsNullOrEmpty(objParameters.FromCreatedDate))
                        {
                            if (DateTime.TryParse(objParameters.FromCreatedDate, out var createdDateFrom))
                                caseFoldersQuery = caseFoldersQuery.Where(x => x.DateCreated >= createdDateFrom);
                            else
                                return ErrorMessage(CommonApi.DefaultErrorCode, "FromCreatedDate: Formato inválido");
                        }

                        if (!string.IsNullOrEmpty(objParameters.ToCreatedDate))
                        {
                            if (DateTime.TryParse(objParameters.ToCreatedDate, out var createdDateTo))
                                caseFoldersQuery = caseFoldersQuery.Where(x => x.DateCreated <= createdDateTo);
                            else
                                return ErrorMessage(CommonApi.DefaultErrorCode, "ToCreatedDate: Formato inválido");
                        }

                        if (!string.IsNullOrEmpty(objParameters.Keywords))
                        {
                            Keyword keyword = new Keyword();
                            keyword = null;
                            var keywords = objParameters.Keywords.Split(',');
                            caseFoldersQuery = caseFoldersQuery.Inner.JoinAlias(x => x.Keywords, () => keyword).WhereRestrictionOn(() => keyword.Code).IsIn(keywords);
                        }

                        if (objParameters.MetadataValues != null && objParameters.MetadataValues.Any())
                        {
                            foreach (var metadataValue in objParameters.MetadataValues)
                            {
                                if (CustomFieldService.GetField(metadataValue.Code) != null)
                                {
                                    var field = CustomFieldService.GetField(metadataValue.Code);

                                    var topicSubQuery = QueryOver.Of<FieldValue>()
                                        .Where(x => x.Field.Id == field.Id && x.RawValue == metadataValue.Value).Select(
                                            Projections.SqlProjection("contentId", new[] { "contentId" },
                                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                                        );
                                    caseFoldersQuery = caseFoldersQuery.WithSubquery.WhereProperty(x => x.Id).In(topicSubQuery);

                                }
                            }
                        }
                        
                        return SearchCaseFolderResult(caseFoldersQuery.ReadOnly(), objParameters.Parameters);
                    }
                }

                return SearchContentEmptyResult();
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        private XmlRpcResult<string> SearchCaseFolderResult(IQueryOver<CaseFolder> caseFolders, Parameters parameters)
        {
            if (parameters == null) parameters = new Parameters() { MetadataCodesToShow = "", PageNumber = "1", PageSize = "50" };

            if (!int.TryParse(parameters.PageNumber, out var pageNumber)) pageNumber = 1;
            if (!int.TryParse(parameters.PageSize, out var pageSize)) pageSize = 50;

            var caseFoldersSerialized = SerializableCaseFolderList.BuildFromCaseFolderList(caseFolders.Skip((pageNumber - 1) * pageSize).Take(pageSize).List(), parameters.MetadataCodesToShow);

            if (caseFoldersSerialized == null)
            {
                return SearchContentEmptyResult();
            }

            return new XmlRpcResult<string> { exitvalue = CommonApi.Serialize(caseFoldersSerialized), errormsg = "No errors, total found: " + caseFolders.RowCount() };
        }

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
        public XmlRpcResult<string> CreateDocumentVersion(string token, string document, string filename, byte[] bytearry_archivo, string versionNumber, bool active, string description)
        {
            var result = new XmlRpcResult<string>();

            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                if (string.IsNullOrEmpty(document))
                {
                    result.errormsg = "El parametro document esta vacio";
                    return result;
                }

                if (string.IsNullOrEmpty(filename) && bytearry_archivo != null)
                {
                    result.errormsg = "El parametro filename esta vacio";
                    return result;
                }

                Document doc = null;

                Guid id;
                if (Guid.TryParse(document, out id))
                {
                    doc = DocumentService.GetDocument(id);
                } else
                {
                    doc = DocumentService.GetDocument(document);
                }
                
                if (doc != null)
                {
                    if (!(doc.EntityType as DocumentType).Versionable)
                    {
                        result.errormsg = "El tipo documental de este documento no es versionable";

                        return result;
                    }
                }
                else
                {
                    result.errormsg = "El documento no existe";
                    return result;
                }

                Document newVersion = null;

                var lastVersion = DocumentService.GetLatestDocumentVersion(doc.VersionSerieId);
                var nextNumberVersion = string.IsNullOrEmpty(versionNumber) ? DocumentService.GetNextVersionLabel(lastVersion.VersionSerieId, true) : versionNumber;

                ErrorResult errorResult = DocumentService.ValidateExistingVersion(doc.VersionSerieId, nextNumberVersion);

                if (!errorResult.IsSuccess)
                {
                    result.errormsg = errorResult.Message;
                }

                newVersion = DocumentService.GetNewVersion(lastVersion.VersionSerieId, true, description);
                
                if (!string.IsNullOrEmpty(versionNumber))
                {
                    newVersion.VersionLabel = versionNumber;
                }

                if (active)
                {
                    DocumentService.ActivateVersion(newVersion);
                }

                if (bytearry_archivo != null)
                {
                    // Limpiamos caracteres inválidos
                    filename = filename.SanitizeFileName();
                    var stream = new MemoryStream(bytearry_archivo);

                    // NewFile
                    var file = NewFile(filename, stream, "", newVersion);

                    // Guardamos fichero físico
                    var savedPhisicalFileResult = SavePhysicalFile(stream, file);

                    // Guardadmos fichero lógico
                    ContentService.SaveFile(file, false);

                    SetMainAnnex(token, newVersion, file);

                    // Guardamos fichero lógico de nuevo (sino no se heredan los permisos del padre)
                    ContentService.SaveFile(file, true);
                } else
                {
                    newVersion.MainFile = null;
                }

                var documentType = newVersion.EntityType as DocumentType;

                if (documentType != null)
                {
                    if (documentType.Record)
                    {
                        DocumentService.DocumentToRecord(newVersion);
                    }
                    else
                    {
                        DocumentService.RecordToDocument(newVersion);
                    }
                }

                AuthorizationService.DuplicateContentPermissions(lastVersion, newVersion);

                DocumentService.SaveDocument(newVersion, true);

                result.exitvalue = newVersion.VersionLabel;
                result.guidvalue = newVersion.Id;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        private XmlRpcResult<string> SearchContentEmptyResult()
        {
            return ErrorMessage(CommonApi.DefaultErrorCode, "Empty");
        }
        public XmlRpcResult<string> FindAllEntityTypesByUser(string token, string entity)
        {
            try
            {
                if (entity != Folder.EntityName)
                {
                    ClientCache.Instance.ValidateSession(token);
                }
               
            }
            catch (InvalidCredentialException)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidSession).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.InvalidSession);
            }

            if (entity == Document.EntityName && !AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "DocumentType_View" }))
            {
                return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(CultureInfo.InvariantCulture), string.Format(ApiCommonErrors.InvalidPermissions, "consultar tipos documentales"));
            }

            if (entity == Folder.EntityName && !AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "FolderType_View" }))
            {
                return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(CultureInfo.InvariantCulture), string.Format(ApiCommonErrors.InvalidPermissions, "consultar tipos de carpeta"));
            }

            if (entity == CaseFolder.EntityName && !AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "CaseFolderType_View" }))
            {
                return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(CultureInfo.InvariantCulture), string.Format(ApiCommonErrors.InvalidPermissions, "consultar tipos de expedientes"));
            }

            try
            {
                DbSession.OpenDbSession();


                var returnValue = string.Empty;

                if (entity == Document.EntityName)
                {
                    var user = ClientCache.Instance.GetSessionUser(token);
                    var result = EntityTypes(user).Split(',');

                    if (result[0] != "" )
                    {
                        
                        List<DocumentType> ListType = new List<DocumentType>();
                        foreach (var typecode in result)
                        {
                            var y = this.DocumentService.FindAllDocumentTypes().Where(x => x.Code == typecode).FirstOrDefault();
                            ListType.Add(y);
                        }

                        var docTypes = SerializableDocumentTypeList.BuildFromTypeList(ListType);

                        returnValue = CommonApi.Serialize(docTypes);
                    }
                    else 
                    {
                        returnValue = "does not have a documentary type assigned";
                    }


                }
                else if (entity == CaseFolder.EntityName)
                {
                    var caseFolderTypes = SerializableCaseFolderTypeList.BuildFromTypeList(this.DocumentService.FindAllCaseFolderTypes()) as SerializableCaseFolderTypeList;

                    returnValue = CommonApi.Serialize(caseFolderTypes);

                }
                else if (entity == Folder.EntityName)
                {
                    var user = ClientCache.Instance.GetSessionUser(token);
                    var result = Folders(user).Split(',');

                    if (result[0] != "")
                    {

                        List<Folder> ListType = new List<Folder>();
                        foreach (var typecode in result)
                        {
                            var forder = this.DocumentService.GetFolder(typecode);
                            if(forder != null)
                            {
                                ListType.Add(forder);
                            }
                            
                        }

                        var docTypes = SerializableFolderList.BuildFromFolderList(ListType);

                        returnValue = CommonApi.Serialize(docTypes);
                    }
                    else
                    {
                        returnValue = "does not have a folders assigned";
                    }
                }
                else
                {
                    //Para ningún caso
                }

                return new XmlRpcResult<string>
                {
                    exitvalue = returnValue,
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public string EntityTypes(string user)
        {
            try
            {
                var XmlPath = GetPathEntityTypesByUser("EntityTypeByUser");
                if (XmlPath.Split(',').Length == 1)
                {
                    XmlDocument XmlEntityTypesByUser = ReadXmlEntityTypesByUser(XmlPath);
                    if (XmlEntityTypesByUser != null)
                    {
                        var Users = LoadXmlEntityTypesByUser(XmlEntityTypesByUser);
                        XmlNodeList AllUser = ((XmlElement)Users[0]).GetElementsByTagName(user);
                        if (AllUser != null)
                        {
                            var resul = AllUser[0].InnerText;
                            return resul;
                        }
                    }
                    return "";
                }
                else
                {
                    return XmlPath.Split(',')[1];
                }
            }
            catch (Exception)
            {
                return "";
            }
            
            
        }

        public string Folders(string user)
        {
            try
            {
                var XmlPath = GetPathEntityTypesByUser("EntityTypeByUser");
                if (XmlPath.Split(',').Length == 1)
                {
                    XmlDocument XmlEntityTypesByUser = ReadXmlEntityTypesByUser(XmlPath);
                    if (XmlEntityTypesByUser != null)
                    {
                        var Folders = LoadXmlFoldersByUser(XmlEntityTypesByUser);
                        if(Folders!=null)
                        {
                            XmlNodeList AllFolder = ((XmlElement)Folders[0]).GetElementsByTagName(user);
                            if (AllFolder != null)
                            {
                                var resul = AllFolder[0].InnerText;
                                return resul;
                            }
                        }
                    }
                    return "";
                }
                else
                {
                    return XmlPath.Split(',')[1];
                }
            }
            catch (Exception)
            {
                return "";
            }


        }
        private XmlNodeList LoadXmlEntityTypesByUser(XmlDocument xmlDocument)
        {
            try
            {
                return xmlDocument.GetElementsByTagName("Users");
            }
            catch (Exception)
            {
                return null;
            }
        }
        private XmlNodeList LoadXmlFoldersByUser(XmlDocument xmlDocument)
        {
            try
            {
                return xmlDocument.GetElementsByTagName("Folders");
            }
            catch (Exception)
            {
                return null;
            }
        }
        private XmlDocument ReadXmlEntityTypesByUser(string file)
        //---------------------------------Funcion que lee el archivo de configuracion y lo devuelve cargado en un XmlDocument--------------------------------  
        {
            try
            {
                var xmlDocument = new XmlDocument();
                xmlDocument.XmlResolver = null;
                var xmlReaderSettings = new XmlReaderSettings();
                xmlReaderSettings.IgnoreComments = true;
                var xmlReader = XmlReader.Create(file, xmlReaderSettings);
                xmlDocument.Load(xmlReader);
                return xmlDocument;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private static string GetPathEntityTypesByUser(string Key)
        //------------------------------------Retorna la ruta del fichero de configuracion de la llave anteriormente ingresa------------------------------------------------------------------------------------------

        {
            var appSettings = ConfigurationManager.AppSettings;
            if (!appSettings.HasKeys())
            {
                return "1,No existen entradas de configuración";
            }
            var keyvalues = appSettings.GetValues(Key)
;
            if (keyvalues == null)
            {
                return "2,No existe una entrada de configuración en appSettings.config para la clave " + Key;
            }
            var customSetting = keyvalues[0];
            if (customSetting == null)
            {
                return "2,No existe una entrada de configuración en appSettings.config para la clave " + Key;
            }
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileRoute = Path.Combine(baseDirectory, customSetting);
            if (!System.IO.File.Exists(fileRoute))
            {
                return "3,El fichero de configuración no existe en Config";
            }
            return fileRoute;
        }
        private void SaveContentRelationGroup(Document doc, Document copyDoc, RelationTypeGroup typeGroup)
        {
            ContentService.SaveContentRelation(new ContentRelation { Source = doc, Target = copyDoc, RelationType = typeGroup?.RelationTypeForSourceContent });
            ContentService.SaveContentRelation(new ContentRelation { Source = copyDoc, Target = doc, RelationType = typeGroup?.RelationTypeIdForTargetContent });

        }

        private XmlRpcResult<string> _CreateDocumentByAutor(string token, string autor, string title, string code, string documentTypeCode, string folderCode, string description, string keywords,
            string relationship, bool withRelationship,
            string filename, string fileDescription, byte[] fileBytearray, string metadataValues, bool createDocument)
        {
            var result = new XmlRpcResult<string>();

            var guid = Guid.Empty;

            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }

            var userName = string.Empty;
            try
            {
                if(!string.IsNullOrEmpty(autor))
                {
                    userName = autor;
                }
                else
                {
                    userName = ClientCache.Instance.GetSessionUser(token);
                }
                
            }
            catch (InvalidCredentialException ex)
            {
                ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            Document document;

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                // El idioma del documento será el idioma del usuario
                string documentCulture = string.Empty;

                var user = UserService.GetUser(userName);

                if (user != null)
                {
                    documentCulture = user.DefaultLanguage;
                }

                //Validación del fichero en caso de existir
                if (createDocument && fileBytearray != null && fileBytearray.Any() && !string.IsNullOrEmpty(filename))
                {
                    var fileValidateResult = FileValidate(new MemoryStream(fileBytearray), filename);
                    if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                    {
                        return ErrorMessage(fileValidateResult.exitvalue.ToString(), fileValidateResult.errormsg);
                    }
                }

                //*** ALTA DOCUMENTO ***//)
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Create)
                {
                    if (string.IsNullOrEmpty(title))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentTitle).ToString(), ApiCommonErrors.MissingDocumentTitle);
                    }

                    var documentType = this.DocumentService.GetDocumentType(!string.IsNullOrEmpty(documentTypeCode) ? documentTypeCode : DocumentType.RootCode);

                    if (documentType == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentType).ToString(), ApiCommonErrors.MissingDocumentType);
                    }

                    if (documentType.IsLocked)
                    {
                        return ErrorMessage(((int)ErrorCodes.LockedDocumentType).ToString(), ApiCommonErrors.LockedDocumentType);
                    }


                    Folder folder;
                    var caseFolderElementCode = string.Empty;
                    if (!string.IsNullOrEmpty(folderCode))
                    {
                        if (folderCode.Contains("#"))
                        {
                            caseFolderElementCode = folderCode.Split('#')[1];
                            folderCode = folderCode.Split('#')[0];
                        }

                        folder = this.DocumentService.GetFolder(folderCode);

                        if (folder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));
                        }


                        //Validamos que el expediente exista, que el hueco exista y que el hueco tenga espacio disponible
                        if (!withRelationship && !string.IsNullOrWhiteSpace(caseFolderElementCode))
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);

                            //El folder no es un expediente ( Expediente no encontrado ).
                            if (cs == null || cs.CaseFolderHolders == null) return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));

                            var cfe = documentService.GetCaseFolderElement(caseFolderElementCode);

                            //No coincide el tipo documental del hueco con el del documento ( Hueco no encontrado ).
                            if (cfe == null || !cfe.DocumentType.Code.Equals(documentTypeCode)) return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);

                            //El hueco no es del tipo de expediente
                            if (cfe.CaseFolderType != cs.EntityType)
                                return ErrorMessage(((int)ErrorCodes.MissingHolderOnCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingHolderOnCaseFolder, caseFolderElementCode, folderCode));

                            var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == folderCode && x.CaseFolderElement.Code == caseFolderElementCode);

                            //Si el hueco ya tiene documentos asignados se valida la cardinalidad
                            if (caseFolderHolder != null)
                            {
                                var cfh = cs.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(caseFolderElementCode));
                                if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                                {
                                    return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString()
                                        , ApiCommonErrors.AllCaseFolderLocationsFilled);
                                }
                            }
                        }


                    }
                    else
                    {
                        folder = documentType.DefaultFolder ?? this.DocumentService.GetFolder(Folder.InboxCode);
                    }

                    if (folder.IsClosed)
                    {
                        return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                    }

                    // Hay que tener en cuenta el modo de entrada del documento si está establecido.
                    DocumentRegistryMode mode = DocumentRegistryMode.Normal;

                    var modeValue = ClientCache.Instance.GetValue(token, CommonApi.ModeKey);

                    if (!string.IsNullOrEmpty(modeValue))
                    {
                        if (modeValue.ToLower() == "input")
                        {
                            mode = DocumentRegistryMode.In;
                        }
                        else
                        {
                            if (modeValue.ToLower() == "output")
                            {
                                mode = DocumentRegistryMode.Out;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(code))
                    {
                        //Por prevensión, se quitan los espacios
                        code = code.Replace(" ", "");

                        if (DocumentService.ExistDocument(code))
                        {
                            return ErrorMessage(((int)ErrorCodes.DuplicateDocumentCode).ToString(), string.Format(ApiCommonErrors.DuplicateDocumentCode, code));
                        }
                    }
                    else
                    {
                        code = DocumentService.GenerateDocumentCode(documentType, folder, mode, true);
                    }

                    document = new Document
                    {
                        Author = userName,
                        Code = code,
                        Description = new CultureString(documentCulture, description),
                        EntityType = documentType,
                        Folder = folder,
                        Title = new CultureString(documentCulture, title),
                        VersionDetail = "Original version",
                        VersionSerieId = Guid.NewGuid(),
                        IsActiveVersion = true,
                        VersionLabel = "1.0",
                        Keywords = GetKeywords(keywords),
                        Language = documentCulture,
                        Mode = mode,
                        WorkflowStateDate = DateTime.Now.ToUniversalTime()
                    };

                    // Comprobamos si habían metadatos para actualizar
                    this.GetMetadata(token, document);

                    // Obtenemos Ip remota
                    FieldValue remoteIpFieldValue = GetRemoteIpFieldValue();

                    if (remoteIpFieldValue != null)
                    {
                        document.FieldValues.Add(remoteIpFieldValue);
                    }

                    // Obtenemos MAC remota
                    var remoteMacFieldValue = GetRemoteMacFieldValue();

                    if (remoteMacFieldValue != null)
                    {
                        document.FieldValues.Add(remoteMacFieldValue);
                    }

                    // Obtenemos el generador de código utilizado
                    var codeGeneratorFieldValue = GetCodeGeneratorFieldValue();

                    if (codeGeneratorFieldValue != null)
                    {
                        document.FieldValues.Add(codeGeneratorFieldValue);
                    }

                    // Obtenemos el dispositivo utilizado
                    var registryDeviceFieldValue = GetRegistryDeviceFieldValue(ClientCache.Instance.GetSessionDeviceToLogin(token));

                    if (registryDeviceFieldValue != null)
                    {
                        document.FieldValues.Add(registryDeviceFieldValue);
                    }

                    // TODO : se podría dar el caso de agregar campos que no pertenecen al tipo del documento, se deberían quitar o devolver un error                                                            

                    CommonWebServices.SetCurrentUserNameLog(token, document.Code);

                    this.DocumentService.SetCaptureValues(document, "webService", "CreateDocumentByAuthor");
                    this.DocumentService.SetRegistryCaptureValues(document, "webService", document.Code);

                    document = this.DocumentService.SaveDocument(document, false);

                    // Hacemos esto porque puede que en el AfterSave cambien el código 
                    if (document != null)
                    {
                        code = document.Code;
                        guid = document.Id;
                    }

                    if (createDocument)
                    {
                        if (fileBytearray != null && fileBytearray.Any() && !string.IsNullOrEmpty(filename))
                        {
                            UploadFile(token, filename, fileDescription, fileBytearray, document);
                        }
                        if (!string.IsNullOrEmpty(metadataValues))
                        {
                            UpdateMetadataValues(token, document, metadataValues);
                        }
                    }

                    // Si va a un hueco de un expediente, lo asociamos al hueco
                    if (!string.IsNullOrEmpty(caseFolderElementCode))
                    {


                        try
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);
                            DocumentService.AssignDocumentToHolder(cs, document, caseFolderElementCode);
                        }
                        catch (Exception)
                        {
                            return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);
                        }

                    }

                    try
                    {
                        if (document.EntityType != null && document.EntityType.AssociatedWorkflow != null)
                        {
                            var username = ClientCache.Instance.GetSessionUser(token);

                            if (!string.IsNullOrEmpty(username))
                            {
                                if (user != null)
                                {
                                    var workflowStates = this.WorkflowService.GetAllPossibleInitialStates(document);

                                    if (workflowStates != null && workflowStates.Count > 0)
                                    {
                                        document.WorkflowState = workflowStates[0].StateName;
                                    }

                                    document.WorkflowStateDate = DateTime.Now.ToUniversalTime();

                                    var context = new WorkflowContextBase()
                                    {
                                        Content = document,
                                        User = new UserPrincipal(user),
                                        Comments = new CultureString("es-ES", "Nuevo documento desde webservice")
                                    };

                                    WorkflowService.OnCreateItemWithWorkflow(document, context);
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        //Código para capturar excepción
                    }
                    if (withRelationship) RelateBetweenDocuments(document, relationship);
                }

                //*** MODIFICACIÓN DOCUMENTO ***//
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Update)
                {
                    code = ClientCache.Instance.GetSessionEntityCode(token);

                    document = this.DocumentService.GetDocument(code);

                    if (!string.IsNullOrEmpty(title))
                    {
                        if (document.Title == null)
                        {
                            document.Title = new CultureString(documentCulture, title);
                        }
                        else
                        {
                            document.Title.AddValue(documentCulture, title);
                        }
                    }

                    if (!string.IsNullOrEmpty(description))
                    {
                        if (document.Description == null)
                        {
                            document.Description = new CultureString(documentCulture, description);
                        }
                        else
                        {
                            document.Description.AddValue(documentCulture, description);
                        }
                    }

                    Document doc;
                    if (!withRelationship)
                    {
                        Folder updatefolder;
                        var uploadcaseFolderElementCode = string.Empty;
                        if (!string.IsNullOrEmpty(folderCode))
                        {
                            if (folderCode.Contains("#"))
                            {
                                uploadcaseFolderElementCode = folderCode.Split('#')[1];
                                folderCode = folderCode.Split('#')[0];
                            }

                            updatefolder = this.DocumentService.GetFolder(folderCode);

                            if (updatefolder == null)
                            {
                                return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));
                            }

                            //Validamos que el expediente exista, que el hueco exista y que el hueco tenga espacio disponible
                            if (!string.IsNullOrWhiteSpace(uploadcaseFolderElementCode))
                            {
                                var cs = DocumentService.GetCaseFolder(updatefolder.Id);

                                //El folder no es un expediente ( Expediente no encontrado ).
                                if (cs == null || cs.CaseFolderHolders == null) return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));

                                var cfe = documentService.GetCaseFolderElement(uploadcaseFolderElementCode);

                                //No coincide el tipo documental del hueco con el del documento ( Hueco no encontrado ).
                                if (cfe == null || !cfe.DocumentType.Code.Equals(documentTypeCode)) return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);

                                //El hueco no es del tipo de expediente
                                if (cfe.CaseFolderType != cs.EntityType)
                                    return ErrorMessage(((int)ErrorCodes.MissingHolderOnCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingHolderOnCaseFolder, uploadcaseFolderElementCode, folderCode));

                                var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == folderCode && x.CaseFolderElement.Code == uploadcaseFolderElementCode);

                                //Si el hueco ya tiene documentos asignados se valida la cardinalidad
                                if (caseFolderHolder != null)
                                {
                                    var cfh = cs.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(uploadcaseFolderElementCode));
                                    if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                                    {
                                        return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString()
                                            , ApiCommonErrors.AllCaseFolderLocationsFilled);
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(uploadcaseFolderElementCode))
                            {
                                try
                                {
                                    var cs = DocumentService.GetCaseFolder(updatefolder.Id);
                                    DocumentService.AssignDocumentToHolder(cs, document, uploadcaseFolderElementCode);
                                }
                                catch (Exception)
                                {
                                    return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);
                                }
                            }
                            else
                            {
                                document.Folder = updatefolder;
                            }

                            doc = this.DocumentService.SaveDocument(document, true, true);

                        }
                        else
                        {
                            doc = this.DocumentService.SaveDocument(document, false, true);
                        }
                    }
                    else
                    {
                        doc = this.DocumentService.SaveDocument(document, false, true);
                    }

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, document);

                    CommonWebServices.SetCurrentUserNameLog(token, document.Code);

                    if (doc != null)
                    {
                        code = doc.Code;
                        guid = doc.Id;
                    }
                    if (withRelationship) RelateBetweenDocuments(document, relationship);
                    if (createDocument)
                    {
                        if (fileBytearray.Length >= 1)
                        {
                            // File
                            UploadFile(token, filename, fileDescription, fileBytearray, doc);
                        }
                        if (!string.IsNullOrEmpty(metadataValues))
                        {
                            UpdateMetadataValues(token, doc, metadataValues);
                        }
                    }
                }

                result.exitvalue = code;
                result.guidvalue = guid;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> CreateDocumentByAutor(string token, string autor, string title, string code, string documentTypeCode, string folderCode, string description, string keywords, string filename, string fileDescription, byte[] fileBytearray, string metadataValues)
        {
            return _CreateDocumentByAutor(token, autor, title, code, documentTypeCode, folderCode, description, keywords, string.Empty, false,
                filename, fileDescription, fileBytearray, metadataValues, true);
        }

        private XmlRpcResult<string> _CreateDocumentOrg(string token, string autor, string name, string nit, string title, string DateCreated, string code, string documentTypeCode, string folderCode, string description, string keywords,
            string relationship, bool withRelationship,
            string filename, string fileDescription, byte[] fileBytearray, string metadataValues, bool createDocument)
        {
            var result = new XmlRpcResult<string>();

            var guid = Guid.Empty;
            string mssg = string.Empty;

            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }

            var userName = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(autor))
                {
                    userName = autor;
                }
                else
                {
                    userName = ClientCache.Instance.GetSessionUser(token);
                }

            }
            catch (InvalidCredentialException ex)
            {
                ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            Document document;

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Document_Edit" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar documentos"));
                }

                // El idioma del documento será el idioma del usuario
                string documentCulture = string.Empty;

                var user = UserService.GetUser(userName);

                if (user != null)
                {
                    documentCulture = user.DefaultLanguage;
                }

                //Validación del fichero en caso de existir
                if (createDocument && fileBytearray != null && fileBytearray.Any() && !string.IsNullOrEmpty(filename))
                {
                    var fileValidateResult = FileValidate(new MemoryStream(fileBytearray), filename);
                    if (!string.IsNullOrEmpty(fileValidateResult.errormsg))
                    {
                        return ErrorMessage(fileValidateResult.exitvalue.ToString(), fileValidateResult.errormsg);
                    }
                }

                //*** ALTA DOCUMENTO ***//)
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Create)
                {
                    if (string.IsNullOrEmpty(title))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentTitle).ToString(), ApiCommonErrors.MissingDocumentTitle);
                    }

                    var documentType = this.DocumentService.GetDocumentType(!string.IsNullOrEmpty(documentTypeCode) ? documentTypeCode : DocumentType.RootCode);

                    if (documentType == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingDocumentType).ToString(), ApiCommonErrors.MissingDocumentType);
                    }

                    if (documentType.IsLocked)
                    {
                        return ErrorMessage(((int)ErrorCodes.LockedDocumentType).ToString(), ApiCommonErrors.LockedDocumentType);
                    }


                    Folder folder;
                    var caseFolderElementCode = string.Empty;
                    if (!string.IsNullOrEmpty(folderCode))
                    {
                        if (folderCode.Contains("#"))
                        {
                            caseFolderElementCode = folderCode.Split('#')[1];
                            folderCode = folderCode.Split('#')[0];
                        }

                        folder = this.DocumentService.GetFolder(folderCode);

                        if (folder == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));
                        }


                        //Validamos que el expediente exista, que el hueco exista y que el hueco tenga espacio disponible
                        if (!withRelationship && !string.IsNullOrWhiteSpace(caseFolderElementCode))
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);

                            //El folder no es un expediente ( Expediente no encontrado ).
                            if (cs == null || cs.CaseFolderHolders == null) return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));

                            var cfe = documentService.GetCaseFolderElement(caseFolderElementCode);

                            //No coincide el tipo documental del hueco con el del documento ( Hueco no encontrado ).
                            if (cfe == null || !cfe.DocumentType.Code.Equals(documentTypeCode)) return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);

                            //El hueco no es del tipo de expediente
                            if (cfe.CaseFolderType != cs.EntityType)
                                return ErrorMessage(((int)ErrorCodes.MissingHolderOnCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingHolderOnCaseFolder, caseFolderElementCode, folderCode));

                            var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == folderCode && x.CaseFolderElement.Code == caseFolderElementCode);

                            //Si el hueco ya tiene documentos asignados se valida la cardinalidad
                            if (caseFolderHolder != null)
                            {
                                var cfh = cs.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(caseFolderElementCode));
                                if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                                {
                                    return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString()
                                        , ApiCommonErrors.AllCaseFolderLocationsFilled);
                                }
                            }
                        }


                    }
                    else
                    {
                        folder = documentType.DefaultFolder ?? this.DocumentService.GetFolder(Folder.InboxCode);
                    }

                    if (folder.IsClosed)
                    {
                        return ErrorMessage(((int)ErrorCodes.FolderIsClosed).ToString(), ApiCommonErrors.FolderIsClosed);
                    }

                    // Hay que tener en cuenta el modo de entrada del documento si está establecido.
                    DocumentRegistryMode mode = DocumentRegistryMode.Normal;

                    var modeValue = ClientCache.Instance.GetValue(token, CommonApi.ModeKey);

                    if (!string.IsNullOrEmpty(modeValue))
                    {
                        if (modeValue.ToLower() == "input")
                        {
                            mode = DocumentRegistryMode.In;
                        }
                        else
                        {
                            if (modeValue.ToLower() == "output")
                            {
                                mode = DocumentRegistryMode.Out;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(code))
                    {
                        //Por prevensión, se quitan los espacios
                        code = code.Replace(" ", "");

                        if (DocumentService.ExistDocument(code))
                        {
                            return ErrorMessage(((int)ErrorCodes.DuplicateDocumentCode).ToString(), string.Format(ApiCommonErrors.DuplicateDocumentCode, code));
                        }
                    }
                    else
                    {
                        code = DocumentService.GenerateDocumentCode(documentType, folder, mode, true);
                    }

                    document = new Document
                    {
                        Author = userName,
                        Code = code,
                        Description = new CultureString(documentCulture, description),
                        EntityType = documentType,
                        Folder = folder,
                        Title = new CultureString(documentCulture, title),
                        VersionDetail = "Original version",
                        VersionSerieId = Guid.NewGuid(),
                        IsActiveVersion = true,
                        VersionLabel = "1.0",
                        Keywords = GetKeywords(keywords),
                        Language = documentCulture,
                        Mode = mode,
                        WorkflowStateDate = DateTime.Now.ToUniversalTime()
                    };

                    //Guardar OrgDatabaseLinks
                    StepSaveMetadataEmpresa(token, document, nit, name);

                    // Comprobamos si habían metadatos para actualizar
                    this.GetMetadata(token, document);

                    // Obtenemos Ip remota
                    FieldValue remoteIpFieldValue = GetRemoteIpFieldValue();

                    if (remoteIpFieldValue != null)
                    {
                        document.FieldValues.Add(remoteIpFieldValue);
                    }

                    // Obtenemos MAC remota
                    var remoteMacFieldValue = GetRemoteMacFieldValue();

                    if (remoteMacFieldValue != null)
                    {
                        document.FieldValues.Add(remoteMacFieldValue);
                    }

                    // Obtenemos el generador de código utilizado
                    var codeGeneratorFieldValue = GetCodeGeneratorFieldValue();

                    if (codeGeneratorFieldValue != null)
                    {
                        document.FieldValues.Add(codeGeneratorFieldValue);
                    }

                    // Obtenemos el dispositivo utilizado
                    var registryDeviceFieldValue = GetRegistryDeviceFieldValue(ClientCache.Instance.GetSessionDeviceToLogin(token));

                    if (registryDeviceFieldValue != null)
                    {
                        document.FieldValues.Add(registryDeviceFieldValue);
                    }

                    // TODO : se podría dar el caso de agregar campos que no pertenecen al tipo del documento, se deberían quitar o devolver un error                                                            

                    CommonWebServices.SetCurrentUserNameLog(token, document.Code);

                    this.DocumentService.SetCaptureValues(document, "webService", "CreateDocumentByOrg");
                    this.DocumentService.SetRegistryCaptureValues(document, "webService", document.Code);

                    document = this.DocumentService.SaveDocument(document, false);
                    
                    // Hacemos esto porque el SaveDocument actualiza la fecha 
                    if (document.DateCreated != ChageDate(DateCreated, mssg))
                    {
                        document.DateCreated = ChageDate(DateCreated, mssg);
                    }

                    // Hacemos esto porque puede que en el AfterSave cambien el código 
                    if (document != null)
                    {
                        code = document.Code;
                        guid = document.Id;
                    }

                    if (createDocument)
                    {
                        if (fileBytearray != null && fileBytearray.Any() && !string.IsNullOrEmpty(filename))
                        {
                            UploadFile(token, filename, fileDescription, fileBytearray, document);
                        }
                        if (!string.IsNullOrEmpty(metadataValues))
                        {
                            UpdateMetadataValues(token, document, metadataValues);
                        }
                    }

                    // Si va a un hueco de un expediente, lo asociamos al hueco
                    if (!string.IsNullOrEmpty(caseFolderElementCode))
                    {


                        try
                        {
                            var cs = DocumentService.GetCaseFolder(folder.Id);
                            DocumentService.AssignDocumentToHolder(cs, document, caseFolderElementCode);
                        }
                        catch (Exception)
                        {
                            return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);
                        }

                    }

                    try
                    {
                        if (document.EntityType != null && document.EntityType.AssociatedWorkflow != null)
                        {
                            var username = ClientCache.Instance.GetSessionUser(token);

                            if (!string.IsNullOrEmpty(username))
                            {
                                if (user != null)
                                {
                                    var workflowStates = this.WorkflowService.GetAllPossibleInitialStates(document);

                                    if (workflowStates != null && workflowStates.Count > 0)
                                    {
                                        document.WorkflowState = workflowStates[0].StateName;
                                    }

                                    document.WorkflowStateDate = DateTime.Now.ToUniversalTime();

                                    var context = new WorkflowContextBase()
                                    {
                                        Content = document,
                                        User = new UserPrincipal(user),
                                        Comments = new CultureString("es-ES", "Nuevo documento desde webservice")
                                    };

                                    WorkflowService.OnCreateItemWithWorkflow(document, context);
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {
                        //Código para capturar excepción
                    }
                    if (withRelationship) RelateBetweenDocuments(document, relationship);
                }

                //*** MODIFICACIÓN DOCUMENTO ***//
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Update)
                {
                    code = ClientCache.Instance.GetSessionEntityCode(token);

                    document = this.DocumentService.GetDocument(code);

                    if (!string.IsNullOrEmpty(title))
                    {
                        if (document.Title == null)
                        {
                            document.Title = new CultureString(documentCulture, title);
                        }
                        else
                        {
                            document.Title.AddValue(documentCulture, title);
                        }
                    }

                    if (!string.IsNullOrEmpty(description))
                    {
                        if (document.Description == null)
                        {
                            document.Description = new CultureString(documentCulture, description);
                        }
                        else
                        {
                            document.Description.AddValue(documentCulture, description);
                        }
                    }

                    Document doc;
                    if (!withRelationship)
                    {
                        Folder updatefolder;
                        var uploadcaseFolderElementCode = string.Empty;
                        if (!string.IsNullOrEmpty(folderCode))
                        {
                            if (folderCode.Contains("#"))
                            {
                                uploadcaseFolderElementCode = folderCode.Split('#')[1];
                                folderCode = folderCode.Split('#')[0];
                            }

                            updatefolder = this.DocumentService.GetFolder(folderCode);

                            if (updatefolder == null)
                            {
                                return ErrorMessage(((int)ErrorCodes.MissingFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));
                            }

                            //Validamos que el expediente exista, que el hueco exista y que el hueco tenga espacio disponible
                            if (!string.IsNullOrWhiteSpace(uploadcaseFolderElementCode))
                            {
                                var cs = DocumentService.GetCaseFolder(updatefolder.Id);

                                //El folder no es un expediente ( Expediente no encontrado ).
                                if (cs == null || cs.CaseFolderHolders == null) return ErrorMessage(((int)ErrorCodes.MissingCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingFolder, folderCode));

                                var cfe = documentService.GetCaseFolderElement(uploadcaseFolderElementCode);

                                //No coincide el tipo documental del hueco con el del documento ( Hueco no encontrado ).
                                if (cfe == null || !cfe.DocumentType.Code.Equals(documentTypeCode)) return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);

                                //El hueco no es del tipo de expediente
                                if (cfe.CaseFolderType != cs.EntityType)
                                    return ErrorMessage(((int)ErrorCodes.MissingHolderOnCaseFolder).ToString(), string.Format(ApiCommonErrors.MissingHolderOnCaseFolder, uploadcaseFolderElementCode, folderCode));

                                var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == folderCode && x.CaseFolderElement.Code == uploadcaseFolderElementCode);

                                //Si el hueco ya tiene documentos asignados se valida la cardinalidad
                                if (caseFolderHolder != null)
                                {
                                    var cfh = cs.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(uploadcaseFolderElementCode));
                                    if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                                    {
                                        return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString()
                                            , ApiCommonErrors.AllCaseFolderLocationsFilled);
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(uploadcaseFolderElementCode))
                            {
                                try
                                {
                                    var cs = DocumentService.GetCaseFolder(updatefolder.Id);
                                    DocumentService.AssignDocumentToHolder(cs, document, uploadcaseFolderElementCode);
                                }
                                catch (Exception)
                                {
                                    return ErrorMessage(((int)ErrorCodes.AllCaseFolderLocationsFilled).ToString(), ApiCommonErrors.AllCaseFolderLocationsFilled);
                                }
                            }
                            else
                            {
                                document.Folder = updatefolder;
                            }

                            doc = this.DocumentService.SaveDocument(document, true, true);

                        }
                        else
                        {
                            doc = this.DocumentService.SaveDocument(document, false, true);
                        }
                    }
                    else
                    {
                        doc = this.DocumentService.SaveDocument(document, false, true);
                    }

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, document);

                    CommonWebServices.SetCurrentUserNameLog(token, document.Code);

                    if (doc != null)
                    {
                        code = doc.Code;
                        guid = doc.Id;
                    }
                    if (withRelationship) RelateBetweenDocuments(document, relationship);
                    if (createDocument)
                    {
                        if (fileBytearray.Length >= 1)
                        {
                            // File
                            UploadFile(token, filename, fileDescription, fileBytearray, doc);
                        }
                        if (!string.IsNullOrEmpty(metadataValues))
                        {
                            UpdateMetadataValues(token, doc, metadataValues);
                        }
                    }
                }

                result.exitvalue = code;
                result.guidvalue = guid;
                result.errormsg = mssg;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> CreateDocumentOrg(string token, string autor, string name, string nit, string title, string DateCreated, string code, string documentTypeCode, string folderCode, string description, string keywords, string filename, string fileDescription, byte[] fileBytearray, string metadataValues) 
        {
            return _CreateDocumentOrg(token, autor, name, nit,  title, DateCreated, code, documentTypeCode, folderCode, description, keywords, string.Empty, false,
                filename, fileDescription, fileBytearray, metadataValues, true);
        }

        private XmlRpcResult<string> GetMetadataBase64(string file)
        {
            var xmlresult = new XmlRpcResult<string>();

            var item = ContentService.GetFile(new Guid(file));
            var rep = RepositoryService.GetRepository(FileRepository.CustomFileRepository);
            
            if (RepositoryService.ExistFile(FileRepository.CustomFileRepository, item.Id))
            {
                using (var stream = rep.GetContent(rep.RootPath + item.Path))
                {
                    var namefile = Path.GetFileName(item.Path);
                    var mimeType = Path.GetExtension(rep.RootPath + item.Path);
                    
                    if (stream != null)
                    {
                        var base64 = GetBytes(stream);
                        var string64 = Convert.ToBase64String(base64);

                        xmlresult.exitvalue = FormatFieldStreem(namefile, base64.Length.ToString(), mimeType, string64);
                    }
          
                }
            }
            else
            {
                return ErrorMessage("0", "Fichero no encontrado en el repositorio");
            }

            return xmlresult;
        }

        public XmlRpcResult<string> CreateContact(string token, string type, string tipoIdentificacion, string numIdentificacion, string name, string lastname, string email, string address, string country, string phone, string cellPhone, string enabled,
            string nickName, string senderName, string jobTitle, string birthday, string location, string website, string sector, string externalId)
        {

            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) != ClientCache.AccessLevel.Create)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }

            var xmlresult = new XmlRpcResult<string>();
            if (string.IsNullOrEmpty(type) || type == "?")
            {
                xmlresult.exitvalue = $"El tipo de contacto de obligatorio puede ser BusinessContact, UserContact, EspContact, EstateContact";
                return xmlresult;
            }
            string value = string.Empty;

            if (string.IsNullOrEmpty(numIdentificacion) || numIdentificacion == "?")
            {
                xmlresult.exitvalue = $"El numero de identificacion del contact o codigo es necesario para crear el contacto";
                return xmlresult;
            }

            BaseContact contact = null;
        
            var baseContactService = CustomFieldService.GetBaseContactService(type);
            if (baseContactService == null)
            {
                xmlresult.exitvalue = $"tipo de contacto inexistente {type}";
                return xmlresult;
            }


            Dictionary<string, string> newValuesContact = new Dictionary<string, string>();
            BaseContact baseContact = new BaseContact();
            int externalIdValue = 0;
            bool isEnabled = false;

            if (!string.IsNullOrEmpty(numIdentificacion) && numIdentificacion != "?")
            {
                contact = baseContactService.GetBaseContact(numIdentificacion);
            }


            if (contact != null)
            {
                value = $"{baseContact.Id}|{baseContact.IdType}|{baseContact.Code}|{baseContact.Name}|{baseContact.LastName}|{baseContact.Email}|{baseContact.Phone}|{baseContact.CellPhone}|{baseContact.Address}|{baseContact.DateCreated}";
                xmlresult.exitvalue = $"No se puede crear al contacto debido a que ya existe, informacion de contacto: {value}";
                return xmlresult;
            }

            if (!string.IsNullOrEmpty(tipoIdentificacion) && tipoIdentificacion != "?") baseContact.IdType = tipoIdentificacion;
            if (!string.IsNullOrEmpty(numIdentificacion) && numIdentificacion != "?") baseContact.Code = numIdentificacion;
            if (!string.IsNullOrEmpty(name) && name != "?") baseContact.Name = name;
            if (!string.IsNullOrEmpty(lastname) && lastname != "?") baseContact.LastName = lastname;
            if (!string.IsNullOrEmpty(email) && email.Contains("@") && email != "?") baseContact.Email = email;
            if (!string.IsNullOrEmpty(phone) && phone != "?") baseContact.Phone = phone;
            if (!string.IsNullOrEmpty(address) && address != "?")
            {
                baseContact.Address = address;
            }
            else
            {
                baseContact.Address = "_NO ASIGNADO";
            }
            if (!string.IsNullOrEmpty(cellPhone) && cellPhone != "?") baseContact.CellPhone = cellPhone;
            if (!string.IsNullOrEmpty(externalId) && externalId != "?") int.TryParse(externalId, out externalIdValue);
            baseContact.ExternalId = externalIdValue;

            if (!string.IsNullOrEmpty(country) && country != "?")
            {
                string valueCountry = ValidateCountryBaseContact(country);
                if (!string.IsNullOrEmpty(valueCountry))
                {
                    baseContact.Country = valueCountry.Substring(0, valueCountry.Length - 1);
                }
            }

            if (!string.IsNullOrEmpty(enabled) && enabled != "?") bool.TryParse(enabled, out isEnabled);
            baseContact.Enabled = isEnabled;

            if (!string.IsNullOrEmpty(senderName) && senderName != "?") baseContact.SenderName = senderName;


            if (!string.IsNullOrEmpty(location) && location != "?")
            {
                newValuesContact.Add("location", location);
            }

            if (type.ToLower() == "usercontact")
            {
                if (!string.IsNullOrEmpty(nickName) && nickName != "?")
                {
                    newValuesContact.Add("nickname", nickName);
                }

                if (!string.IsNullOrEmpty(jobTitle) && jobTitle != "?")
                {
                    newValuesContact.Add("jobtitle", jobTitle);
                }

                if (!string.IsNullOrEmpty(birthday) && birthday != "?")
                {
                    newValuesContact.Add("birthday", birthday);
                }
            }

            if (type.ToLower() == "businesscontact")
            {
                if (!string.IsNullOrEmpty(website) && website != "?")
                {
                    newValuesContact.Add("website", website);
                }

                if (!string.IsNullOrEmpty(sector) && sector != "?")
                {
                    newValuesContact.Add("sector", sector);
                }

            }

            switch (type.ToLower())
            {
                case "usercontact":
                    baseContact.Type = "UserContact";
                    break;
                case "businesscontact":
                    baseContact.Type = "BusinessContact";
                    break;
                case "espcontact":
                    baseContact.Type = "EspContact";
                    break;
                case "estatecontact":
                    baseContact.Type = "EstateContact";
                    break;
            }

            var baseContactSave = baseContactService.SaveOrUpdateContact(baseContact, newValuesContact);

            if (baseContactSave != null)
            {
                value = $"{baseContactSave.Id}|{baseContactSave.IdType}|{baseContactSave.Code}|{baseContactSave.Name}|{baseContactSave.LastName}|{baseContactSave.Email}|{baseContactSave.Phone}|{baseContactSave.CellPhone}|{baseContactSave.Address}|{baseContactSave.DateCreated}";
            }
            

            if (string.IsNullOrEmpty(value))
            {
                xmlresult.exitvalue = $"No se pudo crear el contacto debido a que losno se encuentra el tipo de contacto";
            }
            else
            {
                xmlresult.exitvalue = $"Informacion del contacto: {value}";
            }
            
            return xmlresult;
        }

        public XmlRpcResult<string>ConsultContact(string token, string type, string idOrCode)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) != ClientCache.AccessLevel.Query)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }

            var xmlresult = new XmlRpcResult<string>();
            string value = string.Empty;
            if (string.IsNullOrEmpty(type) || type == "?")
            {
                xmlresult.exitvalue = $"El tipo de contacto de obligatorio puede ser BusinessContact, UserContact, EspContact, EstateContact";
                return xmlresult;
            }

            if (string.IsNullOrEmpty(idOrCode) || idOrCode == "?")
            {
                xmlresult.exitvalue = $"El id del contact o codigo es necesario para realizar la consulta";
                return xmlresult;
            }

            var typesContact = type.Split(',');
            IBaseContactService baseContactService = null;
            foreach (var typeContact in typesContact)
            {
                baseContactService = CustomFieldService.GetBaseContactService(typeContact);

                if (baseContactService != null)
                {
                    BaseContact baseContact = null;

                    if (Guid.TryParse(idOrCode, out var resultGuid))
                    {
                        baseContact = baseContactService.GetBaseContact(resultGuid);
                    }
                    else
                    {
                        baseContact = baseContactService.GetBaseContact(idOrCode);
                    }

                    if (baseContact != null)
                    {
                        value = $"{baseContact.Id}|{baseContact.IdType}|{baseContact.Code}|{baseContact.Name}|{baseContact.LastName}|{baseContact.Email}|{baseContact.CellPhone}|{baseContact.DateCreated}";
                        break;
                    }
                }

            }

            if (baseContactService == null)
            {
                xmlresult.exitvalue = $"Los tipos de contacto son inexistentes";
                return xmlresult;
            }

            if (string.IsNullOrEmpty(value))
            {
                xmlresult.exitvalue = $"No existe contacto";
            }
            else
            {
                xmlresult.exitvalue = $"Informacion del contacto: {value}";
            }
            
            return xmlresult;
        }

        public XmlRpcResult<string> EditContact(string token, string type, string idOrCode, string tipoIdentificacion, string numIdentificacion, string name, string lastname, string email, string address, string country, string phone, string cellPhone, string enabled,
            string nickName, string senderName, string jobTitle, string birthday, string location, string website, string sector, string externalId)
            
        {

            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) != ClientCache.AccessLevel.Create)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }


            var xmlresult = new XmlRpcResult<string>();
            string value = string.Empty;
            if (string.IsNullOrEmpty(type) || type == "?")
            {
                xmlresult.exitvalue = $"El tipo de contacto de obligatorio puede ser BusinessContact, UserContact, EspContact, EstateContact";
                return xmlresult;
            }

            if (string.IsNullOrEmpty(idOrCode) || idOrCode == "?")
            {
                xmlresult.exitvalue = $"El id del contact o codigo es necesario";
                return xmlresult;
            }


            IBaseContactService baseContactService = null;
            BaseContact baseContact = null;


            baseContactService = CustomFieldService.GetBaseContactService(type);


            if (baseContactService == null)
            {
                xmlresult.exitvalue = $"Tipo de contacto inexistente debido a que solo pueden puede ser BusinessContact, UserContact, EspContact, EstateContact";
                return xmlresult;
            }

           
            if (Guid.TryParse(idOrCode, out var resultGuid))
            {
                baseContact = baseContactService.GetBaseContact(resultGuid);
            }
            else
            {
                baseContact = baseContactService.GetBaseContact(idOrCode);
            }

            if (baseContact != null)
            {
                Dictionary<string, string> newValuesContact = new Dictionary<string, string>();
                bool isEnabled = false;
                int externalIdValue = 0;
                if (!string.IsNullOrEmpty(tipoIdentificacion) && tipoIdentificacion != "?") baseContact.IdType = tipoIdentificacion;
                if (!string.IsNullOrEmpty(numIdentificacion) && numIdentificacion != "?") baseContact.Code = numIdentificacion;
                if (!string.IsNullOrEmpty(name) && name != "?") baseContact.Name = name;
                if (!string.IsNullOrEmpty(lastname) && lastname != "?") baseContact.LastName = lastname;
                if (!string.IsNullOrEmpty(email) && email.Contains("@") && email != "?") baseContact.Email = email;
                if (!string.IsNullOrEmpty(phone) && phone != "?") baseContact.Phone = phone;
                if (!string.IsNullOrEmpty(address) && address != "?") baseContact.Address = address;
                if (!string.IsNullOrEmpty(cellPhone) && cellPhone != "?") baseContact.CellPhone = cellPhone;
                if (!string.IsNullOrEmpty(country) && country != "?")
                {
                    string valueCountry = ValidateCountryBaseContact(country);
                    if (!string.IsNullOrEmpty(valueCountry))
                    {
                        baseContact.Country = valueCountry.Substring(0, valueCountry.Length - 1);
                    }
                }



                if (!string.IsNullOrEmpty(enabled) && enabled != "?") bool.TryParse(enabled, out isEnabled);
                baseContact.Enabled = isEnabled;
                if (!string.IsNullOrEmpty(externalId) && externalId != "?") int.TryParse(externalId, out externalIdValue);
                baseContact.ExternalId = externalIdValue;

                if (!string.IsNullOrEmpty(senderName) && senderName != "?") baseContact.SenderName = senderName;

                if (!string.IsNullOrEmpty(location) && location != "?")
                {
                    newValuesContact.Add("location", location);
                }

                if (type.ToLower() == "usercontact")
                {
                    if (!string.IsNullOrEmpty(nickName) && nickName != "?")
                    {
                        newValuesContact.Add("nickname", nickName);
                    }

                    if (!string.IsNullOrEmpty(jobTitle) && jobTitle != "?")
                    {
                        newValuesContact.Add("jobtitle", jobTitle);
                    }

                    if (!string.IsNullOrEmpty(birthday) && birthday != "?")
                    {
                        newValuesContact.Add("birthday", birthday);
                    }
                }

                if (type.ToLower() == "businesscontact")
                {
                    if (!string.IsNullOrEmpty(website) && website != "?")
                    {
                        newValuesContact.Add("website", website);
                    }

                    if (!string.IsNullOrEmpty(sector) && sector != "?")
                    {
                        newValuesContact.Add("sector", sector);
                    }

                }

                baseContact = baseContactService.SaveOrUpdateContact(baseContact, newValuesContact);
                value = $"{baseContact.Id}|{baseContact.IdType}|{baseContact.Code}|{baseContact.Name}|{baseContact.LastName}|{baseContact.Email}|{baseContact.Phone}|{baseContact.CellPhone}|{baseContact.Address}|{baseContact.DateCreated}";
            }
            

            if (string.IsNullOrEmpty(value))
            {
                xmlresult.exitvalue = $"No existe contacto con identificacion {idOrCode}";
            }
            else
            {
                xmlresult.exitvalue = $"Informacion del contacto modificado: {value}";
            }

            return xmlresult;
        }

        public string ValidateCountryBaseContact(string country)
        {

            var listlevel = 1;
            var countries = CustomFieldService.GetMasterList("Countries");
            var currentList = countries;
            string result = string.Empty;
            int codeCountry = 0;
            foreach (var val in country.Split(','))
            {
                if (!int.TryParse(val, out codeCountry))
                {
                    result += ",";
                    continue;
                }

                if (listlevel == 1)
                {
                    var rootElement = (from e in countries.ListElements
                                       where e.Id == codeCountry
                                       select e).FirstOrDefault();

                    if (rootElement != null)
                    {
                        result += rootElement.Id+",";
                      
                        currentList = rootElement.ChildList;
                    }
                    else
                    {
                        result += ",";
                    }
                }
                else
                {
                    if (val != null && !string.IsNullOrEmpty(val))
                    {
                        var resultList = currentList.ListElements.SingleOrDefault(x => x.Code == val);

                        if (resultList != null)
                        {
                            currentList = resultList.ChildList;
                            result += resultList.Code + ",";
                        }
                        else
                        {
                            result += ",";
                        }
                    }
                }

                listlevel++;

            }

            bool containsSoloComas = SoloComas(result);

            if (containsSoloComas) return string.Empty;

            return result;
        }

        static bool SoloComas(string value)
        {
            foreach (char caracter in value)
            {
                if (caracter != ',')
                {
                    return false;
                }
            }

            return true;
        }

        public XmlRpcResult<string> CreateDocumentRelationsJsp7(string token, string title, string code, string dateCreted, string documentTypeCode, string folderCode,
            string description, string keywords, string workflowTransition, string filename, string fileDescription, byte[] fileBytearray, string metadataValues)
        {
            DbSession.OpenDbSession();

            //Validacion de Token
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }

            if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Query)
            {
                return ErrorMessage(((int)ErrorCodes.InvalidLevelAccess).ToString(), ApiCommonErrors.InvalidLevelAccess);
            }


            Dictionary<string, string> diccionary = new Dictionary<string, string>();
            var resultValidateParamMetadata = ValidateMetadataValues(metadataValues, ref diccionary);
            if (!string.IsNullOrEmpty(resultValidateParamMetadata.errormsg)) return resultValidateParamMetadata;


            #region validaciones
            var resultValidation = new XmlRpcResult<string>();


            Field fieldMain = CustomFieldService.GetField("Doc.informacionpago.DocPrincipal");
            Field fieldIdentificacion = CustomFieldService.GetField("Doc.informacionpago.Nnit");
            Field fieldContrato = CustomFieldService.GetField("Doc.informacionpago.NumContrato");
            Field fieldEmpty = CustomFieldService.GetField("Doc.informacionpago.NnitYNumContrato");
            Field fieldRelation = CustomFieldService.GetField("Doc.informacionpago.TipoRel");
            Field fieldDate = CustomFieldService.GetField("Doc.informacionpago.FechaVigencia");
            Field fieldCertificado = CustomFieldService.GetField("Doc.informacionpago.Certificado");


            bool isValidField = ValidateField(fieldMain, fieldIdentificacion, fieldContrato, fieldEmpty, fieldRelation, fieldDate, fieldCertificado, ref resultValidation);

            if (!isValidField) return resultValidation;


            var isMain = diccionary.Where(x=> x.Key == "Doc.informacionpago.DocPrincipal").FirstOrDefault();
            var valueIdentificacion = diccionary.Where(x => x.Key == "Doc.informacionpago.Nnit").FirstOrDefault();
            var valueContrato = diccionary.Where(x => x.Key == "Doc.informacionpago.NumContrato").FirstOrDefault();
            var valueRelation = diccionary.Where(x => x.Key == "Doc.informacionpago.TipoRel").FirstOrDefault();
            var valueDate = diccionary.Where(x => x.Key == "Doc.informacionpago.FechaVigencia").FirstOrDefault();
            var valueCertificado = diccionary.Where(x => x.Key == "Doc.informacionpago.Certificado").FirstOrDefault();


            bool isValidFieldValue = validateValueMetadataJsp7(isMain, valueIdentificacion, valueContrato, valueRelation, valueDate, valueCertificado, ref resultValidation);

            if (!isValidFieldValue) return resultValidation;

            string relationNameFieldValue = string.Empty;
            RelationTypeGroup relationType = ValidateRelation(valueRelation.Value, ref relationNameFieldValue);

            if (relationType == null)
            {
                resultValidation.errormsg = "Tipo de relacion inexistente";
                return resultValidation;
            }

            List<Tuple<Field, string>> fieldsToQuery = new List<Tuple<Field, string>>();
            string fieldValueMetadataUnique = valueIdentificacion.Value + valueContrato.Value + valueDate.Value + valueCertificado.Value;
            fieldsToQuery.Add(new Tuple<Field, string>(fieldMain, "true"));
            fieldsToQuery.Add(new Tuple<Field, string>(fieldEmpty, fieldValueMetadataUnique));

            var aliasQuery = Projections.SqlProjection("contentId as ContentId", new[] { "ContentId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid });
            IQueryOver<Document, Document> documentsMain = DocumentService.FindAllDocumentsQueryOver();

            foreach (Tuple<Field, string> field in fieldsToQuery)
            {
                if (field.Item1 == null || string.IsNullOrEmpty(field.Item2)) continue;

                var subQuery = QueryOver.Of<FieldValue>()
                        .Where(x => x.Field.Id == field.Item1.Id)
                        .AndRestrictionOn(x => x.RawValue).IsIn(new[] { field.Item2 })
                        .Select(aliasQuery);

                documentsMain = documentsMain
                    .WithSubquery
                    .WhereProperty(x => x.Id)
                    .In(subQuery);
            }

            if (documentsMain.TotalCount() >= 1 && (isMain.Value.ToLower() == "true" || isMain.Value.ToLower() == "1"))
            {
                resultValidation.errormsg = $"No se pudo crear el documento debido a que ya existe un documento principal con ese número de contrato: {fieldValueMetadataUnique}";
                return resultValidation;
            }


            //Validacion de Workflow
            if (string.IsNullOrEmpty(workflowTransition))
            {
                resultValidation.errormsg = $"Es necesario indicar la acción de Workflow a realizar parámetro 'workflowTransition' ";
                return resultValidation;
            }

            if (string.IsNullOrEmpty(documentTypeCode))
            {
                resultValidation.errormsg = $"Es necesario indicar el tipo documental parámetro 'documentTypeCode' ";
                return resultValidation;
            }


            EntityTypeBase docType = DocumentService.GetDocumentType(documentTypeCode);
            if (docType == null)
            {
                resultValidation.errormsg = $"No existe el tipo documental con el código proporcionado";
                return resultValidation;
            }

            try
            {
                var workflow = LoadWorkflow(docType);

                var transitions = workflow.TransitionsInfo.Where(x => new Regex(@"^" + workflowTransition + "$").IsMatch(x.TransitionName)).ToList();
                if (transitions.Count <= 0)
                {
                    resultValidation.errormsg = $"No se encontró la transición {workflowTransition} en el Workflow asociado al tipo documental";
                    return resultValidation;
                }
            }
            catch (Exception)
            {
                resultValidation.errormsg = $"No se pudo cargar el Workflow asociado al tipo documental {docType.Code}";
                return resultValidation;
            }
           

            #endregion


            XmlRpcResult<string> resultCreateDocument = _SaveOrUpdateDocument(token, title, code, dateCreted, documentTypeCode, folderCode, description, keywords, string.Empty, false,
            filename, fileDescription, fileBytearray, metadataValues, true);

            if (!string.IsNullOrEmpty(resultCreateDocument.errormsg)) return resultCreateDocument;


            DbSession.OpenDbSession();

            Document doc = null;
            IPagination<Document> pagedItem = null;
            List<Tuple<Field, string>> fieldsToSearch = new List<Tuple<Field, string>>();
           

            if (resultCreateDocument.guidvalue != Guid.Empty)
            {
                doc = documentService.GetDocument(resultCreateDocument.guidvalue);

                if (doc == null)
                    return resultCreateDocument;

                Field fieldRelationUpdate = CustomFieldService.GetField("Doc.informacionpago.TipoRel");
                doc.SetFieldValue(fieldRelationUpdate, relationNameFieldValue);
                Field fieldUpdate = CustomFieldService.GetField("Doc.informacionpago.NnitYNumContrato");
                doc.SetFieldValue(fieldUpdate, fieldValueMetadataUnique);

                fieldsToSearch.Add(new Tuple<Field, string>(fieldMain, "true"));
                fieldsToSearch.Add(new Tuple<Field, string>(fieldEmpty, fieldValueMetadataUnique));

                var contentIdAlias = Projections.SqlProjection("contentId as ContentId", new[] { "ContentId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid });
               

                if (isMain.Value.ToLower() == "false" || isMain.Value.ToLower() == "0")
                {
                    IQueryOver<Document, Document> QueryOverDocuments = DocumentService.FindAllDocumentsQueryOver();

                    foreach (Tuple<Field, string> field in fieldsToSearch)
                    {
                        if (field.Item1 == null || string.IsNullOrEmpty(field.Item2)) continue;

                        var topicSubQuery = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Item1.Id)
                                .AndRestrictionOn(x => x.RawValue).IsIn(new[] { field.Item2 })
                                .Select(contentIdAlias);

                        QueryOverDocuments = QueryOverDocuments
                            .WithSubquery
                            .WhereProperty(x => x.Id)
                            .In(topicSubQuery);
                    }

                    pagedItem = PaginationQueryOver(QueryOverDocuments);

                    if (pagedItem.Count() <= 0)
                    {
                        resultCreateDocument.exitvalue = $"No se puede relacionar documento {doc.Code} debido a que no se encontró ningún documento principal con ese número de unico contrato: {fieldValueMetadataUnique}";
                    }

                    foreach (var itemDoc in pagedItem)
                    {
                        FieldValue fieldValueRelation = itemDoc.GetFieldValue("Doc.informacionpago.TipoRel");
                        bool isRelation = CreateRelation(doc, itemDoc, TraslateNameRelation(fieldValueRelation.RawValue), ref resultCreateDocument);
                        if (isRelation)
                        {
                            resultCreateDocument.exitvalue = $"Documento creado {doc.Code} y relacionado con el documento {itemDoc.Code} con un tipo de relación {fieldValueRelation.RawValue}";
                            resultCreateDocument.guidvalue = doc.Id;
                            resultCreateDocument.errormsg = string.Empty;
                        }


                    }
                }
                else if (isMain.Value.ToLower() == "true" || isMain.Value.ToLower() == "1")
                {

                    List<Tuple<Field, string>> fieldsToSearchSecondary = new List<Tuple<Field, string>>();
                    fieldsToSearchSecondary.Add(new Tuple<Field, string>(fieldMain, "false"));
                    fieldsToSearchSecondary.Add(new Tuple<Field, string>(fieldEmpty, fieldValueMetadataUnique));


                    IQueryOver<Document, Document> QueryOverDocumentsSecondary = DocumentService.FindAllDocumentsQueryOver();

                    foreach (Tuple<Field, string> fieldSecondary in fieldsToSearchSecondary)
                    {
                        if (fieldSecondary.Item1 == null || string.IsNullOrEmpty(fieldSecondary.Item2)) continue;

                        var topicSubQuerySecondary = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == fieldSecondary.Item1.Id)
                                .AndRestrictionOn(x => x.RawValue).IsIn(new[] { fieldSecondary.Item2 })
                                .Select(contentIdAlias);

                        QueryOverDocumentsSecondary = QueryOverDocumentsSecondary
                            .WithSubquery
                            .WhereProperty(x => x.Id)
                            .In(topicSubQuerySecondary);
                    }

                    IPagination<Document> pagedItemSecondary = PaginationQueryOverSecondary(QueryOverDocumentsSecondary);
                    List<string> listMensajesRelation = new List<string>();

                    foreach (var itemDocSecondary in pagedItemSecondary)
                    {
                        bool isRelation = CreateRelation(doc, itemDocSecondary, TraslateNameRelation(relationType.Name, true), ref resultCreateDocument);
                        if (isRelation)
                        {
                            listMensajesRelation.Add($"relacionado con el documento {itemDocSecondary.Code} con un tipo de relación {valueRelation.Value}");
                        }
                    }

                    string complementMensaje = string.Empty;
                    if (listMensajesRelation.Count > 0) complementMensaje = string.Join(",", listMensajesRelation);
                    resultCreateDocument.exitvalue = $"Documento creado {doc.Code} seleccionado como principal {complementMensaje}";
                    resultCreateDocument.guidvalue = doc.Id;
                    resultCreateDocument.errormsg = string.Empty;
                }
                


                XmlRpcResult<int> resultExecuteAction = DoWorkflowTransition(token, workflowTransition, doc as StaticContent);

                if (resultExecuteAction.exitvalue != 0 )
                {
                    resultCreateDocument.errormsg += $"Error al ejecutar la accion {workflowTransition}, error: {resultExecuteAction.exitvalue} - {resultExecuteAction.errormsg}";
                }
                else
                {
                    resultCreateDocument.exitvalue += $", se ejecuto la transicion {workflowTransition} exitosamente";
                }

               
            }

            DbSession.CloseDbSession();

            return resultCreateDocument;
        }
        public XmlRpcResult<string> UploadPendingDocumentCode(string token, string codigoDocument)
        {
            try
            {
                try
                {
                    ClientCache.Instance.ValidateSession(token);
                }
                catch (InvalidCredentialException ex)
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
                }

                if (string.IsNullOrEmpty(codigoDocument))
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, $"Parámetro codigoDocument vacío");
                }

                if (!codigoDocument.Contains("pending"))
                {
                    return ErrorMessage(CommonApi.DefaultErrorCode, $"El código del documento no está pendiente por asignar");
                }

                DbSession.OpenDbSession();

                var doc = DocumentService.GetActiveDocumentVersionByCode(codigoDocument);

                if (doc == null)
                    return ErrorMessage(CommonApi.DefaultErrorCode, $"No se encontró documento con el código: {codigoDocument}");

                var newCode = DocumentService.GenerateDocumentCode(doc.EntityType, doc.Folder, doc.Mode, true);

                if (string.IsNullOrEmpty(newCode))
                    return ErrorMessage(CommonApi.DefaultErrorCode, "No está configurado el generador de código en esta instalación");

                doc.Code = newCode;
                SetRegistryCaptureValues(doc, DocumentCaptureMetadata.FormNewCode, doc.Code);
                DocumentService.SaveDocument(doc, false);

                DbSession.CloseDbSession();

                return new XmlRpcResult<string> { exitvalue = doc.Code, errormsg = string.Empty };
            }
            catch (Exception ex)
            {
                return ErrorMessage(CommonApi.DefaultErrorCode, ex.Message);
            }
        }

        private void SetRegistryCaptureValues(Domain.Document document, string deviceCode, string previousDocumentCode)
        {
            // Código del documento antes del registro
            var registryPreviousCodeFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.RegistryPreviousCode);
            if (registryPreviousCodeFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.RegistryPreviousCode);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = previousDocumentCode });
                }
            }
            else
            {
                registryPreviousCodeFieldValue.Value = previousDocumentCode;
            }

        }

        private string TraslateNameRelation(string relationNameFieldValue, bool isSecondary = false)
        {
            string nameRelation = string.Empty;
            if (isSecondary)
            {
                switch (relationNameFieldValue.ToLower())
                {
                    case "isoriginofrelation":
                        nameRelation = "actual es origen de";
                        break;
                    case "bidirectionalrelation":
                        nameRelation = "BidirectionalRelation";
                        break;
                    case "unidiretionalrelation":
                        nameRelation = "UnidiretionalRelation";
                        break;
                    default:
                        nameRelation = "IsResponseOfRelation";
                        break;
                }
            }
            else
            {
                switch (relationNameFieldValue.ToLower())
                {
                    case "actual es origen de":
                        nameRelation = "IsOriginOfRelation";
                        break;
                    case "bidireccional":
                        nameRelation = "BidirectionalRelation";
                        break;
                    case "unidireccional":
                        nameRelation = "UnidiretionalRelation";
                        break;
                    default:
                        nameRelation = "Actual es Respuesta a";
                        break;
                }
            }

            return nameRelation;
        }

        private XmlRpcResult<int> DoWorkflowTransition(string token, string action, StaticContent sc)
        {
            try
            {
                var user = UserService.GetUser(ClientCache.Instance.GetSessionUser(token));

                var principal = new UserPrincipal(user);

                var content = (IWorkflableContent)sc;

                if (content == null)
                    return ErrorMessage((int)ErrorCodes.DocumentNotFound, string.Format(ApiCommonErrors.DocumentNotFound, action));

                if (action.Equals("[ResetWorkflow]"))
                {
                    DocumentService.ResetWorkflow(sc, content.Id, principal);
                }
                else
                {
                    var transitions =
                        WorkflowService.GetWorkflowTransitions(principal, content, null)
                            .Where(x => new Regex(@"^" + action + "$").IsMatch(x.TransitionName))
                            .ToList();
                    if (transitions.Any())
                    {
                        var transitionsInfo = transitions.Where(x => !x.GuardFails);
                        if (transitionsInfo.Any())
                        {
                            var transitionInfo = transitionsInfo.First();
                            var context = new WorkflowContextBase(content.WorkflowState, transitionInfo.TransitionName,
                                principal)
                            {
                                Comments = new CultureString(CultureInfo.CurrentUICulture.Name, string.Empty),
                                Content = content
                            };
                            var result = WorkflowService.ExecuteWorkflow(content, context);

                            if (!result.IsSuccess)
                            {
                                return ErrorMessage((int)ErrorCodes.NotExecutedAction,
                                    ApiCommonErrors.NotExecutedAction);
                            }
                        }
                        else
                        {
                            return ErrorMessage((int)ErrorCodes.GuardFailMessage,
                                string.Format(ApiCommonErrors.GuardFailMessage, transitions.First().GuardFailMessage));
                        }
                    }
                    else
                    {
                        return ErrorMessage((int)ErrorCodes.InvalidTransitionName,
                            string.Format(ApiCommonErrors.InvalidTransitionName, action));
                    }
                }
                return new XmlRpcResult<int>
                {
                    exitvalue = 0,
                    errormsg = string.Empty
                };
            }
            catch (Exception ex)
            {
                return ErrorMessage((int)ErrorCodes.NotExecutedAction, ex.ToString());
            }
      
        }


        private RelationTypeGroup ValidateRelation(string nameRelation, ref string relationNameFieldValue)
        {
            RelationTypeGroup relType;
            var relationsTypeGroup = ContentService.FindAllRelationsTypesGroup();

            switch (nameRelation.ToLower())
            {
                case "unidirrel":
                    relType = relationsTypeGroup.FirstOrDefault(x => x.Name.ToLower() == "unidiretionalrelation");
                    break;
                case "bidirrel":
                    relType = relationsTypeGroup.FirstOrDefault(x => x.Name.ToLower() == "bidirectionalrelation");
                    break;
                default:
                    relType = relationsTypeGroup.FirstOrDefault(x => x.Name.ToLower() == nameRelation.ToLower());
                    break;
            }

            if (relType == null) return null;

            switch (relType.Name)
            {
                case "IsOriginOfRelation":
                    relationNameFieldValue = "Actual es Origen de";
                    break;
                case "BidirectionalRelation":
                    relationNameFieldValue = "Bidireccional";
                    break;
                case "UnidiretionalRelation":
                    relationNameFieldValue = "Unidireccional";
                    break;
                default:
                    relationNameFieldValue = "Actual es Respuesta a";
                    break;
            }
     

            return relType;
        }

        private IPagination<Document> PaginationQueryOver(IQueryOver<Document, Document> items)
        {
            if (items != null)
            {
                var vals = items.Skip(0)
                    .Take(1).Future<Document>();
                return new CustomPagination<Document>(vals, 1, 1, 1);
            }

            return new List<Document>().AsPagination(1);
        }

        private IPagination<Document> PaginationQueryOverSecondary(IQueryOver<Document, Document> items)
        {
            if (items != null)
            {
                var vals = items.Skip(0)
                    .Take(100).Future<Document>();
                return new CustomPagination<Document>(vals, 1, 10, 100);
            }

            return new List<Document>().AsPagination(1);
        }


        private bool CreateRelation(Document contentCreate, Document contentSearch, string dir, ref XmlRpcResult<string> resultCreateDocument)
        {
            if (contentCreate == contentSearch)
            {
                resultCreateDocument.errormsg = $"No puede relacionar un contenido asi mismo(Relación circular)";
                return false;
            }

            var existRelationFirstDirection = ExistRelation(contentCreate, contentSearch, ref resultCreateDocument);
            var existRelationSecondDirection = ExistRelation(contentSearch, contentCreate, ref resultCreateDocument);

            var relationsTypeGroup = ContentService.FindAllRelationsTypesGroup();
            RelationTypeGroup relType;
            switch (dir.ToLower())
            {
                case "unidiretionalrelation":
                    relType = relationsTypeGroup.FirstOrDefault(x => x.Name.ToLower() == "unidiretionalrelation");
                    SaveRelation(contentCreate, contentSearch, existRelationFirstDirection, true, relType);
                    return true;

                case "bidirectionalrelation":
                    relType = relationsTypeGroup.FirstOrDefault(x => x.Name.ToLower() == "bidirectionalrelation");
                    SaveRelation(contentCreate, contentSearch, existRelationFirstDirection, existRelationSecondDirection, relType);
                    return true;
                default:
                    relType = relationsTypeGroup.FirstOrDefault(x => x.Name.ToLower() == dir.ToLower());
                    if (relType != null)
                    {
                        SaveRelation(contentCreate, contentSearch, existRelationFirstDirection, existRelationSecondDirection, relType);
                        return true;
                    }

                    resultCreateDocument.exitvalue = $"{contentCreate.Code}";
                    resultCreateDocument.guidvalue = contentCreate.Id;
                    resultCreateDocument.errormsg = $"Tipo de relacion no existente, no se relaciono el documento";

                    return false;
            }
        }

        private  bool ExistRelation(Document source, Document target, ref XmlRpcResult<string> resultCreateDocument)
        {
            if (target == null)
            {
                resultCreateDocument.errormsg = $"No existe referencia a relacionar";
                return false;
            }

            var relatedContents = DocumentService.GetRelatedDocuments(source);  
            if (relatedContents == null) return false;

            return relatedContents.Any(relatedContent => relatedContent.Id == target.Id);
        }

        private void SaveRelation(StaticContent source, StaticContent target, bool existRelFirst, bool existRelSecond, RelationTypeGroup relationTypeGroup)
        {
            if (!existRelFirst)
            {
                var relation1 = new ContentRelation { Source = source, Target = target, RelationType = relationTypeGroup?.RelationTypeForSourceContent };
                ContentService.SaveContentRelation(relation1);
                if (source is Document)
                {
                    Document doc = source as Document;
                    if (doc != null)
                    {
                        doc.HasRelations = true;
                        DocumentService.SaveDocument(doc, false);
                    }

                }

            }

            if (!existRelSecond)
            {
                var relation2 = new ContentRelation { Source = target, Target = source, RelationType = relationTypeGroup?.RelationTypeIdForTargetContent };
                ContentService.SaveContentRelation(relation2);

                if (target is Document)
                {
                    Document doc = target as Document;
                    if (doc != null)
                    {
                        doc.HasRelations = true;
                        DocumentService.SaveDocument(doc, false);
                    }

                }

            }
        }

        private  bool ValidateField(Field fieldMain, Field fieldIdentificacion, Field fieldContrato, Field fieldEmpty, Field fieldRelation, Field fieldDate,  Field fieldCertificado, ref XmlRpcResult<string> resultCreateDocument)
        {
            if (fieldMain == null)
            {
                resultCreateDocument.errormsg = $"Metadato que identifica si el documento es principal no existe - code: Doc.informacionpago.DocPrincipal";
                return false;
            }

            if (fieldIdentificacion == null)
            {
                resultCreateDocument.errormsg = $"Metadato que contiene el número de identificación no existe - code: Doc.informacionpago.Nnit";
                return false;
            }

            if (fieldContrato == null)
            {
                resultCreateDocument.errormsg = $"Metadato que contiene el número de contrato no existe - code: Doc.informacionpago.NumContrato";
                return false;
            }

            if (fieldEmpty == null)
            {
                resultCreateDocument.errormsg = $"Metadato que almacenara el código unido de identificación no existe - code: Doc.informacionpago.NnitYNumContrato";
                return false;
            }

            if (fieldRelation == null)
            {
                resultCreateDocument.errormsg = $"Metadato que contiene el tipo de relación no existe - code: Doc.informacionpago.TipoRel";
                return false;
            }

            if (fieldDate == null)
            {
                resultCreateDocument.errormsg = $"Metadato que contiene fecha que complementa el código único de identificación - code: Doc.informacionpago.FechaVigencia";
                return false;
            }

            if (fieldCertificado == null)
            {
                resultCreateDocument.errormsg = $"Metadato que contiene información del certificado que complementa el código único de identificación - code: Doc.informacionpago.Certificado";
                return false;
            }

            return true;

        }

        private bool validateValueMetadataJsp7(KeyValuePair<string, string> isMain, KeyValuePair<string, string> valueIdentificacion, KeyValuePair<string, string> valueContrato, KeyValuePair<string, string> valueRelation,
            KeyValuePair<string, string> valueDate, KeyValuePair<string, string> valueCertificado, ref XmlRpcResult<string> resultValidation)
        {


            if (string.IsNullOrEmpty(isMain.Key))
            {
                resultValidation.errormsg = $"El metadato que indica si es principal 'Doc.informacionpago.DocPrincipal' debe enviarse en el insumo";
                return false;
            }

            if (string.IsNullOrEmpty(isMain.Value))
            {
                resultValidation.errormsg = $"El metadato que indica si es principal {isMain.Key}  no puede estar vacío";
                return false;
            }
            else
            {
                if (isMain.Value.ToLower() == "true" || isMain.Value.ToLower() == "false" || isMain.Value.ToLower() == "0" || isMain.Value.ToLower() == "1")
                {
                    //En ningun caso
                }
                else
                {
                    resultValidation.errormsg = $"El metadato que indica si es principal {isMain.Key} debe ser de tipo booleano (true ó false)";
                    return false;
                }
            }

            if (string.IsNullOrEmpty(valueIdentificacion.Key))
            {
                resultValidation.errormsg = $"El metadato de identificación 'Doc.informacionpago.Nnit' debe enviarse en el insumo";
                return false;
            }

            if (string.IsNullOrEmpty(valueIdentificacion.Value))
            {
                resultValidation.errormsg = $"El metadato de identificación {valueIdentificacion.Key}  no puede estar vacío";
                return false;
            }

            if (string.IsNullOrEmpty(valueContrato.Key))
            {
                resultValidation.errormsg = $"El metadato de contrato 'Doc.informacionpago.NumContrato' debe enviarse en el insumo";
                return false;
            }

            if (string.IsNullOrEmpty(valueContrato.Value))
            {
                resultValidation.errormsg = $"El metadato de contrato {valueContrato.Key}  no puede estar vacío";
                return false;
            }

            if (string.IsNullOrEmpty(valueRelation.Key))
            {
                resultValidation.errormsg = $"El metadato de relación 'Doc.informacionpago.TipoRel' debe enviarse en el insumo";
                return false;
            }

            if (string.IsNullOrEmpty(valueRelation.Value))
            {
                resultValidation.errormsg = $"El metadato de relación {valueRelation.Key}  no puede estar vacío";
                return false;
            }

            if (string.IsNullOrEmpty(valueDate.Key))
            {
                resultValidation.errormsg = $"El metadato de fecha de vigencia 'Doc.informacionpago.FechaVigencia' debe enviarse en el insumo";
                return false;
            }

            if (string.IsNullOrEmpty(valueDate.Value))
            {
                resultValidation.errormsg = $"El metadato de fecha {valueDate.Key}  no puede estar vacío";
                return false;
            }

            if (string.IsNullOrEmpty(valueCertificado.Key))
            {
                resultValidation.errormsg = $"El metadato de certificado 'Doc.informacionpago.Certificado' debe enviarse en el insumo";
                return false;
            }

            if (string.IsNullOrEmpty(valueCertificado.Value))
            {
                resultValidation.errormsg = $"El metadato de certificado {valueCertificado.Key}  no puede estar vacío";
                return false;
            }
            return true;
        }

        private XmlRpcResult<string> ValidateMetadataValues(string metadataValues, ref Dictionary<string, string> diccionary)
        {
            try
            {

              
                var xmlDocument = new XmlDocument();
                xmlDocument.XmlResolver = null;
                xmlDocument.LoadXml(metadataValues);

                if (xmlDocument["metadataValues"].HasChildNodes)
                {
                    XmlNodeList xmlMetadataValues = xmlDocument["metadataValues"].ChildNodes;
                    foreach (XmlElement xmlMetadataValue in xmlMetadataValues)
                    {
                        if (string.IsNullOrEmpty(xmlMetadataValue.Attributes["code"].InnerText)) return new XmlRpcResult<string> { errormsg = ((int)ErrorCodes.NotSupportedFileFormat).ToString() + " Formato no valido para el envio de metadatos" };

                        if (string.IsNullOrEmpty(xmlMetadataValue.InnerText))
                        {
                            var a = xmlMetadataValue.Attributes["code"].InnerText;
                            return new XmlRpcResult<string> { errormsg = $"No se pudo crear el documento, error en el envio de parametros metadato con code {xmlMetadataValue.Attributes["code"].InnerText} no puede ir vacio" };
                        }

                        switch (xmlMetadataValue.Attributes["code"].InnerText)
                        {
                            case "Doc.informacionpago.DocPrincipal":
                                if (diccionary.ContainsKey("Doc.informacionpago.DocPrincipal"))
                                {
                                    diccionary.Remove("Doc.informacionpago.DocPrincipal");
                                }
                                diccionary.Add("Doc.informacionpago.DocPrincipal", xmlMetadataValue.InnerText);
                                break;
                            case "Doc.informacionpago.Nnit":
                                if (diccionary.ContainsKey("Doc.informacionpago.Nnit"))
                                {
                                    diccionary.Remove("Doc.informacionpago.Nnit");
                                }
                                diccionary.Add("Doc.informacionpago.Nnit", xmlMetadataValue.InnerText);
                                break;
                            case "Doc.informacionpago.NumContrato":
                                if (diccionary.ContainsKey("Doc.informacionpago.NumContrato"))
                                {
                                    diccionary.Remove("Doc.informacionpago.NumContrato");
                                }
                                diccionary.Add("Doc.informacionpago.NumContrato", xmlMetadataValue.InnerText);
                                break;
                            case "Doc.informacionpago.TipoRel":
                                if (diccionary.ContainsKey("Doc.informacionpago.TipoRel"))
                                {
                                    diccionary.Remove("Doc.informacionpago.TipoRel");
                                }
                                diccionary.Add("Doc.informacionpago.TipoRel", xmlMetadataValue.InnerText);
                                break;
                            case "Doc.informacionpago.FechaVigencia":
                                if (diccionary.ContainsKey("Doc.informacionpago.FechaVigencia"))
                                {
                                    diccionary.Remove("Doc.informacionpago.FechaVigencia");
                                }
                                diccionary.Add("Doc.informacionpago.FechaVigencia", xmlMetadataValue.InnerText);
                                break;
                            case "Doc.informacionpago.Certificado":
                                if (diccionary.ContainsKey("Doc.informacionpago.Certificado"))
                                {
                                    diccionary.Remove("Doc.informacionpago.Certificado");
                                }
                                diccionary.Add("Doc.informacionpago.Certificado", xmlMetadataValue.InnerText);
                                break;
                        }
                    }
                }
                else
                {
                    return CommonApi.XmlRpcResult((1001).ToString(), "Debe enviar valores");
                }

                return new XmlRpcResult<string> { exitvalue = "0" };
            }
            catch (XmlException e)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.NotSupportedFileFormat).ToString(), e.Message);
            }
        }

        public XmlStateMachine LoadWorkflow(EntityTypeBase item)
        {
            // Esta función de hibernate convierte el objeto si es un proxy al tipo original
            PersistentUtil.Inicialize(item);

            var parentProperty = item.GetType().GetProperty("Parent");

            if (parentProperty != null && !item.NoInheritWorkflow)
            {
                var parent = GetEntityTypeFromProperty(item, parentProperty);

                while (item.Workflow == null && parent != null && !item.NoInheritWorkflow)
                {
                    item = parent;

                    // Añadido por david en la 2.7.4
                    parentProperty = item.GetType().GetProperty("Parent");

                    parent = GetEntityTypeFromProperty(item, parentProperty);
                }
            }

            if (item.Workflow == null || item.Workflow.IsFrozen || item.Workflow.WorkflowFile == null)
            {
                return null; // No hay ningún workflow definido o esta deshabilitado
            }

            var workflowRepository = this.RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

            var xmlPath = Path.Combine(workflowRepository.RootPath, item.Workflow.WorkflowFile.Path);

            if (!System.IO.File.Exists(xmlPath))
            {
                return null;
            }

            return new XmlStateMachine(xmlPath);
        }

        private EntityTypeBase GetEntityTypeFromProperty(EntityTypeBase entityType, PropertyInfo entityTypeProperty)
        {
            try
            {
                return entityTypeProperty.GetValue(entityType, null) as EntityTypeBase;
            }
            catch (TargetException)
            {
                return null;
            }
        }
    }
}
